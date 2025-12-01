using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using AtsData.Models;

namespace AtsData
{
    public class AtsRepository : IDisposable
    {
        private readonly AppDbContext _db = new AppDbContext();

        public AtsRepository()
        {
            _db.Database.EnsureCreated(); // synchronous for EF Core 2.1 in .NET FW 4.8
        }

        public TestPlan AddTestPlan(TestPlan plan)
        {
            _db.TestPlans.Add(plan);
            _db.SaveChanges();
            return plan;
        }

        public TestRun AddTestRun(TestRun run)
        {
            _db.TestRuns.Add(run);
            _db.SaveChanges();
            return run;
        }

        public TestCase GetTestCaseById(int testCaseId)
        {
            return _db.TestCases
                .Where(tc => tc.Id == testCaseId)
                .Include(tc => tc.TestPlan)
                .Include(tc => tc.Runs).ThenInclude(r => r.Measurements)
                .FirstOrDefault();
        }

        public List<TestDataSeed> GetAllSeeds()
        {
            return _db.TestDataSeeds.ToList();
        }

        public TestDataSeed AddSeed(TestDataSeed seed)
        {
            _db.TestDataSeeds.Add(seed);
            _db.SaveChanges();
            return seed;
        }

        public List<TestPlan> GetAllTestPlans()
        {
            return _db.TestPlans.Include(p => p.TestCases).ToList();
        }
        // using Microsoft.EntityFrameworkCore; already present at top of file
        // using System.Text; // optional for CSV

        /// <summary>
        /// Get test runs, joined to TestCase/TestPlan and including Measurements.
        /// If serialFilter is non-empty, performs case-insensitive "contains" filter on SerialNumber.
        /// Results ordered by StartTime desc.
        /// </summary>
        public List<TestRun> GetTestRuns(string serialFilter = null, int take = 200)
        {
            // base query with eager loading
            var q = _db.TestRuns
                .Include(r => r.TestCase)
                    .ThenInclude(tc => tc.TestPlan)
                .Include(r => r.Measurements)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(serialFilter))
            {
                var f = serialFilter.Trim().ToLowerInvariant();
                q = q.Where(r => r.SerialNumber != null && r.SerialNumber.ToLower().Contains(f));
            }

            q = q.OrderByDescending(r => r.StartTime);

            if (take > 0) q = q.Take(take);

            return q.ToList();
        }

        public void Dispose()
        {
            _db?.Dispose();
        }
    }
}
