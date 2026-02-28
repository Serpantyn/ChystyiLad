using ChystyiLad.DTO.Post;
using ChystyiLad.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostsController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostViewDto>>> GetAllPosts()
        {
            long? currentUserId = null;
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userIdStr))
            {
                currentUserId = long.Parse(userIdStr);
            }

            var posts = await _postService.GetAllPostsAsync(currentUserId);
            return Ok(posts);
        }

        [HttpGet("{postId}", Name = "GetPostById")]
        public async Task<ActionResult<PostViewDto>> GetPostById(long postId)
        {
            long? currentUserId = null;
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userIdStr))
            {
                currentUserId = long.Parse(userIdStr);
            }

            var post = await _postService.GetPostByIdAsync(postId, currentUserId);

            if (post == null)
            {
                return NotFound();
            }
            return Ok(post);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<PostViewDto>> CreatePost([FromBody] PostCreateDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();

            dto.UserId = long.Parse(userIdStr);

            var createdPost = await _postService.CreatePostAsync(dto);

            return CreatedAtAction(
                nameof(GetPostById),
                new { postId = createdPost.Id },
                createdPost
            );
        }

        [Authorize]
        [HttpPut("{postId}")]
        public async Task<IActionResult> UpdatePost(long postId, [FromBody] PostUpdateDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();

            long currentUserId = long.Parse(userIdStr);

            try
            {
                await _postService.UpdatePostAsync(postId, dto, currentUserId);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("{postId}")]
        public async Task<IActionResult> DeletePost(long postId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();

            long currentUserId = long.Parse(userIdStr);

            try
            {
                await _postService.DeletePostAsync(postId, currentUserId);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}