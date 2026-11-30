using CONEX_APP.Domain.Entities;
using CONEX_APP.Domain.Exceptions;
using CONEX_APP.Domain.Interfaces;
using CONEX_APP.MainApplication.DTOs;
using CONEX_APP.MainApplication.UseCases.Registrations;
using CONEX_APP.Localization;

namespace CONEX_APP.MainApplication.UseCases.Users;

public class UpdateUserUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IActivityRepository _activityRepository;

    public UpdateUserUseCase(IUserRepository userRepository, IActivityRepository activityRepository)
    {
        _userRepository = userRepository;
        _activityRepository = activityRepository;
    }

    public async Task ExecuteAsync(UpdateUserDto dto)
    {
        bool exists = await _userRepository.ExistsAsync(dto.IdCard, dto.Name, dto.Surname, dto.SecondSurname, excludeId: dto.Id);
        if (exists)
            throw new DuplicateEntityException(
                TextBuilder.Get(TextCode.Error_DuplicateUserOther, $"{dto.Name} {dto.Surname} {dto.SecondSurname}").Trim());

        User current = await _userRepository.GetByIdAsync(dto.Id)
            ?? throw new DomainException(TextBuilder.Get(TextCode.Error_UserNoLongerExists));

        HashSet<int> currentActivityIds = current.Activities.Select(a => a.Id).ToHashSet();
        IEnumerable<int> newActivityIds = dto.SelectedActivityIds.Where(id => !currentActivityIds.Contains(id));
        await EnrollmentRules.EnsureCapacityAsync(_activityRepository, newActivityIds);

        User user = new User
        {
            Id = dto.Id,
            Name = dto.Name,
            Surname = dto.Surname,
            SecondSurname = dto.SecondSurname,
            IdCard = dto.IdCard,
            Address = dto.Address,
            Location = dto.Location,
            Phone = dto.Phone,
            Email = dto.Email,
            IsPartner = dto.IsPartner,
            IsTutor = dto.IsTutor
        };

        await _userRepository.UpdateAsync(user, dto.SelectedActivityIds);
    }
}
