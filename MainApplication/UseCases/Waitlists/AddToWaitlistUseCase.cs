using CONEX_APP.Domain.Entities;
using CONEX_APP.Domain.Exceptions;
using CONEX_APP.Domain.Interfaces;
using CONEX_APP.Localization;

namespace CONEX_APP.MainApplication.UseCases.Waitlists;

public class AddToWaitlistUseCase
{
    private readonly IWaitlistRepository _waitlistRepository;
    private readonly IActivityRepository _activityRepository;

    public AddToWaitlistUseCase(IWaitlistRepository waitlistRepository, IActivityRepository activityRepository)
    {
        _waitlistRepository = waitlistRepository;
        _activityRepository = activityRepository;
    }

    public async Task ExecuteAsync(int userId, int activityId)
    {
        Activity activity = await _activityRepository.GetByIdAsync(activityId)
            ?? throw new DomainException(TextBuilder.Get(TextCode.Error_ActivityNoLongerExists));

        if (activity.Students.Any(s => s.Id == userId))
            throw new DomainException(TextBuilder.Get(TextCode.Error_UserAlreadyEnrolled, activity.Name));

        if (!activity.IsFull)
            throw new DomainException(
                TextBuilder.Get(TextCode.Error_ActivityHasFreeSeats, activity.Name));

        if (await _waitlistRepository.IsUserInWaitlistAsync(userId, activityId))
            throw new DomainException(TextBuilder.Get(TextCode.Error_UserAlreadyInWaitlist, activity.Name));

        await _waitlistRepository.AddAsync(new Waitlist
        {
            UserId = userId,
            ActivityId = activityId,
            JoinedAt = DateTime.Now
        });
    }
}
