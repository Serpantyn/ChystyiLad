using ChystyiLad.DTO.LookUp;

namespace ChystyiLad.Services.Interfaces
{
    public interface ILookUpService
    {
        Task<IEnumerable<SkillLevelDto>> GetSkillLevelsAsync();
        Task<IEnumerable<InstrumentDto>> GetInstrumentsAsync();
        Task<IEnumerable<DifficultyLevelDto>> GetDifficultyLevelsAsync();
    }
}
