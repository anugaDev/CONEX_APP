using System;
using CONEX_APP.Localization;

namespace CONEX_APP.Presentation.Helpers;

public class ActivityDateCalculator
{
    public DateTime GetNextOccurrence(DayOfWeek day, string timeString)
    {
        int dayOffset = day == DayOfWeek.Sunday ? 7 : (int)day;

        int currentDayOfWeek = (int)DateTime.Today.DayOfWeek;
        if (currentDayOfWeek == 0) currentDayOfWeek = 7; 

        int daysToAdd = dayOffset - currentDayOfWeek;
        if (daysToAdd < 0) daysToAdd += 7; 

        DateTime date = DateTime.Today.AddDays(daysToAdd);
        TimeSpan time = TimeSpan.Parse(timeString);
        
        return date.Add(time);
    }

    public DateTime GetNextOccurrenceFromDate(DateTime referenceDate)
    {
        DateTime next = DateTime.Today;
        while (next.DayOfWeek != referenceDate.DayOfWeek)
        {
            next = next.AddDays(1);
        }
        return next.Add(referenceDate.TimeOfDay);
    }
}
