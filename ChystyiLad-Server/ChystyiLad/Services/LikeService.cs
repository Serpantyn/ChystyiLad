using AutoMapper;
using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.DTO.Like;
using ChystyiLad.Models;
using ChystyiLad.Services.Interfaces;

namespace ChystyiLad.Services
{
    public class LikeService : ILikeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LikeService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> ToggleLikeAsync(LikeCreateDto dto)
        {
            var existingLike = await _unitOfWork.LikeRepository.GetLikeAsync(dto.UserId, dto.PostId, dto.CommentId);

            if (existingLike != null)
            {
                _unitOfWork.LikeRepository.Remove(existingLike);
                await _unitOfWork.CommitAsync();

                return false;
            }
            else
            {
                var newLike = _mapper.Map<Like>(dto);
                newLike.CreatedAt = DateTime.UtcNow;

                _unitOfWork.LikeRepository.Add(newLike);
                await _unitOfWork.CommitAsync();

                return true;
            }
        }
    }
}
