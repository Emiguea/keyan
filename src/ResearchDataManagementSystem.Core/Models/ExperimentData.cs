using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ResearchDataManagementSystem.Core.Models
{
    public class ExperimentData
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ExperimentId { get; set; }

        [ForeignKey(nameof(ExperimentId))]
        public Experiment? Experiment { get; set; }

        [Required]
        [MaxLength(100)]
        public string DataPointName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Unit { get; set; }

        public double? NumericValue { get; set; }

        [MaxLength(500)]
        public string? StringValue { get; set; }

        public DateTime? DateTimeValue { get; set; }

        public bool? BooleanValue { get; set; }

        [Required]
        [MaxLength(20)]
        public string DataType { get; set; } = string.Empty;

        [Required]
        public DateTime RecordTime { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Notes { get; set; }

        [MaxLength(100)]
        public string? Source { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; } = true;

        [NotMapped]
        public object? Value
        {
            get
            {
                return DataType switch
                {
                    "Numeric" => NumericValue,
                    "String" => StringValue,
                    "DateTime" => DateTimeValue,
                    "Boolean" => BooleanValue,
                    _ => null
                };
            }
        }
    }
}
