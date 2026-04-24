using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResearchDataManagementSystem.Core.Models
{
    public class Experiment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        public int ExperimentTypeId { get; set; }

        [ForeignKey(nameof(ExperimentTypeId))]
        public ExperimentType? ExperimentType { get; set; }

        [Required]
        public int ResearcherId { get; set; }

        [ForeignKey(nameof(ResearcherId))]
        public Researcher? Researcher { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        [MaxLength(50)]
        public string? Location { get; set; }

        [MaxLength(500)]
        public string? Equipment { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ExperimentData> ExperimentData { get; set; } = new List<ExperimentData>();
        public ICollection<DataFile> DataFiles { get; set; } = new List<DataFile>();
        public ICollection<AnalysisReport> AnalysisReports { get; set; } = new List<AnalysisReport>();
    }
}
