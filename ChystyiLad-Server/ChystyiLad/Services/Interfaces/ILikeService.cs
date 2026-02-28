using ChystyiLad.DTO.Like;

namespace ChystyiLad.Services.Interfaces
{
    public interface ILikeService
    {
        Task<bool> ToggleLikeAsync(LikeCreateDto dto);
    }
}
