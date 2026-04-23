using ResearchDataManagementSystem.Core.Models;
using ResearchDataManagementSystem.Core.Repositories;

namespace ResearchDataManagementSystem.Core.Services
{
    public class ExperimentDataService
    {
        private readonly IExperimentDataRepository _experimentDataRepository;

        public ExperimentDataService(IExperimentDataRepository experimentDataRepository)
        {
            _experimentDataRepository = experimentDataRepository;
        }

        public async Task<ExperimentData?> GetByIdAsync(int id)
        {
            return await _experimentDataRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ExperimentData>> GetAllAsync()
        {
            return await _experimentDataRepository.GetAllAsync();
        }

        public async Task<IEnumerable<ExperimentData>> GetByExperimentIdAsync(int experimentId)
        {
            return await _experimentDataRepository.GetByExperimentIdAsync(experimentId);
        }

        public async Task<IEnumerable<ExperimentData>> GetByDataTypeAsync(string dataType)
        {
            return await _experimentDataRepository.GetByDataTypeAsync(dataType);
        }

        public async Task<IEnumerable<ExperimentData>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            return await _experimentDataRepository.GetByTimeRangeAsync(startTime, endTime);
        }

        public async Task<IEnumerable<ExperimentData>> MultiDimensionQueryAsync(
            int? experimentId = null,
            int? experimentTypeId = null,
            int? researcherId = null,
            string? dataType = null,
            string? dataPointName = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            double? minValue = null,
            double? maxValue = null)
        {
            return await _experimentDataRepository.MultiDimensionQueryAsync(
                experimentId,
                experimentTypeId,
                researcherId,
                dataType,
                dataPointName,
                startTime,
                endTime,
                minValue,
                maxValue);
        }

        public async Task AddAsync(ExperimentData experimentData)
        {
            experimentData.CreatedAt = DateTime.UtcNow;
            await _experimentDataRepository.AddAsync(experimentData);
            await _experimentDataRepository.SaveChangesAsync();
        }

        public async Task AddRangeAsync(IEnumerable<ExperimentData> experimentDataList)
        {
            foreach (var data in experimentDataList)
            {
                data.CreatedAt = DateTime.UtcNow;
            }
            await _experimentDataRepository.AddRangeAsync(experimentDataList);
            await _experimentDataRepository.SaveChangesAsync();
        }

        public async Task UpdateAsync(ExperimentData experimentData)
        {
            experimentData.UpdatedAt = DateTime.UtcNow;
            _experimentDataRepository.Update(experimentData);
            await _experimentDataRepository.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var experimentData = await _experimentDataRepository.GetByIdAsync(id);
            if (experimentData != null)
            {
                experimentData.IsActive = false;
                experimentData.UpdatedAt = DateTime.UtcNow;
                _experimentDataRepository.Update(experimentData);
                await _experimentDataRepository.SaveChangesAsync();
            }
        }

        public async Task<DataStatistics> GetStatisticsAsync(IEnumerable<ExperimentData> data)
        {
            var numericData = data.Where(d => d.NumericValue.HasValue).Select(d => d.NumericValue!.Value).ToList();

            var statistics = new DataStatistics
            {
                TotalCount = data.Count(),
                NumericCount = numericData.Count,
                MinValue = numericData.Any() ? numericData.Min() : null,
                MaxValue = numericData.Any() ? numericData.Max() : null,
                AverageValue = numericData.Any() ? numericData.Average() : null,
                MedianValue = GetMedian(numericData),
                StandardDeviation = GetStandardDeviation(numericData),
                DataTypes = data.GroupBy(d => d.DataType)
                    .Select(g => new DataTypeCount { DataType = g.Key, Count = g.Count() })
                    .ToList()
            };

            return statistics;
        }

        private double? GetMedian(List<double> values)
        {
            if (!values.Any()) return null;

            var sortedValues = values.OrderBy(v => v).ToList();
            var count = sortedValues.Count;
            var midIndex = count / 2;

            if (count % 2 == 0)
            {
                return (sortedValues[midIndex - 1] + sortedValues[midIndex]) / 2.0;
            }
            else
            {
                return sortedValues[midIndex];
            }
        }

        private double? GetStandardDeviation(List<double> values)
        {
            if (!values.Any() || values.Count < 2) return null;

            var average = values.Average();
            var sumOfSquares = values.Sum(v => Math.Pow(v - average, 2));
            var variance = sumOfSquares / (values.Count - 1);

            return Math.Sqrt(variance);
        }
    }

    public class DataStatistics
    {
        public int TotalCount { get; set; }
        public int NumericCount { get; set; }
        public double? MinValue { get; set; }
        public double? MaxValue { get; set; }
        public double? AverageValue { get; set; }
        public double? MedianValue { get; set; }
        public double? StandardDeviation { get; set; }
        public List<DataTypeCount> DataTypes { get; set; } = new List<DataTypeCount>();
    }

    public class DataTypeCount
    {
        public string DataType { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
