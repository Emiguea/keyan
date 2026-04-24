using Microsoft.EntityFrameworkCore;
using ResearchDataManagementSystem.Core.Data;
using ResearchDataManagementSystem.Core.Models;

namespace ResearchDataManagementSystem.Core.Repositories
{
    public class ExperimentDataRepository : Repository<ExperimentData>, IExperimentDataRepository
    {
        public ExperimentDataRepository(ResearchDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ExperimentData>> GetByExperimentIdAsync(int experimentId)
        {
            return await _dbSet
                .Where(ed => ed.ExperimentId == experimentId)
                .OrderBy(ed => ed.RecordTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExperimentData>> GetByDataTypeAsync(string dataType)
        {
            return await _dbSet
                .Where(ed => ed.DataType == dataType)
                .OrderBy(ed => ed.RecordTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExperimentData>> GetByDataPointNameAsync(string dataPointName)
        {
            return await _dbSet
                .Where(ed => ed.DataPointName == dataPointName)
                .OrderBy(ed => ed.RecordTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExperimentData>> GetByTimeRangeAsync(DateTime startTime, DateTime endTime)
        {
            return await _dbSet
                .Where(ed => ed.RecordTime >= startTime && ed.RecordTime <= endTime)
                .OrderBy(ed => ed.RecordTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<ExperimentData>> GetByExperimentAndTimeRangeAsync(int experimentId, DateTime startTime, DateTime endTime)
        {
            return await _dbSet
                .Where(ed => ed.ExperimentId == experimentId &&
                             ed.RecordTime >= startTime &&
                             ed.RecordTime <= endTime)
                .OrderBy(ed => ed.RecordTime)
                .ToListAsync();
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
            var query = _dbSet.AsQueryable();

            if (experimentId.HasValue)
            {
                query = query.Where(ed => ed.ExperimentId == experimentId.Value);
            }

            if (experimentTypeId.HasValue || researcherId.HasValue)
            {
                query = query.Include(ed => ed.Experiment);

                if (experimentTypeId.HasValue)
                {
                    query = query.Where(ed => ed.Experiment!.ExperimentTypeId == experimentTypeId.Value);
                }

                if (researcherId.HasValue)
                {
                    query = query.Where(ed => ed.Experiment!.ResearcherId == researcherId.Value);
                }
            }

            if (!string.IsNullOrEmpty(dataType))
            {
                query = query.Where(ed => ed.DataType == dataType);
            }

            if (!string.IsNullOrEmpty(dataPointName))
            {
                query = query.Where(ed => ed.DataPointName.Contains(dataPointName));
            }

            if (startTime.HasValue)
            {
                query = query.Where(ed => ed.RecordTime >= startTime.Value);
            }

            if (endTime.HasValue)
            {
                query = query.Where(ed => ed.RecordTime <= endTime.Value);
            }

            if (minValue.HasValue)
            {
                query = query.Where(ed => ed.NumericValue >= minValue.Value);
            }

            if (maxValue.HasValue)
            {
                query = query.Where(ed => ed.NumericValue <= maxValue.Value);
            }

            return await query
                .OrderBy(ed => ed.RecordTime)
                .ToListAsync();
        }
    }
}
