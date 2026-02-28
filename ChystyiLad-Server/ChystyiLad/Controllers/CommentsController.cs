using ChystyiLad.DTO.Comment;
using ChystyiLad.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChystyiLad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet("/api/posts/{postId}/comments")]
        public async Task<ActionResult<IEnumerable<CommentDto>>> GetCommentsForPost(long postId)
        {
            var comments = await _commentService.GetCommentsForPostAsync(postId);
            return Ok(comments);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<CommentDto>> CreateComment([FromBody] CommentCreateDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            dto.UserId = long.Parse(userIdStr);

            var createdComment = await _commentService.CreateCommentAsync(dto);
            return Ok(createdComment);
        }

        [Authorize]
        [HttpDelete("{commentId}")]
        public async Task<IActionResult> DeleteComment(long commentId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            try
            {
                await _commentService.DeleteCommentAsync(commentId, long.Parse(userIdStr));
                return NoContent();
            }
            catch { return Forbid(); }
        }
    }
}