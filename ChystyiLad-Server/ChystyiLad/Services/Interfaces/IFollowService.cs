using ChystyiLad.DTO.Follow;

namespace ChystyiLad.Services.Interfaces
{
    public interface IFollowService
    {
        Task<bool> ToggleFollowAsync(FollowDto dto);
    }
}
