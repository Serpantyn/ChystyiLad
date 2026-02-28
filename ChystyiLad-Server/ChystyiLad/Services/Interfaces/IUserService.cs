using ChystyiLad.DTO.User;

namespace ChystyiLad.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserViewDto>> GetAllUsersAsync();

        Task<UserViewDto> GetUserByIdAsync(long userId);

        Task<UserViewDto> CreateUserAsync(UserCreateDto dto);

        Task UpdateUserAsync(long userId, UserUpdateDto dto, long authTestUserId);

        Task DeleteUserAsync(long userId, long authTestUserId);
    }
}
