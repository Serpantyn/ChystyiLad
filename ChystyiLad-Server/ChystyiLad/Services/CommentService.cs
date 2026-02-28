using AutoMapper;
using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.DTO.Comment;
using ChystyiLad.Models;
using ChystyiLad.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.Services
{
    public class CommentService : ICommentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CommentService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<CommentDto> CreateCommentAsync(CommentCreateDto dto)
        {
            var newComment = _mapper.Map<Comment>(dto);
            newComment.CreatedAt = DateTime.UtcNow;

            _unitOfWork.CommentRepository.Add(newComment);
            await _unitOfWork.CommitAsync();

            var user = await _unitOfWork.UserRepository.GetByIdAsync(dto.UserId);

            var returnDto = _mapper.Map<CommentDto>(newComment);
            returnDto.AuthorUsername = user?.Username ?? "Unknown"; 
            returnDto.LikeCount = 0;

            return returnDto;
        }

        public async Task DeleteCommentAsync(long commentId, long userId)
        {
            var comment = await _unitOfWork.CommentRepository.GetByIdAsync(commentId);

            if (comment == null)
            {
                return;
            }

            if (comment.UserId != userId)
            {
                throw new ValidationException("You are not authorized to delete this comment.");
            }

            _unitOfWork.CommentRepository.Remove(comment);
            await _unitOfWork.CommitAsync();
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsForPostAsync(long postId)
        {
            var comments = await _unitOfWork.CommentRepository.GetCommentsForPostAsync(postId);
            return _mapper.Map<IEnumerable<CommentDto>>(comments);
        }

        public async Task<CommentDto> GetCommentByIdAsync(long commentId)
        {
            var comment = await _unitOfWork.CommentRepository.GetCommentWithDetailsAsync(commentId);

            if (comment == null)
            {
                return null;
            }

            return _mapper.Map<CommentDto>(comment);
        }
    }
}
