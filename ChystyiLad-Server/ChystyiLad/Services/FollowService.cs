using AutoMapper;
using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.DTO.Follow;
using ChystyiLad.Models;
using ChystyiLad.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.Services
{
    public class FollowService : IFollowService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FollowService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<bool> ToggleFollowAsync(FollowDto dto)
        {
            if (dto.FollowingId == dto.FollowerId)
            {
                throw new ValidationException("Cannot subscribe to yourself.");
            }

            var existingFollow = await _unitOfWork.FollowRepository.GetFollowAsync(dto.FollowerId, dto.FollowingId);

            if (existingFollow != null)
            {
                _unitOfWork.FollowRepository.Remove(existingFollow);
                await _unitOfWork.CommitAsync();

                return false;
            }
            else
            {
                var newFollow = _mapper.Map<Follow>(dto);
                newFollow.CreatedAt = DateTime.UtcNow;

                _unitOfWork.FollowRepository.Add(newFollow);
                await _unitOfWork.CommitAsync();

                return true;
            }
        }
    }
}
