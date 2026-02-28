using AutoMapper;
using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.DTO.Post;
using ChystyiLad.Models;
using ChystyiLad.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.Services
{
    public class PostService : IPostService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public PostService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PostViewDto> CreatePostAsync(PostCreateDto dto)
        {
            var newPost = _mapper.Map<Post>(dto);
            newPost.CreatedAt = DateTime.UtcNow; 

            _unitOfWork.PostRepository.Add(newPost);
            await _unitOfWork.CommitAsync();

            var returnNew = await _unitOfWork.PostRepository.GetPostWithDetailsAsync(newPost.Id);

            var returnDto = _mapper.Map<PostViewDto>(returnNew);

            returnDto.IsLikedByCurrentUser = false;

            return returnDto;
        }

        public async Task<IEnumerable<PostViewDto>> GetAllPostsAsync(long? currentUserId = null)
        {
            var posts = await _unitOfWork.PostRepository.GetAllPostsWithDetailsAsync();

            var dtos = new List<PostViewDto>();

            foreach (var post in posts)
            {
                var dto = _mapper.Map<PostViewDto>(post);

                if (currentUserId.HasValue)
                {
                    dto.IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == currentUserId.Value);
                }
                else
                {
                    dto.IsLikedByCurrentUser = false;
                }

                dtos.Add(dto);
            }

            return dtos;
        }

        public async Task<PostViewDto> GetPostByIdAsync(long postId, long? currentUserId = null)
        {
            var post = await _unitOfWork.PostRepository.GetPostWithDetailsAsync(postId);
            if (post == null)
            {
                return null;
            }

            var dto = _mapper.Map<PostViewDto>(post);

            if (currentUserId.HasValue)
            {
                dto.IsLikedByCurrentUser = post.Likes.Any(l => l.UserId == currentUserId.Value);
            }

            return dto;
        }

        public async Task DeletePostAsync(long postId, long userId)
        {
            var post = await _unitOfWork.PostRepository.GetByIdAsync(postId);
            if (post == null) return;

            if (post.UserId != userId)
            {
                throw new ValidationException("You are not authorized to delete this post.");
            }

            _unitOfWork.PostRepository.Remove(post);
            await _unitOfWork.CommitAsync();
        }

        public async Task UpdatePostAsync(long postId, PostUpdateDto dto, long userId)
        {
            var post = await _unitOfWork.PostRepository.GetByIdAsync(postId);
            if (post == null) throw new ValidationException("Post not found.");

            if (post.UserId != userId)
            {
                throw new ValidationException("You are not authorized to update this post.");
            }

            _mapper.Map(dto, post);

            _unitOfWork.PostRepository.Update(post);
            await _unitOfWork.CommitAsync();
        }
    }
}