using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AtsData.Models
{
    public class TestPlan
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; }
        public string Description { get; set; }
        public string Version { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public virtual List<TestCase> TestCases { get; set; } = new List<TestCase>();
    }

    public class TestCase
    {
        public int Id { get; set; }
        // keep the original external case id from JSON for matching/seeding
        public string ExternalCaseId { get; set; }

        [Required] public string Name { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public string TagsJson { get; set; } = "[]";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public int TestPlanId { get; set; }
        public virtual TestPlan TestPlan { get; set; }

        public virtual List<TestRun> Runs { get; set; } = new List<TestRun>();
    }

    public class TestRun
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public string FirmwareVersion { get; set; }
        public DateTime StartTime { get; set; } = DateTime.UtcNow;
        public DateTime? EndTime { get; set; }
        public string Result { get; set; } = "Unknown"; // Pass/Fail/Error
        public string Operator { get; set; }
        public int RunNumber { get; set; } = 1;
        public string Notes { get; set; }
        public int TestCaseId { get; set; }
        public virtual TestCase TestCase { get; set; }
        public virtual List<Measurement> Measurements { get; set; } = new List<Measurement>();
    }

    public class Measurement
    {
        public int Id { get; set; }
        public string MetricName { get; set; }
        public double Value { get; set; }
        public string Unit { get; set; }
        public double? ToleranceLower { get; set; }
        public double? ToleranceUpper { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public int TestRunId { get; set; }
        public virtual TestRun TestRun { get; set; }
    }

    public class TestDataSeed
    {
        public int Id { get; set; }
        public string Name { get; set; }            // e.g. "PlanName::TC-001::measurements" or "...::steps"
        public string JsonPayload { get; set; }     // measurement templates JSON or steps JSON
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
