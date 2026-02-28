using ChystyiLad.DTO.Tab;

namespace ChystyiLad.Services.Interfaces
{
    public interface ITabService
    {
        Task<IEnumerable<TabViewDto>> GetAllTabsForUserAsync(long userId);

        Task<TabViewDto> GetTabByIdAsync(long tabId);

        Task<TabViewDto> CreateTabAsync(TabCreateDto dto);

        Task UpdateTabAsync(long tabId, TabUpdateDto dto, long userId);
        
        Task DeleteTabAsync(long tabId, long userId);
    }
}
