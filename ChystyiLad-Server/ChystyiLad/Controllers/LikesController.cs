using ChystyiLad.DTO.Like;
using ChystyiLad.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ChystyiLad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly ILikeService _likeService;

        public LikesController(ILikeService likeService)
        {
            _likeService = likeService;
        }

        [Authorize]
        [HttpPost("toggle")]
        public async Task<IActionResult> ToggleLike([FromBody] LikeCreateDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userIdStr == null) return Unauthorized();

            dto.UserId = long.Parse(userIdStr);

            var isLiked = await _likeService.ToggleLikeAsync(dto);
            return Ok(new { isLiked });
        }
    }
}