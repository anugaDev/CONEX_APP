using CONEX_APP.Localization;

namespace CONEX_APP.Domain.Exceptions;

public class ActivityFullException : DomainException
{
    public int ActivityId { get; }

    public string ActivityName { get; }

    public ActivityFullException(int activityId, string activityName)
        : base(TextBuilder.Get(TextCode.Error_ActivityFull, activityName))
    {
        ActivityId = activityId;
        ActivityName = activityName;
    }
}
