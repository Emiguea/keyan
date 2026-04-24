using Microsoft.AspNetCore.Mvc;
using ResearchDataManagementSystem.Core.Models;
using ResearchDataManagementSystem.Core.Services;

namespace ResearchDataManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly ReportGenerationService _reportGenerationService;
        private readonly ExperimentDataService _experimentDataService;

        public ReportController(
            ReportGenerationService reportGenerationService,
            ExperimentDataService experimentDataService)
        {
            _reportGenerationService = reportGenerationService;
            _experimentDataService = experimentDataService;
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

        [HttpGet("chartdata")]
        public async Task<ActionResult<ChartData>> GetChartData(
            [FromQuery] int? experimentId = null,
            [FromQuery] int? experimentTypeId = null,
            [FromQuery] int? researcherId = null,
            [FromQuery] string? dataType = null,
            [FromQuery] string? dataPointName = null,
            [FromQuery] DateTime? startTime = null,
            [FromQuery] DateTime? endTime = null,
            [FromQuery] string chartType = "line")
        {
            var data = await _experimentDataService.MultiDimensionQueryAsync(
                experimentId,
                experimentTypeId,
                researcherId,
                dataType,
                dataPointName,
                startTime,
                endTime);

            var chartData = _reportGenerationService.PrepareChartData(data, chartType);
            return Ok(chartData);
        }

        [HttpPost("generate/markdown")]
        public async Task<ActionResult<string>> GenerateMarkdownReport(
            [FromBody] ReportRequest request)
        {
            var data = await _experimentDataService.MultiDimensionQueryAsync(
                request.ExperimentId,
                request.ExperimentTypeId,
                request.ResearcherId,
                request.DataType,
                request.DataPointName,
                request.StartTime,
                request.EndTime);

            var experiment = new Experiment
            {
                Id = request.ExperimentId ?? 0,
                Title = request.ExperimentTitle ?? "实验数据分析报告",
                Description = request.Description,
                StartTime = request.StartTime ?? DateTime.UtcNow.AddDays(-7),
                EndTime = request.EndTime ?? DateTime.UtcNow,
                Researcher = new Researcher
                {
                    FirstName = request.ResearcherName?.Split(' ').FirstOrDefault() ?? "Unknown",
                    LastName = request.ResearcherName?.Split(' ').Skip(1).FirstOrDefault() ?? "User"
                }
            };

            var reportContent = await _reportGenerationService.GenerateExperimentReportAsync(
                experiment,
                data,
                request.ReportTitle ?? "科研数据分析报告",
                request.ReportType ?? "analysis");

            var markdown = _reportGenerationService.GenerateMarkdownReport(reportContent);
            return Ok(markdown);
        }

        [HttpPost("generate/csv")]
        public async Task<IActionResult> GenerateCsvReport(
            [FromBody] ReportRequest request)
        {
            var data = await _experimentDataService.MultiDimensionQueryAsync(
                request.ExperimentId,
                request.ExperimentTypeId,
                request.ResearcherId,
                request.DataType,
                request.DataPointName,
                request.StartTime,
                request.EndTime);

            var experiment = new Experiment
            {
                Id = request.ExperimentId ?? 0,
                Title = request.ExperimentTitle ?? "实验数据分析报告",
                Description = request.Description,
                StartTime = request.StartTime ?? DateTime.UtcNow.AddDays(-7),
                EndTime = request.EndTime ?? DateTime.UtcNow,
                Researcher = new Researcher
                {
                    FirstName = request.ResearcherName?.Split(' ').FirstOrDefault() ?? "Unknown",
                    LastName = request.ResearcherName?.Split(' ').Skip(1).FirstOrDefault() ?? "User"
                }
            };

            var reportContent = await _reportGenerationService.GenerateExperimentReportAsync(
                experiment,
                data,
                request.ReportTitle ?? "科研数据分析报告",
                request.ReportType ?? "analysis");

            var csvBytes = _reportGenerationService.GenerateCsvReport(reportContent);

            var fileName = $"Report_{DateTime.UtcNow:yyyyMMddHHmmss}.csv";
            return File(csvBytes, "text/csv", fileName);
        }

        [HttpPost("generate/excel")]
        public async Task<IActionResult> GenerateExcelReport(
            [FromBody] ReportRequest request)
        {
            var data = await _experimentDataService.MultiDimensionQueryAsync(
                request.ExperimentId,
                request.ExperimentTypeId,
                request.ResearcherId,
                request.DataType,
                request.DataPointName,
                request.StartTime,
                request.EndTime);

            var dataList = data.ToList();
            var importExportService = HttpContext.RequestServices.GetService<DataImportExportService>();
            var excelBytes = importExportService?.ExportToExcel(dataList) ?? new byte[0];

            var fileName = $"Report_{DateTime.UtcNow:yyyyMMddHHmmss}.xlsx";
            return File(excelBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
        }
    }

    public class ReportRequest
    {
        public int? ExperimentId { get; set; }
        public int? ExperimentTypeId { get; set; }
        public int? ResearcherId { get; set; }
        public string? DataType { get; set; }
        public string? DataPointName { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public string? ReportTitle { get; set; }
        public string? ReportType { get; set; }
        public string? ExperimentTitle { get; set; }
        public string? Description { get; set; }
        public string? ResearcherName { get; set; }
    }
}
