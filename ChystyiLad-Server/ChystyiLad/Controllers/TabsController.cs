using ChystyiLad.DTO.Tab;
using ChystyiLad.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace ChystyiLad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TabsController : ControllerBase
    {
        private readonly ITabService _tabService;

        public TabsController(ITabService tabService)
        {
            _tabService = tabService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TabViewDto>>> GetAllTabsForUser([FromQuery] long userId)
        {
            var tabs = await _tabService.GetAllTabsForUserAsync(userId);
            return Ok(tabs);
        }

        [HttpGet("{tabId}", Name = "GetTabById")]
        public async Task<ActionResult<TabViewDto>> GetTabById(long tabId)
        {
            var tab = await _tabService.GetTabByIdAsync(tabId);
            if (tab == null) return NotFound();
            return Ok(tab);
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<TabViewDto>> CreateTab([FromBody] TabCreateDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();

            dto.UserId = long.Parse(userIdStr);

            dto.IsPublic = true;

            var createdTab = await _tabService.CreateTabAsync(dto);

            return CreatedAtAction(
                nameof(GetTabById),
                new { tabId = createdTab.Id },
                createdTab
            );
        }

        [Authorize]
        [HttpPut("{tabId}")]
        public async Task<IActionResult> UpdateTab(long tabId, [FromBody] TabUpdateDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            long userId = long.Parse(userIdStr);

            try
            {
                await _tabService.UpdateTabAsync(tabId, dto, userId);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return Forbid(ex.Message);
            }
        }

        [Authorize]
        [HttpDelete("{tabId}")]
        public async Task<IActionResult> DeleteTab(long tabId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdStr)) return Unauthorized();
            long userId = long.Parse(userIdStr);

            try
            {
                await _tabService.DeleteTabAsync(tabId, userId);
                return NoContent();
            }
            catch (ValidationException ex)
            {
                return Forbid(ex.Message);
            }
        }
    }
}