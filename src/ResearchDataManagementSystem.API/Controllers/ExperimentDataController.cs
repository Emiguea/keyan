using Microsoft.AspNetCore.Mvc;
using ResearchDataManagementSystem.Core.Models;
using ResearchDataManagementSystem.Core.Services;

namespace ResearchDataManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExperimentDataController : ControllerBase
    {
        private readonly ExperimentDataService _experimentDataService;

        public ExperimentDataController(ExperimentDataService experimentDataService)
        {
            _experimentDataService = experimentDataService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ExperimentData>>> GetAll()
        {
            var data = await _experimentDataService.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ExperimentData>> GetById(int id)
        {
            var data = await _experimentDataService.GetByIdAsync(id);
            if (data == null)
            {
                return NotFound();
            }
            return Ok(data);
        }

        [HttpGet("experiment/{experimentId}")]
        public async Task<ActionResult<IEnumerable<ExperimentData>>> GetByExperimentId(int experimentId)
        {
            var data = await _experimentDataService.GetByExperimentIdAsync(experimentId);
            return Ok(data);
        }

        [HttpGet("datatype/{dataType}")]
        public async Task<ActionResult<IEnumerable<ExperimentData>>> GetByDataType(string dataType)
        {
            var data = await _experimentDataService.GetByDataTypeAsync(dataType);
            return Ok(data);
        }

        [HttpGet("timerange")]
        public async Task<ActionResult<IEnumerable<ExperimentData>>> GetByTimeRange(
            [FromQuery] DateTime startTime,
            [FromQuery] DateTime endTime)
        {
            var data = await _experimentDataService.GetByTimeRangeAsync(startTime, endTime);
            return Ok(data);
        }

        [HttpGet("query")]
        public async Task<ActionResult<IEnumerable<ExperimentData>>> MultiDimensionQuery(
            [FromQuery] int? experimentId = null,
            [FromQuery] int? experimentTypeId = null,
            [FromQuery] int? researcherId = null,
            [FromQuery] string? dataType = null,
            [FromQuery] string? dataPointName = null,
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null,
            [FromQuery] double? minValue = null,
            [FromQuery] double? maxValue = null)
        {
            var data = await _experimentDataService.MultiDimensionQueryAsync(
                experimentId,
                experimentTypeId,
                researcherId,
                dataType,
                dataPointName,
                startTime,
                endTime,
                minValue,
                maxValue);
            return Ok(data);
        }

        [HttpGet("statistics")]
        public async Task<ActionResult<DataStatistics>> GetStatistics(
            [FromQuery] int? experimentId = null,
            [FromQuery] int? experimentTypeId = null,
            [FromQuery] int? researcherId = null,
            [FromQuery] string? dataType = null,
            [FromQuery] string? dataPointName = null,
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null,
            [FromQuery] double? minValue = null,
            [FromQuery] double? maxValue = null)
        {
            var data = await _experimentDataService.MultiDimensionQueryAsync(
                experimentId,
                experimentTypeId,
                researcherId,
                dataType,
                dataPointName,
                startTime,
                endTime,
                minValue,
                maxValue);

            var statistics = await _experimentDataService.GetStatisticsAsync(data);
            return Ok(statistics);
        }

        [HttpPost]
        public async Task<ActionResult<ExperimentData>> Create([FromBody] ExperimentData experimentData)
        {
            await _experimentDataService.AddAsync(experimentData);
            return CreatedAtAction(nameof(GetById), new { id = experimentData.Id }, experimentData);
        }

        [HttpPost("bulk")]
        public async Task<ActionResult> CreateBulk([FromBody] IEnumerable<ExperimentData> experimentDataList)
        {
            await _experimentDataService.AddRangeAsync(experimentDataList);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExperimentData experimentData)
        {
            if (id != experimentData.Id)
            {
                return BadRequest();
            }

            var existingData = await _experimentDataService.GetByIdAsync(id);
            if (existingData == null)
            {
                return NotFound();
            }

            await _experimentDataService.UpdateAsync(experimentData);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingData = await _experimentDataService.GetByIdAsync(id);
            if (existingData == null)
            {
                return NotFound();
            }

            await _experimentDataService.DeleteAsync(id);
            return NoContent();
        }
    }
}
