using AutoMapper;
using ChystyiLad.Data.Repositories.Interfaces;
using ChystyiLad.DTO.LookUp;
using ChystyiLad.Services.Interfaces;

namespace ChystyiLad.Services
{
    public class LookUpService : ILookUpService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public LookUpService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SkillLevelDto>> GetSkillLevelsAsync()
        {
            var skillLevels = await _unitOfWork.SkillLevelRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<SkillLevelDto>>(skillLevels);
        }

        public async Task<IEnumerable<InstrumentDto>> GetInstrumentsAsync()
        {
            var instruments = await _unitOfWork.InstrumentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<InstrumentDto>>(instruments);
        }

        public async Task<IEnumerable<DifficultyLevelDto>> GetDifficultyLevelsAsync()
        {
            var difficultyLevels = await _unitOfWork.DifficultyLevelRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DifficultyLevelDto>>(difficultyLevels);
        }
    }
}
