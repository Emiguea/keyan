using ResearchDataManagementSystem.Core.Models;

namespace ResearchDataManagementSystem.Core.Repositories
{
    public interface IExperimentDataRepository : IRepository<ExperimentData>
    {
        Task<IEnumerable<ExperimentData>> GetByExperimentIdAsync(int experimentId);
        Task<IEnumerable<ExperimentData>> GetByDataTypeAsync(string dataType);
        Task<IEnumerable<ExperimentData>> GetByDataPointNameAsync(string dataPointName);
        Task<IEnumerable<ExperimentData>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime);
        Task<IEnumerable<ExperimentData>> GetByExperimentAndTimeRangeAsync(int experimentId, DateTime startTime, DateTime endTime);
        Task<IEnumerable<ExperimentData>> MultiDimensionQueryAsync(
            int? experimentId = null,
            int? experimentTypeId = null,
            int? researcherId = null,
            string? dataType = null,
            string? dataPointName = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            double? minValue = null,
            double? maxValue = null);
    }
}
