using System.IO;
using System.Reflection;
using Microsoft.Data.Sqlite;
using CONEX_APP.Localization;

namespace CONEX_APP.Infrastructure.Data;

public static class DatabaseInitializer
{
    private const string SchemaResourceName = "CONEX_APP.Infrastructure.Data.Schema.schema.sql";

    private static readonly (string Table, string Column, string Definition)[] ColumnUpgrades =
    {
        ("Activities", "MaxStudents", "INTEGER NOT NULL DEFAULT 0"),
        ("Renewals", "NextRenewalDate", "TEXT NULL"),
        ("Renewals", "RenewalAmount", "TEXT NULL"),
    };

    // Correcciones de datos que se aplican una sola vez por BD; PRAGMA user_version guarda cuántas se han aplicado.
    // Solo se añaden al final: nunca se cambia ni se quita una ya publicada.
    private static readonly string[] DataUpgrades =
    {
        // 1. El programa antiguo no guardaba plazas máximas y la importación las dejaba a 0 (sin límite):
        //    se toma como máximo el número de alumnos inscritos en ese momento.
        "UPDATE Activities SET MaxStudents = (SELECT COUNT(*) FROM ActivityUser WHERE ActivitiesId = Activities.Id) WHERE MaxStudents = 0;",
    };

    public static void EnsureSchema(string databasePath)
    {
        using SqliteConnection connection = new SqliteConnection(DatabasePaths.BuildConnectionString(databasePath));
        connection.Open();

        using SqliteTransaction transaction = connection.BeginTransaction();

        Execute(connection, transaction, LoadSchemaSql());

        foreach ((string table, string column, string definition) in ColumnUpgrades)
        {
            if (!ColumnExists(connection, transaction, table, column))
                Execute(connection, transaction, $"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {definition};");
        }

        int appliedDataUpgrades = Convert.ToInt32(Scalar(connection, transaction, "PRAGMA user_version;"));
        if (appliedDataUpgrades < DataUpgrades.Length)
        {
            for (int i = appliedDataUpgrades; i < DataUpgrades.Length; i++)
                Execute(connection, transaction, DataUpgrades[i]);

            Execute(connection, transaction, $"PRAGMA user_version = {DataUpgrades.Length};");
        }

        transaction.Commit();
    }

    private static string LoadSchemaSql()
    {
        using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(SchemaResourceName);
        if (stream == null)
            throw new InvalidOperationException(TextBuilder.Get(TextCode.Error_SchemaResourceNotFound, SchemaResourceName));

        using StreamReader reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static bool ColumnExists(SqliteConnection connection, SqliteTransaction transaction, string table, string column)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT COUNT(*) FROM pragma_table_info($table) WHERE name = $column;";
        command.Parameters.AddWithValue("$table", table);
        command.Parameters.AddWithValue("$column", column);
        return Convert.ToInt64(command.ExecuteScalar()) > 0;
    }

    private static object? Scalar(SqliteConnection connection, SqliteTransaction transaction, string sql)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        return command.ExecuteScalar();
    }

    private static void Execute(SqliteConnection connection, SqliteTransaction transaction, string sql)
    {
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
