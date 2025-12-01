using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using AtsData.Models;

namespace AtsData
{
    public class AppDbContext : DbContext
    {
        public DbSet<TestPlan> TestPlans { get; set; }
        public DbSet<TestCase> TestCases { get; set; }
        public DbSet<TestRun> TestRuns { get; set; }
        public DbSet<Measurement> Measurements { get; set; }
        public DbSet<TestDataSeed> TestDataSeeds { get; set; }

        private readonly string _dbPath;

        public AppDbContext()
        {
            var exeFolder = AppContext.BaseDirectory;
            Directory.CreateDirectory(exeFolder);
            _dbPath = Path.Combine(exeFolder, "ats_data.sqlite");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={_dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TestCase>().Property(c => c.TagsJson).HasDefaultValue("[]");
            modelBuilder.Entity<TestPlan>().HasIndex(p => p.Name);
            modelBuilder.Entity<Measurement>().HasIndex(m => m.MetricName);
        }
    }
}
