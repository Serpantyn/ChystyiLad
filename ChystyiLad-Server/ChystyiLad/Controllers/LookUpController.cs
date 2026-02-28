using ChystyiLad.DTO.LookUp;
using ChystyiLad.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChystyiLad.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LookUpController : ControllerBase
    {
        private readonly ILookUpService _lookupService;

        public LookUpController(ILookUpService lookupService)
        {
            _lookupService = lookupService;
        }

        [HttpGet("skill-levels")]
        public async Task<ActionResult<IEnumerable<SkillLevelDto>>> GetSkillLevels()
        {
            var levels = await _lookupService.GetSkillLevelsAsync();
            return Ok(levels);
        }

        [HttpGet("instruments")]
        public async Task<ActionResult<IEnumerable<InstrumentDto>>> GetInstruments()
        {
            var instruments = await _lookupService.GetInstrumentsAsync();
            return Ok(instruments);
        }

        [HttpGet("difficulty-levels")]
        public async Task<ActionResult<IEnumerable<DifficultyLevelDto>>> GetDifficultyLevels()
        {
            var levels = await _lookupService.GetDifficultyLevelsAsync();
            return Ok(levels);
        }
    }
}
