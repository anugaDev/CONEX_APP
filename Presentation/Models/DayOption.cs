using CONEX_APP.Localization;

namespace CONEX_APP.Presentation.Models;

public sealed record DayOption(DayOfWeek Day)
{
    public static IEnumerable<DayOption> Week { get; } = new[]
    {
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday,
        DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    }.Select(day => new DayOption(day)).ToArray();

    public string Name => TextBuilder.DayName(Day);

    public override string ToString() => Name;
}
