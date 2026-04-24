using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResearchDataManagementSystem.Core.Models
{
    public class AnalysisReport
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExperimentId { get; set; }

        [ForeignKey(nameof(ExperimentId))]
        public Experiment? Experiment { get; set; }

        [Required]
        [MaxLength(200)]
        public string ReportTitle { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? ReportDescription { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReportType { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? ReportFilePath { get; set; }

        [MaxLength(50)]
        public string? ReportFormat { get; set; }

        public long? ReportFileSize { get; set; }

        [Required]
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public int GeneratedBy { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
