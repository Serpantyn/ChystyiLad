using AutoMapper;
using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.DTO.Tab;
using ChystyiLad.Models;
using ChystyiLad.Services.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ChystyiLad.Services
{
    public class TabService : ITabService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TabService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<TabViewDto> CreateTabAsync(TabCreateDto dto)
        {
            var newTab = _mapper.Map<Tab>(dto);
            newTab.CreatedAt = DateTime.UtcNow;
            newTab.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.TabRepository.Add(newTab);
            await _unitOfWork.CommitAsync();

            var returnNew = await _unitOfWork.TabRepository.GetTabWithDetailsAsync(newTab.Id);
            var returnDto = _mapper.Map<TabViewDto>(returnNew);

            return returnDto;
        }

        public async Task DeleteTabAsync(long tabId, long userId)
        {
            var tab = await _unitOfWork.TabRepository.GetByIdAsync(tabId);
            if (tab == null)
            {
                return;
            }
            if (tab.UserId != userId)
            {
                throw new ValidationException("You are not authorized to delete this tab.");
            }

            _unitOfWork.TabRepository.Remove(tab);
            await _unitOfWork.CommitAsync();
        }

        public async Task<IEnumerable<TabViewDto>> GetAllTabsForUserAsync(long userId)
        {
            var tabs = await _unitOfWork.TabRepository.GetAllTabsForUserAsync(userId);
            return _mapper.Map<IEnumerable<TabViewDto>>(tabs);
        }

        public async Task<TabViewDto> GetTabByIdAsync(long tabId)
        {
            var tab = await _unitOfWork.TabRepository.GetTabWithDetailsAsync(tabId);
            if (tab == null)
            {
                return null;
            }
            return _mapper.Map<TabViewDto>(tab);
        }

        public async Task UpdateTabAsync(long tabId, TabUpdateDto dto, long userId)
        {
            var tab = await _unitOfWork.TabRepository.GetByIdAsync(tabId);

            if (tab == null)
            {
                throw new ValidationException("Tab not found.");
            }
            if (tab.UserId != userId)
            {
                throw new ValidationException("You are not authorized to update this tab.");
            }

            _mapper.Map(dto, tab);

            tab.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.TabRepository.Update(tab);
            await _unitOfWork.CommitAsync();
        }
    }
}
