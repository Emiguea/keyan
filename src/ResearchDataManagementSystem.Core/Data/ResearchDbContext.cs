using Microsoft.EntityFrameworkCore;
using ResearchDataManagementSystem.Core.Models;

namespace ResearchDataManagementSystem.Core.Data
{
    public class ResearchDbContext : DbContext
    {
        public ResearchDbContext(DbContextOptions<ResearchDbContext> options)
            : base(options)
        {
        }

        public DbSet<ExperimentType> ExperimentTypes { get; set; }
        public DbSet<Researcher> Researchers { get; set; }
        public DbSet<Experiment> Experiments { get; set; }
        public DbSet<ExperimentData> ExperimentData { get; set; }
        public DbSet<DataFile> DataFiles { get; set; }
        public DbSet<AnalysisReport> AnalysisReports { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 配置唯一约束
            modelBuilder.Entity<ExperimentType>()
                .HasIndex(et => et.Name)
                .IsUnique();

            modelBuilder.Entity<Researcher>()
                .HasIndex(r => r.Email)
                .IsUnique();

            // 配置索引以提高查询性能
            modelBuilder.Entity<Experiment>()
                .HasIndex(e => e.ExperimentTypeId);

            modelBuilder.Entity<Experiment>()
                .HasIndex(e => e.ResearcherId);

            modelBuilder.Entity<Experiment>()
                .HasIndex(e => e.StartTime);

            modelBuilder.Entity<ExperimentData>()
                .HasIndex(ed => ed.ExperimentId);

            modelBuilder.Entity<ExperimentData>()
                .HasIndex(ed => ed.DataType);

            modelBuilder.Entity<ExperimentData>()
                .HasIndex(ed => ed.RecordTime);

            modelBuilder.Entity<ExperimentData>()
                .HasIndex(ed => ed.DataPointName);

            modelBuilder.Entity<DataFile>()
                .HasIndex(df => df.ExperimentId);

            modelBuilder.Entity<AnalysisReport>()
                .HasIndex(ar => ar.ExperimentId);

            modelBuilder.Entity<AnalysisReport>()
                .HasIndex(ar => ar.ReportType);

            // 配置软删除过滤
            modelBuilder.Entity<ExperimentType>()
                .HasQueryFilter(et => et.IsActive);

            modelBuilder.Entity<Researcher>()
                .HasQueryFilter(r => r.IsActive);

            modelBuilder.Entity<Experiment>()
                .HasQueryFilter(e => e.IsActive);

            modelBuilder.Entity<ExperimentData>()
                .HasQueryFilter(ed => ed.IsActive);

            modelBuilder.Entity<DataFile>()
                .HasQueryFilter(df => df.IsActive);

            modelBuilder.Entity<AnalysisReport>()
                .HasQueryFilter(ar => ar.IsActive);

            // 配置默认值
            modelBuilder.Entity<ExperimentType>()
                .Property(et => et.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<Researcher>()
                .Property(r => r.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<Experiment>()
                .Property(e => e.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<ExperimentData>()
                .Property(ed => ed.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<DataFile>()
                .Property(df => df.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<AnalysisReport>()
                .Property(ar => ar.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            base.OnModelCreating(modelBuilder);
        }
    }
}
