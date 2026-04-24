using System.Text;
using ResearchDataManagementSystem.Core.Models;

namespace ResearchDataManagementSystem.Core.Services
{
    public class ReportGenerationService
    {
        private readonly ExperimentDataService _experimentDataService;

        public ReportGenerationService(ExperimentDataService experimentDataService)
        {
            _experimentDataService = experimentDataService;
        }

        public ReportContent GenerateExperimentReport(
            Experiment experiment,
            IEnumerable<ExperimentData> data,
            string reportTitle,
            string reportType)
        {
            var statistics = _experimentDataService.GetStatistics(data);

            var reportContent = new ReportContent
            {
                Title = reportTitle,
                ExperimentTitle = experiment.Title,
                ExperimentDescription = experiment.Description,
                ResearcherName = experiment.Researcher?.FullName ?? "Unknown",
                ExperimentStartTime = experiment.StartTime,
                ExperimentEndTime = experiment.EndTime,
                GeneratedAt = DateTime.UtcNow,
                Statistics = statistics,
                DataPoints = data.ToList(),
                ReportType = reportType
            };

            return reportContent;
        }

        public string GenerateMarkdownReport(ReportContent report)
        {
            var sb = new StringBuilder();

            sb.AppendLine($"# {report.Title}");
            sb.AppendLine();
            sb.AppendLine("## 实验基本信息");
            sb.AppendLine();
            sb.AppendLine($"- **实验名称**: {report.ExperimentTitle}");
            sb.AppendLine($"- **实验描述**: {report.ExperimentDescription ?? "无描述"}");
            sb.AppendLine($"- **研究人员**: {report.ResearcherName}");
            sb.AppendLine($"- **开始时间**: {report.ExperimentStartTime:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"- **结束时间**: {report.ExperimentEndTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "进行中"}");
            sb.AppendLine($"- **报告生成时间**: {report.GeneratedAt:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();

            sb.AppendLine("## 数据统计分析");
            sb.AppendLine();
            sb.AppendLine($"- **总数据点数**: {report.Statistics.TotalCount}");
            sb.AppendLine($"- **数值型数据点**: {report.Statistics.NumericCount}");
            sb.AppendLine();

            if (report.Statistics.NumericCount > 0)
            {
                sb.AppendLine("### 数值统计");
                sb.AppendLine();
                sb.AppendLine($"- **最小值**: {report.Statistics.MinValue:F4}");
                sb.AppendLine($"- **最大值**: {report.Statistics.MaxValue:F4}");
                sb.AppendLine($"- **平均值**: {report.Statistics.AverageValue:F4}");
                sb.AppendLine($"- **中位数**: {report.Statistics.MedianValue:F4}");
                sb.AppendLine($"- **标准差**: {report.Statistics.StandardDeviation:F4}");
                sb.AppendLine();
            }

            sb.AppendLine("### 数据类型分布");
            sb.AppendLine();
            sb.AppendLine("| 数据类型 | 数量 |");
            sb.AppendLine("|---------|------|");
            foreach (var dt in report.Statistics.DataTypes)
            {
                sb.AppendLine($"| {dt.DataType} | {dt.Count} |");
            }
            sb.AppendLine();

            sb.AppendLine("## 数据详情");
            sb.AppendLine();
            sb.AppendLine("| ID | 数据点名称 | 单位 | 数据类型 | 数值 | 记录时间 | 备注 |");
            sb.AppendLine("|----|-----------|------|---------|------|---------|------|");

            foreach (var dp in report.DataPoints.Take(100))
            {
                var value = dp.Value?.ToString() ?? "N/A";
                var notes = dp.Notes ?? "N/A";
                sb.AppendLine($"| {dp.Id} | {dp.DataPointName} | {dp.Unit ?? "N/A"} | {dp.DataType} | {value} | {dp.RecordTime:yyyy-MM-dd HH:mm:ss} | {notes} |");
            }

            if (report.DataPoints.Count > 100)
            {
                sb.AppendLine();
                sb.AppendLine($"> 注：仅显示前100条数据记录，总共有 {report.DataPoints.Count} 条数据。");
            }

            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine($"*此报告由科研数据管理系统自动生成于 {report.GeneratedAt:yyyy-MM-dd HH:mm:ss}*");

            return sb.ToString();
        }

        public byte[] GenerateCsvReport(ReportContent report)
        {
            var sb = new StringBuilder();

            sb.AppendLine("Report Title,Experiment Title,Researcher,Start Time,End Time,Generated At");
            sb.AppendLine($"{EscapeCsvField(report.Title)},{EscapeCsvField(report.ExperimentTitle)},{EscapeCsvField(report.ResearcherName)},{report.ExperimentStartTime:o},{report.ExperimentEndTime?.ToString("o") ?? ""},{report.GeneratedAt:o}");
            sb.AppendLine();

            sb.AppendLine("Data Statistics");
            sb.AppendLine("Metric,Value");
            sb.AppendLine($"Total Data Points,{report.Statistics.TotalCount}");
            sb.AppendLine($"Numeric Data Points,{report.Statistics.NumericCount}");
            if (report.Statistics.NumericCount > 0)
            {
                sb.AppendLine($"Minimum Value,{report.Statistics.MinValue:F4}");
                sb.AppendLine($"Maximum Value,{report.Statistics.MaxValue:F4}");
                sb.AppendLine($"Average Value,{report.Statistics.AverageValue:F4}");
                sb.AppendLine($"Median Value,{report.Statistics.MedianValue:F4}");
                sb.AppendLine($"Standard Deviation,{report.Statistics.StandardDeviation:F4}");
            }
            sb.AppendLine();

            sb.AppendLine("Data Type Distribution");
            sb.AppendLine("Data Type,Count");
            foreach (var dt in report.Statistics.DataTypes)
            {
                sb.AppendLine($"{dt.DataType},{dt.Count}");
            }
            sb.AppendLine();

            sb.AppendLine("Data Points");
            sb.AppendLine("ID,Data Point Name,Unit,Data Type,Value,Record Time,Notes,Source");
            foreach (var dp in report.DataPoints)
            {
                var value = dp.Value?.ToString() ?? "";
                sb.AppendLine($"{dp.Id},{EscapeCsvField(dp.DataPointName)},{EscapeCsvField(dp.Unit ?? "")},{dp.DataType},{EscapeCsvField(value)},{dp.RecordTime:o},{EscapeCsvField(dp.Notes ?? "")},{EscapeCsvField(dp.Source ?? "")}");
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public ChartData PrepareChartData(IEnumerable<ExperimentData> data, string chartType)
        {
            var dataList = data.ToList();
            var numericData = dataList
                .Where(d => d.NumericValue.HasValue)
                .OrderBy(d => d.RecordTime)
                .ToList();

            var chartData = new ChartData
            {
                ChartType = chartType,
                Labels = new List<string>(),
                Datasets = new List<ChartDataset>()
            };

            var dataPointGroups = numericData
                .GroupBy(d => d.DataPointName)
                .ToList();

            var allRecordTimes = numericData
                .Select(d => d.RecordTime)
                .Distinct()
                .OrderBy(t => t)
                .ToList();

            chartData.Labels = allRecordTimes.Select(t => t.ToString("yyyy-MM-dd HH:mm:ss")).ToList();

            foreach (var group in dataPointGroups)
            {
                var dataset = new ChartDataset
                {
                    Label = group.Key,
                    Data = new List<double?>()
                };

                foreach (var time in allRecordTimes)
                {
                    var dataPoint = group.FirstOrDefault(d => d.RecordTime == time);
                    dataset.Data.Add(dataPoint?.NumericValue);
                }

                chartData.Datasets.Add(dataset);
            }

            return chartData;
        }

        private string EscapeCsvField(string field)
        {
            if (field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r') ||
                field.StartsWith(' ') || field.EndsWith(' '))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }
    }

    public class ReportContent
    {
        public string Title { get; set; } = string.Empty;
        public string ExperimentTitle { get; set; } = string.Empty;
        public string? ExperimentDescription { get; set; }
        public string ResearcherName { get; set; } = string.Empty;
        public DateTime ExperimentStartTime { get; set; }
        public DateTime? ExperimentEndTime { get; set; }
        public DateTime GeneratedAt { get; set; }
        public DataStatistics Statistics { get; set; } = new DataStatistics();
        public List<ExperimentData> DataPoints { get; set; } = new List<ExperimentData>();
        public string ReportType { get; set; } = string.Empty;
    }

    public class ChartData
    {
        public string ChartType { get; set; } = string.Empty;
        public List<string> Labels { get; set; } = new List<string>();
        public List<ChartDataset> Datasets { get; set; } = new List<ChartDataset>();
    }

    public class ChartDataset
    {
        public string Label { get; set; } = string.Empty;
        public List<double?> Data { get; set; } = new List<double?>();
        public string? BackgroundColor { get; set; }
        public string? BorderColor { get; set; }
    }
}
