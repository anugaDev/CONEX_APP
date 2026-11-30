using CONEX_APP.Domain.Entities;
using CONEX_APP.Domain.Exceptions;
using CONEX_APP.Domain.Interfaces;
using CONEX_APP.MainApplication.DTOs;
using CONEX_APP.Localization;

namespace CONEX_APP.MainApplication.UseCases.Activities;

public class UpdateActivityUseCase
{
    private readonly IActivityRepository _activityRepository;

    public UpdateActivityUseCase(IActivityRepository activityRepository)
    {
        _activityRepository = activityRepository;
    }

    public async Task ExecuteAsync(UpdateActivityDto dto)
    {
        bool exists = await _activityRepository.ExistsAsync(dto.Name, excludeId: dto.Id);
        if (exists)
            throw new DuplicateEntityException(
                TextBuilder.Get(TextCode.Error_DuplicateActivityOther, dto.Name));

        Activity current = await _activityRepository.GetByIdAsync(dto.Id)
            ?? throw new DomainException(TextBuilder.Get(TextCode.Error_ActivityNoLongerExists));

        if (dto.MaxStudents < 0)
            throw new DomainException(TextBuilder.Get(TextCode.Error_NegativeCapacity));

        if (dto.MaxStudents > 0 && dto.MaxStudents < current.Students.Count)
            throw new DomainException(
                TextBuilder.Get(TextCode.Error_CapacityBelowEnrolled, current.Students.Count));

        Activity activity = new Activity
        {
            Id = dto.Id,
            Name = dto.Name,
            Tutor = dto.Tutor,
            Classroom = dto.Classroom,
            Date = dto.Date,
            MaxStudents = dto.MaxStudents
        };

        await _activityRepository.UpdateAsync(activity);
    }
}
