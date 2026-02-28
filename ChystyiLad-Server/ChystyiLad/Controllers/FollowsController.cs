using ChystyiLad.DTO.Follow;
using ChystyiLad.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FollowsController : ControllerBase
    {
        private readonly IFollowService _followService;

        public FollowsController(IFollowService followService)
        {
            _followService = followService;
        }

        [HttpPost("toggle")]
        public async Task<IActionResult> ToggleFollow([FromBody] FollowDto dto)
        {
            try
            {
                var isFollowing = await _followService.ToggleFollowAsync(dto);

                return Ok(new { isFollowing = isFollowing });
            }
            catch (ValidationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
