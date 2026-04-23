using Microsoft.AspNetCore.Mvc;
using ResearchDataManagementSystem.Core.Models;
using ResearchDataManagementSystem.Core.Services;

namespace ResearchDataManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImportExportController : ControllerBase
    {
        private readonly DataImportExportService _importExportService;
        private readonly ExperimentDataService _experimentDataService;

        public ImportExportController(
            DataImportExportService importExportService,
            ExperimentDataService experimentDataService)
        {
            _importExportService = importExportService;
            _experimentDataService = experimentDataService;
        }

        [HttpPost("import/excel/{experimentId}")]
        public async Task<ActionResult<IEnumerable<ExperimentData>>> ImportFromExcel(
            int experimentId,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var supportedTypes = new[] {
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "application/vnd.ms-excel"
            };

            if (!supportedTypes.Contains(file.ContentType) &&
                !file.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) &&
                !file.FileName.EndsWith(".xls", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only Excel files (.xlsx, .xls) are supported.");
            }

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            var data = _importExportService.ImportFromExcel(memoryStream.ToArray(), experimentId);
            var dataList = data.ToList();

            if (dataList.Any())
            {
                await _experimentDataService.AddRangeAsync(dataList);
            }

            return Ok(new { ImportedCount = dataList.Count, Data = dataList });
        }

        [HttpPost("import/csv/{experimentId}")]
        public async Task<ActionResult<IEnumerable<ExperimentData>>> ImportFromCsv(
            int experimentId,
            IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded.");
            }

            var supportedTypes = new[] { "text/csv", "text/plain" };

            if (!supportedTypes.Contains(file.ContentType) &&
                !file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("Only CSV files (.csv) are supported.");
            }

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            var data = _importExportService.ImportFromCsv(memoryStream.ToArray(), experimentId);
            var dataList = data.ToList();

            if (dataList.Any())
            {
                await _experimentDataService.AddRangeAsync(dataList);
            }

            return Ok(new { ImportedCount = dataList.Count, Data = dataList });
        }

        [HttpGet("export/excel")]
        public async Task<IActionResult> ExportToExcel(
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

            var dataList = data.ToList();
            var excelBytes = _importExportService.ExportToExcel(dataList);

            var fileName = $"ExperimentData_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpGet("export/csv")]
        public async Task<IActionResult> ExportToCsv(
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

            var dataList = data.ToList();
            var csvBytes = _importExportService.ExportToCsv(dataList);

            var fileName = $"ExperimentData_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";
            return File(csvBytes, "text/csv", fileName);
        }

        [HttpPost("export/excel/list")]
        public IActionResult ExportListToExcel([FromBody] List<int> dataIds)
        {
            if (dataIds == null || !dataIds.Any())
            {
                return BadRequest("No data IDs provided.");
            }

            var data = _experimentDataService.GetAllAsync().Result
                .Where(d => dataIds.Contains(d.Id))
                .ToList();

            var excelBytes = _importExportService.ExportToExcel(data);

            var fileName = $"SelectedExperimentData_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }

        [HttpPost("export/csv/list")]
        public IActionResult ExportListToCsv([FromBody] List<int> dataIds)
        {
            if (dataIds == null || !dataIds.Any())
            {
                return BadRequest("No data IDs provided.");
            }

            var data = _experimentDataService.GetAllAsync().Result
                .Where(d => dataIds.Contains(d.Id))
                .ToList();

            var csvBytes = _importExportService.ExportToCsv(data);

            var fileName = $"SelectedExperimentData_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";
            return File(csvBytes, "text/csv", fileName);
        }
    }
}
