using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using AtsData.ImportDto;
using AtsData.Models;
using System.Threading;

namespace AtsData.Runner
{
    public class TestRunner
    {
        private readonly AtsRepository _repo;
        private readonly Random _rnd;
        private readonly string _serialNo;
        public TestRunner(AtsRepository repo, string serialNo, int? seed = null)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _rnd = seed.HasValue ? new Random(seed.Value) : new Random();
            _serialNo = serialNo;
        }

        public TestRun RunTestCase(int testCaseId)
        {
            var tc = _repo.GetTestCaseById(testCaseId);
            if (tc == null) throw new InvalidOperationException($"TestCase {testCaseId} not found.");

            var run = new TestRun
            {
                SerialNumber = _serialNo,
                TestCaseId = testCaseId,
                StartTime = DateTime.UtcNow,
                Operator = Environment.UserName,
                FirmwareVersion = "sim-1.0",
                RunNumber = (tc.Runs?.Count ?? 0) + 1,
                Measurements = new List<Measurement>()
            };

            bool anyOutOfSpec = false;

            // Load measurement templates (seed name: PlanName::ExternalCaseId::measurements)
            var seedMeasurementName = $"{tc.TestPlan?.Name}::{tc.ExternalCaseId}::measurements";
            var seedStepsName = $"{tc.TestPlan?.Name}::{tc.ExternalCaseId}::steps";

            var seeds = _repo.GetAllSeeds();
            var measureSeed = seeds.FirstOrDefault(s => string.Equals(s.Name, seedMeasurementName, StringComparison.OrdinalIgnoreCase));
            var stepsSeed = seeds.FirstOrDefault(s => string.Equals(s.Name, seedStepsName, StringComparison.OrdinalIgnoreCase));

            List<MeasurementTemplateDto> templates = null;
            if (measureSeed != null)
            {
                try { templates = JsonConvert.DeserializeObject<List<MeasurementTemplateDto>>(measureSeed.JsonPayload); } catch { templates = null; }
            }

            List<TestStepDto> steps = null;
            if (stepsSeed != null)
            {
                try { steps = JsonConvert.DeserializeObject<List<TestStepDto>>(stepsSeed.JsonPayload); } catch { steps = null; }
            }

            // If no steps, fallback to a single Measure action
            if (steps == null || steps.Count == 0)
            {
                steps = new List<TestStepDto>
                {
                    new TestStepDto { StepId = "auto-measure-1", Action = "Measure", Parameters = new Dictionary<string, object>(), Description = "Auto-measure (no steps provided)" }
                };
            }

            // Execute steps in order
            foreach (var step in steps)
            {
                try
                {
                    var parms = step.Parameters ?? new Dictionary<string, object>();

                    switch (step.Action)
                    {
                        case "SetMode":
                            // apply mode to instrument
                            // TODO: replace with instrument call
                            // record action outcome only in memory (we don't persist per-step)
                            break;

                        case "SetVoltage":
                            // TODO: instrument set voltage
                            break;

                        case "SetCurrentLimit":
                            // TODO: instrument set current limit
                            break;

                        case "Wait":
                            int dms = 0;
                            if (parms.TryGetValue("durationMs", out var o) && int.TryParse(o.ToString(), out var v)) dms = v;
                            if (dms > 0) Thread.Sleep(dms);
                            break;

                        case "Measure":
                            // perform measurement(s) using templates
                            if (templates == null || templates.Count == 0)
                            {
                                var mm = new Measurement { MetricName = "Generic", Unit = "-", Value = 1.0, ToleranceLower = 0, ToleranceUpper = 2.0, Timestamp = DateTime.UtcNow };
                                run.Measurements.Add(mm);
                            }
                            else
                            {
                                foreach (var tmpl in templates)
                                {
                                    double value = GenerateValue(tmpl);
                                    var m = new Measurement
                                    {
                                       
                                        MetricName = tmpl.MetricName,
                                        Unit = tmpl.Unit,
                                        Value = value,
                                        ToleranceLower = tmpl.ToleranceLower,
                                        ToleranceUpper = tmpl.ToleranceUpper,
                                        Timestamp = DateTime.UtcNow
                                    };
                                    run.Measurements.Add(m);
                                    if (value < tmpl.ToleranceLower || value > tmpl.ToleranceUpper) anyOutOfSpec = true;
                                }
                            }
                            break;

                        default:
                            // Custom or unknown action — skip or log to run.Notes
                            run.Notes += $"Skipped action {step.Action}; ";
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // keep running; log to run.Notes
                    run.Notes += $"Step {step.StepId} error: {ex.Message}; ";
                }
            }

            run.EndTime = DateTime.UtcNow;
            run.Result = anyOutOfSpec ? "Fail" : "Pass";

            var saved = _repo.AddTestRun(run);
            return saved;
        }

        private double GenerateValue(MeasurementTemplateDto tmpl)
        {
            var nominal = tmpl.Nominal ?? ((tmpl.ToleranceLower + tmpl.ToleranceUpper) / 2.0);
            double val;

            if (_rnd.NextDouble() < 0.05)
            {
                if (_rnd.Next(2) == 0) val = tmpl.ToleranceLower - Math.Abs(nominal) * (0.05 + _rnd.NextDouble() * 0.2);
                else val = tmpl.ToleranceUpper + Math.Abs(nominal) * (0.05 + _rnd.NextDouble() * 0.2);
            }
            else
            {
                double tolRange = tmpl.ToleranceUpper - tmpl.ToleranceLower;
                double spread = Math.Max(0.001, tolRange * 0.25);
                val = nominal + ((_rnd.NextDouble() * 2.0 - 1.0) * spread);
            }
            return Math.Round(val, 3);
        }
    }
}
