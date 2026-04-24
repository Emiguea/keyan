using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResearchDataManagementSystem.Core.Models
{
    public class DataFile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExperimentId { get; set; }

        [ForeignKey(nameof(ExperimentId))]
        public Experiment? Experiment { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; } = string.Empty;

        [MaxLength(10)]
        public string? FileExtension { get; set; }

        [MaxLength(50)]
        public string? ContentType { get; set; }

        public long FileSize { get; set; }

        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? FileHash { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime UploadTime { get; set; } = DateTime.UtcNow;

        [Required]
        public int UploadedBy { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
