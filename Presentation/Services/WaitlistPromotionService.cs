using System.Windows;
using CONEX_APP.Domain.Exceptions;
using CONEX_APP.MainApplication.UseCases.Registrations;
using CONEX_APP.MainApplication.UseCases.Waitlists;
using CONEX_APP.Localization;

namespace CONEX_APP.Presentation.Services;

public class WaitlistPromotionService
{
    private readonly GetPromotionCandidateUseCase _getPromotionCandidateUseCase;
    private readonly EnrollUserUseCase _enrollUserUseCase;

    public WaitlistPromotionService(GetPromotionCandidateUseCase getPromotionCandidateUseCase, EnrollUserUseCase enrollUserUseCase)
    {
        _getPromotionCandidateUseCase = getPromotionCandidateUseCase;
        _enrollUserUseCase = enrollUserUseCase;
    }

    public async Task<bool> OfferPromotionsAsync(int activityId)
    {
        bool anyEnrolled = false;

        try
        {
            while (await _getPromotionCandidateUseCase.ExecuteAsync(activityId) is { } candidate)
            {
                string remaining = candidate.RemainingInWaitlist switch
                {
                    0 => TextBuilder.Get(TextCode.Promotion_OnlyOne),
                    1 => TextBuilder.Get(TextCode.Promotion_OneRemaining),
                    _ => TextBuilder.Get(TextCode.Promotion_ManyRemaining, candidate.RemainingInWaitlist)
                };

                MessageBoxResult answer = MessageBox.Show(
                    TextBuilder.Get(TextCode.Promotion_Message, candidate.ActivityName, candidate.UserFullName, remaining),
                    TextBuilder.Get(TextCode.Promotion_Title),
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (answer != MessageBoxResult.Yes)
                    break;

                await _enrollUserUseCase.ExecuteAsync(candidate.UserId, activityId);
                anyEnrolled = true;
            }
        }
        catch (DomainException ex)
        {
            MessageBox.Show(ex.Message, TextBuilder.Get(TextCode.Common_Waitlist), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(TextBuilder.Get(TextCode.Promotion_EnrollError, ex.Message), TextBuilder.Get(TextCode.Common_Error),
                MessageBoxButton.OK, MessageBoxImage.Error);
        }

        return anyEnrolled;
    }

    public async Task<bool> OfferPromotionsAsync(IEnumerable<int> activityIds)
    {
        bool anyEnrolled = false;
        foreach (int activityId in activityIds.Distinct())
            anyEnrolled |= await OfferPromotionsAsync(activityId);
        return anyEnrolled;
    }
}
