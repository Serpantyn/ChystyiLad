using ChystyiLad.DTO.Comment;

namespace ChystyiLad.Services.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentDto>> GetCommentsForPostAsync(long postId);
        Task<CommentDto> CreateCommentAsync(CommentCreateDto dto);
        Task DeleteCommentAsync(long commentId, long userId);
        Task<CommentDto> GetCommentByIdAsync(long commentId);
    }
}
