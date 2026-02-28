using ChystyiLad.DTO.Post;

namespace ChystyiLad.Services.Interfaces
{
    public interface IPostService
    {
        Task<IEnumerable<PostViewDto>> GetAllPostsAsync(long? currentUserId = null);
        Task<PostViewDto> GetPostByIdAsync(long postId, long? currentUserId = null);

        Task<PostViewDto> CreatePostAsync(PostCreateDto dto);

        Task UpdatePostAsync(long postId, PostUpdateDto dto, long userId);

        Task DeletePostAsync(long postId, long userId);
    }
}
