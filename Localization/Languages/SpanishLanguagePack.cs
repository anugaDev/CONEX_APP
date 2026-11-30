using System.Globalization;

namespace CONEX_APP.Localization.Languages;

public sealed class SpanishLanguagePack : LanguagePack
{
    public override Language Language => Language.Spanish;

    public override CultureInfo Culture { get; } = CultureInfo.GetCultureInfo("es-ES");

    protected override IReadOnlyDictionary<TextCode, string> BuildTexts() => new Dictionary<TextCode, string>
    {
        // ── Comunes ────────────────────────────────────────────────────────────
        [TextCode.Common_Back] = "Atrás",
        [TextCode.Common_Cancel] = "Cancelar",
        [TextCode.Common_Save] = "Guardar",
        [TextCode.Common_SaveWithIcon] = "💾 Guardar",
        [TextCode.Common_Close] = "Cerrar",
        [TextCode.Common_Error] = "Error",
        [TextCode.Common_Warning] = "Aviso",
        [TextCode.Common_ErrorWithDetail] = "{0}: {1}",
        [TextCode.Common_CannotSave] = "No se puede guardar",
        [TextCode.Common_ConfirmDeletion] = "Confirmar Eliminación",
        [TextCode.Common_ClearSearch] = "Limpiar búsqueda",
        [TextCode.Common_AddButton] = "➕ Añadir",
        [TextCode.Common_RemoveFromListButton] = "✖ Quitar\nde lista",
        [TextCode.Common_LoadUsersError] = "Error cargando usuarios: {0}",
        [TextCode.Common_PdfError] = "Error al generar el PDF: {0}",
        [TextCode.Common_Waitlist] = "Lista de espera",
        [TextCode.Common_Waitlists] = "Listas de espera",
        [TextCode.Common_ClassFull] = "Clase completa",

        [TextCode.Common_Id] = "ID",
        [TextCode.Common_Name] = "Nombre",
        [TextCode.Common_Surnames] = "Apellidos",
        [TextCode.Common_FirstSurname] = "Primer Apellido",
        [TextCode.Common_SecondSurname] = "Segundo Apellido",
        [TextCode.Common_Dni] = "DNI",
        [TextCode.Common_Phone] = "Teléfono",
        [TextCode.Common_Email] = "Correo Electrónico",
        [TextCode.Common_Partner] = "Socio",
        [TextCode.Common_Tutor] = "Tutor",
        [TextCode.Common_Teacher] = "Enseñante",
        [TextCode.Common_Classroom] = "Aula",
        [TextCode.Common_Schedule] = "Horario",
        [TextCode.Common_Student] = "Alumno",
        [TextCode.Common_Students] = "Alumnos",
        [TextCode.Common_Number] = "Nº",
        [TextCode.Common_ActivityName] = "Nombre de Actividad",

        // ── Días de la semana ──────────────────────────────────────────────────
        [TextCode.Day_Monday] = "Lunes",
        [TextCode.Day_Tuesday] = "Martes",
        [TextCode.Day_Wednesday] = "Miércoles",
        [TextCode.Day_Thursday] = "Jueves",
        [TextCode.Day_Friday] = "Viernes",
        [TextCode.Day_Saturday] = "Sábado",
        [TextCode.Day_Sunday] = "Domingo",

        // ── Arranque de la aplicación ─────────────────────────────────────────
        [TextCode.App_Title] = "CONEX APP",
        [TextCode.App_DatabaseErrorMessage] = "No se ha podido preparar la base de datos:\n\n{0}\n\nRuta: {1}",
        [TextCode.App_DatabaseErrorTitle] = "Error de base de datos",
        [TextCode.App_DatabaseMovedMessage] =
            "La base de datos se ha trasladado a su nueva ubicación:\n\n{0}\n\n" +
            "Se ha copiado desde:\n\n{1}\n\n" +
            "El fichero antiguo se conserva, pero la aplicación ya no lo usa.",
        [TextCode.App_DatabaseMovedTitle] = "Base de datos trasladada",

        // ── Errores de dominio / datos ────────────────────────────────────────
        [TextCode.Error_ActivityFull] = "La clase \"{0}\" está completa. Puedes apuntar al usuario a la lista de espera.",
        [TextCode.Error_ActivityNoLongerExists] = "La clase ya no existe. Puede que se haya borrado.",
        [TextCode.Error_UserNoLongerExists] = "El usuario ya no existe. Puede que se haya borrado.",
        [TextCode.Error_ActivityNotFoundById] = "Clase con Id {0} no encontrada.",
        [TextCode.Error_UserNotFoundById] = "Usuario con Id {0} no encontrado.",
        [TextCode.Error_SchemaResourceNotFound] = "No se encontró el recurso del esquema '{0}'.",
        [TextCode.Error_NegativeCapacity] = "El aforo máximo no puede ser negativo.",
        [TextCode.Error_CapacityBelowEnrolled] =
            "El aforo no puede ser menor que el número de alumnos inscritos ({0}). " +
            "Quita alumnos de la clase antes de reducirlo.",
        [TextCode.Error_DuplicateActivity] = "Ya existe una actividad con el nombre \"{0}\".",
        [TextCode.Error_DuplicateActivityOther] = "Ya existe otra actividad con el nombre \"{0}\".",
        [TextCode.Error_DuplicateUser] = "Ya existe un usuario con el mismo DNI o nombre completo: {0}",
        [TextCode.Error_DuplicateUserOther] = "Ya existe otro usuario con el mismo DNI o nombre completo: {0}",
        [TextCode.Error_UserAlreadyEnrolled] = "El usuario ya está inscrito en \"{0}\".",
        [TextCode.Error_UserAlreadyInWaitlist] = "El usuario ya está en la lista de espera de \"{0}\".",
        [TextCode.Error_ActivityHasFreeSeats] =
            "La clase \"{0}\" tiene plazas libres: inscribe al usuario directamente en lugar de ponerlo en espera.",
        [TextCode.Error_LogoNotFound] = "No se encontró el logo de CONEX.",

        // ── Inicio ────────────────────────────────────────────────────────────
        [TextCode.Home_Title] = "Inicio",
        [TextCode.Home_Users] = "Tabla de Usuarios",
        [TextCode.Home_Classes] = "Tabla de Clases",
        [TextCode.Home_Settings] = "⚙️ Ajustes de Renovación",
        [TextCode.Home_Instructions] = "📖 Instrucciones",
        [TextCode.Home_Exit] = "Salir",

        // ── Instrucciones ─────────────────────────────────────────────────────
        [TextCode.Instructions_Header] = "Instrucciones",
        [TextCode.Instructions_Intro] = "Guía rápida de CONEX APP. Cada apartado explica una parte de la aplicación.",
        [TextCode.Instructions_Navigation_Title] = "🧭 Moverse por la aplicación",
        [TextCode.Instructions_Navigation_Body] =
            "• Desde Inicio se accede a la Tabla de Usuarios, la Tabla de Clases, la Sección de Listados, los Ajustes y estas Instrucciones.\n" +
            "• En cada pantalla, el botón «Atrás» vuelve a Inicio.\n" +
            "• Desde la Tabla de Usuarios se pasa a la de Clases con «Ir a Clases ➔», y al revés con «Ir a Usuarios ➔».",
        [TextCode.Instructions_Users_Title] = "👤 Usuarios",
        [TextCode.Instructions_Users_Body] =
            "• «Añadir Nuevo Usuario» abre una ficha vacía. Nombre, primer apellido y DNI/NIF son obligatorios. " +
            "El correo es opcional, pero si se rellena tiene que tener un formato válido.\n" +
            "• Doble clic sobre un usuario abre su ficha para editarla.\n" +
            "• En la ficha se marca si es socio o tutor y se le apunta a clases con «Añadir a Clase/Actividad». " +
            "«✖ Quitar de clase» lo da de baja de la clase seleccionada.\n" +
            "• Los cambios de la ficha no se guardan hasta pulsar «Guardar».\n" +
            "• La barra de búsqueda filtra por nombre, apellidos, DNI, teléfono o correo. «✕» la vacía.\n" +
            "• Para seleccionar varios usuarios se usa Ctrl + clic o Mayús + clic. " +
            "Un clic sobre el único usuario seleccionado lo deselecciona.\n" +
            "• «Eliminar Usuario» borra los usuarios seleccionados después de pedir confirmación. " +
            "Las plazas que dejan libres se ofrecen a la lista de espera.",
        [TextCode.Instructions_Renewals_Title] = "🔄 Renovaciones y recibos",
        [TextCode.Instructions_Renewals_Body] =
            "• Selecciona uno o varios usuarios y pulsa «🔄 Renovar». La renovación se registra con la fecha de hoy.\n" +
            "• Antes de registrarla se eligen las clases que aparecerán en el recibo. Si se cancela, ese usuario no se renueva.\n" +
            "• Al confirmar se genera el recibo en PDF con el coste de renovación y el coste por clase de los Ajustes.\n" +
            "• «🧾 Imprimir Recibo de Renovación» vuelve a imprimir el último recibo, idéntico al original " +
            "aunque después cambien las clases o los precios.\n" +
            "• La próxima renovación es la fecha de la renovación más el período de renovación de los Ajustes.\n" +
            "• La columna «Próxima Renovación» se colorea: amarillo si vence en 30 días o menos, rojo si ya ha vencido.",
        [TextCode.Instructions_Classes_Title] = "📅 Clases",
        [TextCode.Instructions_Classes_Body] =
            "• «Añadir Nueva Actividad» crea una clase con nombre, tutor, aula, máximo de alumnos, día y hora. " +
            "Todos los campos son obligatorios y el máximo tiene que ser mayor que 0.\n" +
            "• Doble clic sobre una clase abre su ficha, con los alumnos apuntados y su lista de espera. " +
            "«✖ Quitar alumno» da de baja al alumno seleccionado.\n" +
            "• En la ficha de la clase, las bajas y los cambios de la lista de espera se guardan al momento. " +
            "«Guardar» solo guarda los datos de la clase.\n" +
            "• El máximo de alumnos no puede ser menor que el número de alumnos ya inscritos.\n" +
            "• La columna «Apuntados / Máx» muestra la ocupación y «En espera» cuántas personas esperan plaza.\n" +
            "• «Eliminar Clase» borra la clase, da de baja a sus alumnos y borra su lista de espera.\n" +
            "• «🖨️ Imprimir Hoja Asistencia» genera la hoja de asistencia de la clase seleccionada.",
        [TextCode.Instructions_Waitlist_Title] = "⏳ Lista de espera",
        [TextCode.Instructions_Waitlist_Body] =
            "• Si una clase está completa, al apuntar a un usuario desde su ficha se ofrece añadirlo a la lista de espera.\n" +
            "• También se puede apuntar a alguien desde la ficha de la clase, en «Apuntar a la lista de espera». " +
            "Si la clase todavía tiene plazas, se ofrece inscribirlo directamente.\n" +
            "• La lista va por orden de solicitud: el primero es quien lleva más tiempo esperando.\n" +
            "• Cuando queda una plaza libre (una baja, un usuario borrado o un aumento del máximo), " +
            "la aplicación ofrece inscribir al primero de la lista. Si se responde «No», sigue en la lista.\n" +
            "• «✖ Quitar de lista» saca a la persona seleccionada de la lista de espera.\n" +
            "• En la ficha del usuario, «⏳ En lista de espera» muestra las clases en las que espera y su posición.",
        [TextCode.Instructions_Documents_Title] = "🪪 Documentos del usuario",
        [TextCode.Instructions_Documents_Body] =
            "• Con uno o varios usuarios seleccionados se imprimen el carnet («🪪 Imprimir Carnet») " +
            "y la hoja de inscripción («📋 Imprimir Hoja de Inscripción»).\n" +
            "• Todos los PDF se guardan en la carpeta Documentos de Windows y se abren automáticamente.",
        [TextCode.Instructions_Reports_Title] = "🖨️ Listados",
        [TextCode.Instructions_Reports_Body] =
            "• En la Sección de Listados se generan en PDF: socios, enseñantes, todas las clases, " +
            "usuarios por clase y listas de espera.\n" +
            "• Cada listado se guarda en Documentos con la fecha y la hora en el nombre y se abre al terminar.",
        [TextCode.Instructions_Settings_Title] = "⚙️ Ajustes",
        [TextCode.Instructions_Settings_Body] =
            "• «⚙️ Ajustes» (en Inicio o en la Tabla de Usuarios) cambia el período de renovación en meses, " +
            "el coste de renovación y el coste por clase.\n" +
            "• Los nuevos valores se aplican a las renovaciones que se registren a partir de ese momento. " +
            "Los recibos ya emitidos no cambian.",
        [TextCode.Instructions_Data_Title] = "💾 Datos y copias de seguridad",
        [TextCode.Instructions_Data_Body] =
            "• Los datos se guardan en este equipo, en la carpeta %LOCALAPPDATA%\\CONEX.\n" +
            "• Cada día, al abrir la aplicación, se hace una copia de seguridad en la subcarpeta «backups». " +
            "Se conservan las 10 copias más recientes.",

        // ── Tabla de clases ───────────────────────────────────────────────────
        [TextCode.Activities_Header] = "Tabla de Clases y Actividades",
        [TextCode.Activities_GoToUsers] = "Ir a Usuarios ➔",
        [TextCode.Activities_Add] = "Añadir Nueva Actividad",
        [TextCode.Activities_Delete] = "Eliminar Clase",
        [TextCode.Activities_PrintAttendance] = "🖨️ Imprimir Hoja Asistencia",
        [TextCode.Activities_SearchTooltip] = "Buscar por nombre de actividad, tutor o aula...",
        [TextCode.Activities_ColSchedule] = "Día y Hora",
        [TextCode.Activities_ColOccupancy] = "Apuntados / Máx",
        [TextCode.Activities_ColWaitlist] = "En espera",
        [TextCode.Activities_OccupancyUnlimited] = "{0} / sin límite",
        [TextCode.Activities_OccupancyFull] = "{0} · COMPLETA",
        [TextCode.Activities_DisplayLabelFull] = "{0} — COMPLETA ({1} en espera)",
        [TextCode.Activities_LoadError] = "Error cargando actividades: {0}",
        [TextCode.Activities_DeleteConfirm] = "¿Seguro que quieres eliminar la clase \"{0}\"?{1}",
        [TextCode.Activities_DeleteDetails] =
            "\n\nSe darán de baja sus {0} alumnos y se borrará su lista de espera ({1}).",
        [TextCode.Activities_DeleteError] = "Error al eliminar la clase: {0}",

        // ── Ficha de clase ────────────────────────────────────────────────────
        [TextCode.AddActivity_TitleNew] = "Añadir Nueva Actividad",
        [TextCode.AddActivity_TitleEdit] = "Editar Actividad",
        [TextCode.AddActivity_NameLabel] = "Nombre de la Actividad:",
        [TextCode.AddActivity_TutorLabel] = "Tutor:",
        [TextCode.AddActivity_ClassroomLabel] = "Aula:",
        [TextCode.AddActivity_MaxStudentsLabel] = "Máx. Alumnos:",
        [TextCode.AddActivity_ScheduleLabel] = "Día y Hora:",
        [TextCode.AddActivity_EnrolledLabel] = "Alumnos Apuntados:",
        [TextCode.AddActivity_RemoveStudentButton] = "✖ Quitar\nalumno",
        [TextCode.AddActivity_WaitlistLabel] = "⏳ Lista de espera:",
        [TextCode.AddActivity_WaitlistOrderHint] = " (por orden de solicitud)",
        [TextCode.AddActivity_AddToWaitlistLabel] = "Apuntar a la lista de espera (escribe para buscar):",
        [TextCode.AddActivity_CloseTooltip] =
            "Cierra sin guardar los datos de la clase (los cambios de alumnos y lista de espera ya están guardados)",
        [TextCode.AddActivity_RemoveStudentConfirm] = "¿Eliminar a \"{0}\" de esta clase?",
        [TextCode.AddActivity_RemoveStudentTitle] = "Confirmar baja",
        [TextCode.AddActivity_RemoveStudentError] = "Error al eliminar al alumno",
        [TextCode.AddActivity_RemoveWaitlistConfirm] = "¿Quitar a \"{0}\" de la lista de espera?",
        [TextCode.AddActivity_RemoveWaitlistTitle] = "Confirmar baja de lista de espera",
        [TextCode.AddActivity_RemoveWaitlistError] = "Error al quitar de la lista de espera",
        [TextCode.AddActivity_FreeSeatsMessage] =
            "La clase todavía tiene plazas libres ({0}).\n\n¿Inscribir directamente a {1}?",
        [TextCode.AddActivity_FreeSeatsTitle] = "Hay plazas libres",
        [TextCode.AddActivity_AddToWaitlistError] = "Error al apuntar a la lista de espera",
        [TextCode.AddActivity_RefreshError] = "Error al actualizar la ficha: {0}",
        [TextCode.AddActivity_DuplicateTitle] = "Actividad duplicada",
        [TextCode.AddActivity_SaveError] = "Error al guardar la actividad: {0}",

        // ── Tabla de usuarios ─────────────────────────────────────────────────
        [TextCode.Users_GoToClasses] = "Ir a Clases ➔",
        [TextCode.Users_Add] = "Añadir Nuevo Usuario",
        [TextCode.Users_Delete] = "Eliminar Usuario",
        [TextCode.Users_Renew] = "🔄 Renovar",
        [TextCode.Users_RenewTooltip] = "Registra la renovación del usuario seleccionado con la fecha de hoy",
        [TextCode.Users_PrintBadge] = "🪪 Imprimir Carnet",
        [TextCode.Users_PrintRegistrationForm] = "📋 Imprimir Hoja de Inscripción",
        [TextCode.Users_PrintReceipt] = "🧾 Imprimir Recibo de Renovación",
        [TextCode.Users_Settings] = "⚙️ Ajustes",
        [TextCode.Users_LegendExpiringSoon] = "Vence en ≤ 30 días",
        [TextCode.Users_LegendExpired] = "Vencido",
        [TextCode.Users_SearchTooltip] = "Buscar por nombre, apellido, DNI, teléfono, correo...",
        [TextCode.Users_ColLastRenewal] = "Última Renovación",
        [TextCode.Users_ColNextRenewal] = "Próxima Renovación",
        [TextCode.Users_NoRenewals] = "Sin renovaciones",
        [TextCode.Users_DeleteConfirmSingle] = "¿Seguro que quieres eliminar a {0} {1}?",
        [TextCode.Users_DeleteConfirmMany] = "¿Seguro que quieres eliminar a los {0} usuarios seleccionados?\n\n{1}",
        [TextCode.Users_DeleteError] = "Error al eliminar usuarios: {0}",
        [TextCode.Users_RenewalWindowTitle] = "🔄 Renovación: {0} {1}{2}",
        [TextCode.Users_RenewalError] = "Error al procesar la renovación: {0}",
        [TextCode.Users_NoRenewalsSingle] = "Este usuario no tiene renovaciones registradas:",
        [TextCode.Users_NoRenewalsMany] = "Estos usuarios no tienen renovaciones registradas:",
        [TextCode.Users_NoRenewalsMessage] =
            "{0}\n\n{1}\n\nUsa «🔄 Renovar» para registrar una renovación y generar su recibo.",
        [TextCode.Users_ReceiptError] = "Error al generar el recibo de renovación:\n\n{0}",
        [TextCode.Users_DocumentBadge] = "el carnet",
        [TextCode.Users_DocumentRegistrationForm] = "la hoja de inscripción",
        [TextCode.Users_DocumentError] = "Error al generar {0}:\n\n{1}",

        // ── Ficha de usuario ──────────────────────────────────────────────────
        [TextCode.AddUser_TitleNew] = "Añadir Nuevo Usuario",
        [TextCode.AddUser_TitleEdit] = "Editar Usuario",
        [TextCode.AddUser_NameLabel] = "Nombre: *",
        [TextCode.AddUser_FirstSurnameLabel] = "Primer Apellido: *",
        [TextCode.AddUser_SecondSurnameLabel] = "Segundo Apellido:",
        [TextCode.AddUser_IdCardLabel] = "DNI / NIF: *",
        [TextCode.AddUser_PhoneLabel] = "Teléfono:",
        [TextCode.AddUser_EmailLabel] = "Correo Electrónico:",
        [TextCode.AddUser_AddressLabel] = "Dirección:",
        [TextCode.AddUser_TownLabel] = "Localidad:",
        [TextCode.AddUser_IsPartner] = "Es Socio",
        [TextCode.AddUser_IsTutor] = "Es Tutor",
        [TextCode.AddUser_AddToClassLabel] = "Añadir a Clase/Actividad:",
        [TextCode.AddUser_AddToClassTooltip] =
            "Si eliges una clase completa, se te ofrecerá apuntar al usuario a la lista de espera",
        [TextCode.AddUser_FullClassesHint] =
            "Las clases completas se pueden elegir para apuntarse a su lista de espera.",
        [TextCode.AddUser_EnrolledClassesLabel] = "Clases Apuntado:",
        [TextCode.AddUser_RemoveFromClassButton] = "✖ Quitar\nde clase",
        [TextCode.AddUser_InWaitlistLabel] = "⏳ En lista de espera:",
        [TextCode.AddUser_RequiredFieldsHint] = "* Campos obligatorios",
        [TextCode.AddUser_WaitlistPosition] = "#{0} en la lista",
        [TextCode.AddUser_WaitlistPending] = "nueva: se apuntará al guardar",
        [TextCode.AddUser_LoadClassesError] = "Error cargando clases: {0}",
        [TextCode.AddUser_WaitingOne] = "1 persona",
        [TextCode.AddUser_WaitingMany] = "{0} personas",
        [TextCode.AddUser_ClassFullMessage] =
            "La clase \"{0}\" está completa ({1}).\n" +
            "Ahora mismo hay {2} en la lista de espera.\n\n" +
            "¿Añadir al usuario a la lista de espera?",
        [TextCode.AddUser_WaitlistWarnings] =
            "El usuario se ha guardado, pero algunas listas de espera no se han podido actualizar:\n\n{0}",
        [TextCode.AddUser_SaveError] = "Error al guardar el usuario: {0}",
        [TextCode.Validation_NameRequired] = "El nombre es obligatorio.",
        [TextCode.Validation_SurnameRequired] = "El primer apellido es obligatorio.",
        [TextCode.Validation_IdCardRequired] = "El DNI/NIF es obligatorio.",
        [TextCode.Validation_EmailInvalid] = "El correo electrónico no tiene un formato válido.",

        // ── Lista de espera (promoción) ──────────────────────────────────────
        [TextCode.Promotion_OnlyOne] = "Es la única persona en espera.",
        [TextCode.Promotion_OneRemaining] = "Después quedará 1 persona en espera.",
        [TextCode.Promotion_ManyRemaining] = "Después quedarán {0} personas en espera.",
        [TextCode.Promotion_Message] =
            "Hay una plaza libre en \"{0}\".\n\n" +
            "¿Inscribir a {1} (1º en la lista de espera)?\n\n{2}",
        [TextCode.Promotion_Title] = "Plaza libre",
        [TextCode.Promotion_EnrollError] = "Error al inscribir desde la lista de espera: {0}",

        // ── Selección de clases para el recibo ────────────────────────────────
        [TextCode.RenewalSelection_WindowTitle] = "🔄 Seleccionar clases para el recibo",
        [TextCode.RenewalSelection_Header] = "¿Qué clases se incluyen en el recibo?",
        [TextCode.RenewalSelection_Description] =
            "Marca las clases que quieres que aparezcan en el recibo de renovación. Todas están seleccionadas por defecto.",
        [TextCode.RenewalSelection_Empty] = "Este usuario no está inscrito en ninguna clase.",
        [TextCode.RenewalSelection_TutorFormat] = "Tutor/a: {0}",
        [TextCode.RenewalSelection_Confirm] = "✔ Confirmar y generar recibo",

        // ── Ajustes ───────────────────────────────────────────────────────────
        [TextCode.Settings_WindowTitle] = "⚙️ Ajustes de la Aplicación",
        [TextCode.Settings_Header] = "Configuración General",
        [TextCode.Settings_RenewalPeriod] = "Período de renovación (meses)",
        [TextCode.Settings_RenewalCost] = "Coste de renovación (€)",
        [TextCode.Settings_ClassCost] = "Coste por clase (€)",
        [TextCode.Settings_LoadError] = "Error al cargar la configuración: {0}",
        [TextCode.Settings_InvalidPeriod] = "El período de renovación debe ser mayor que cero.",
        [TextCode.Settings_Saved] = "✔ Configuración guardada correctamente.",
        [TextCode.Settings_SaveError] = "Error al guardar: {0}",

        // ── Sección de listados ───────────────────────────────────────────────
        [TextCode.Reports_Section] = "Sección de Listados",
        [TextCode.Reports_Prompt] = "Selecciona un listado para generar el PDF:",
        [TextCode.Reports_PrintPartners] = "🖨️ Imprimir Listado de Socios",
        [TextCode.Reports_PrintTutors] = "🖨️ Imprimir Listado de Enseñantes",
        [TextCode.Reports_PrintTotalClasses] = "🖨️ Imprimir Listado de Clases Totales",
        [TextCode.Reports_PrintUsersPerClass] = "🖨️ Imprimir Listado de Usuarios por Clase",
        [TextCode.Reports_PrintWaitlists] = "⏳ Imprimir Listas de Espera",
        [TextCode.Reports_GenerateError] = "Error al generar el listado: {0}",

        // ── PDF: comunes ──────────────────────────────────────────────────────
        [TextCode.Pdf_Page] = "Página ",
        [TextCode.Pdf_Of] = " de ",
        [TextCode.Pdf_GeneratedAt] = "Generado el: {0:dd/MM/yyyy HH:mm}",
        [TextCode.Pdf_AssociationName] = "Asociación CONEX",
        [TextCode.Pdf_IdCardNie] = "DNI / NIE",
        [TextCode.Pdf_FirstSurname] = "Primer apellido",
        [TextCode.Pdf_SecondSurname] = "Segundo apellido",
        [TextCode.Pdf_Email] = "Correo electrónico",
        [TextCode.Pdf_Address] = "Dirección",
        [TextCode.Pdf_Town] = "Localidad",
        [TextCode.Pdf_MemberSignature] = "Firma del interesado/a",
        [TextCode.Pdf_MemberNumber] = "Nº de socio",
        [TextCode.Pdf_PartnerTutor] = "Socio / Tutor",

        // ── PDF: hoja de asistencia ───────────────────────────────────────────
        [TextCode.Attendance_FilePrefix] = "Asistencia",
        [TextCode.Attendance_Title] = "Hoja de Asistencia: {0}",
        [TextCode.Attendance_Day] = "Día: ",
        [TextCode.Attendance_Time] = "Hora: ",
        [TextCode.Attendance_Classroom] = "Aula/Modalidad: ",
        [TextCode.Attendance_Teacher] = "Enseñante: ",
        [TextCode.Attendance_NoStudents] = "No hay alumnos matriculados en esta clase.",

        // ── PDF: listados ─────────────────────────────────────────────────────
        [TextCode.Report_PartnersTitle] = "Listado de Socios",
        [TextCode.Report_PartnersFilePrefix] = "Listado_Socios",
        [TextCode.Report_TutorsTitle] = "Listado de Enseñantes",
        [TextCode.Report_TutorsFilePrefix] = "Listado_Enseñantes",
        [TextCode.Report_TotalClassesTitle] = "Listado Total de Clases",
        [TextCode.Report_TotalClassesFilePrefix] = "Listado_Clases",
        [TextCode.Report_UsersPerClassTitle] = "Listado de Usuarios por Clase",
        [TextCode.Report_UsersPerClassFilePrefix] = "Listado_Usuarios_Por_Clase",
        [TextCode.Report_WaitlistsTitle] = "Listas de Espera",
        [TextCode.Report_WaitlistsFilePrefix] = "Listas_Espera",
        [TextCode.Report_EmailHeader] = "Email",
        [TextCode.Report_TownHeader] = "Población",
        [TextCode.Report_ClassInfo] = "\nAula: {0} | Horario: {1} | Alumnos: {2}",
        [TextCode.Report_NoStudentsEnrolled] = "Sin alumnos matriculados.",
        [TextCode.Report_WaitlistsEmpty] = "No hay nadie en ninguna lista de espera.",
        [TextCode.Report_WaitlistClassInfo] = "\nAula: {0} | Horario: {1} | Plazas: {2} | En espera: {3}",
        [TextCode.Report_Person] = "Persona",
        [TextCode.Report_JoinedAt] = "Apuntada el",

        // ── PDF: carnet ───────────────────────────────────────────────────────
        [TextCode.Badge_FilePrefix] = "Carnet_Usuario",
        [TextCode.Badge_Number] = "Nº Carnet: {0}",

        // ── PDF: hoja de inscripción ──────────────────────────────────────────
        [TextCode.RegForm_FilePrefix] = "Hoja_Inscripcion",
        [TextCode.RegForm_Title] = "HOJA DE INSCRIPCIÓN",
        [TextCode.RegForm_SectionPersonal] = "DATOS PERSONALES",
        [TextCode.RegForm_SectionActivities] = "ACTIVIDADES INSCRITAS",
        [TextCode.RegForm_SectionSignature] = "DECLARACIÓN Y FIRMA",
        [TextCode.RegForm_Disclaimer] =
            "El/la abajo firmante declara que los datos facilitados son verídicos y acepta " +
            "las condiciones de participación de la Asociación CONEX.",
        [TextCode.RegForm_NoActivities] = "Sin actividades inscritas.",
        [TextCode.RegForm_ActivityItem] = "• ID de actividad: {0}",
        [TextCode.RegForm_Date] = "Fecha: {0:dd/MM/yyyy}",
        [TextCode.RegForm_AssociationSignature] = "Firma y sello de la asociación",
        [TextCode.RegForm_Footer] = "Nº de socio: {0}  |  Generado el {1:dd/MM/yyyy HH:mm}",

        // ── PDF: recibo de renovación ─────────────────────────────────────────
        [TextCode.Receipt_FilePrefix] = "Recibo_Renovacion",
        [TextCode.Receipt_Title] = "RECIBO DE RENOVACIÓN",
        [TextCode.Receipt_SectionMemberData] = "DATOS DEL SOCIO",
        [TextCode.Receipt_SectionConcept] = "CONCEPTO",
        [TextCode.Receipt_Description] = "Descripción",
        [TextCode.Receipt_Amount] = "Importe",
        [TextCode.Receipt_Total] = "TOTAL",
        [TextCode.Receipt_AssociationSignature] = "Sello y firma de la asociación",
        [TextCode.Receipt_Number] = "Nº de recibo",
        [TextCode.Receipt_RenewalDate] = "Fecha de renovación",
        [TextCode.Receipt_ValidUntil] = "Válido hasta",
        [TextCode.Receipt_FullName] = "Nombre completo",
        [TextCode.Receipt_Type] = "Tipo",
        [TextCode.Receipt_Period] = "Periodo: {0:dd/MM/yyyy} – {1:dd/MM/yyyy}",
        [TextCode.Receipt_Class] = "Clase: {0}",
        [TextCode.Receipt_FeeAnnual] = "Cuota anual de renovación de socio",
        [TextCode.Receipt_FeeMonthly] = "Cuota mensual de renovación de socio",
        [TextCode.Receipt_FeeMonths] = "Cuota de renovación de socio ({0} meses)",
        [TextCode.Receipt_Fee] = "Cuota de renovación de socio",
        [TextCode.Receipt_Footer] = "Documento generado el {0:dd/MM/yyyy HH:mm}  |  {1}",
    };
}
