using AtsData.Models;
using AtsData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using AtsData.Import;
using AtsData.Runner;
using Newtonsoft.Json;
using System.Numerics;

namespace STPL_ATS
{
    internal class Tester
    {
        private readonly IProgress<TestProgress> _progress;
        private string _productid;
        private string _serialNo;
        public Tester(IProgress<TestProgress> progress, string productid, string slno)
        {
            _progress = progress;
            _productid = productid;
            _serialNo = slno;

        }

        /// <summary>
        /// Run the full automatic test sequence.
        /// Call using: await Task.Run(() => test.Run(ct));
        /// </summary>
        /*
        public void Run(CancellationToken token)
        {
            const int totalSteps = 3;

            for (int step = 1; step <= totalSteps; step++)
            {
                token.ThrowIfCancellationRequested();

             
                
                
                RunSingleStep(step, token);

                
                                
                
                int percent = (int)((step / (double)totalSteps) * 100);

                // Notify UI
                _progress.Report(new TestProgress
                {
                    Percent = percent,
                    Message = $"Step {step}/{totalSteps} completed"
                });

                Thread.Sleep(10000);

            }
            
            // Final
            _progress.Report(new TestProgress
            {
                Percent = 100,
                Message = "Test completed successfully"
            });

            DbMain();
        }

        /// <summary>
        /// Replace this with your actual test operations.
        /// </summary>
        private void RunSingleStep(int step, CancellationToken token)
        {

            IT8906 psu = new IT8906();
            IT6933A dcs = new IT6933A();

            if (psu.OpenSession())
            {
                string qr = psu.query("*IDN?");
                _progress.Report(new TestProgress
                {
                    Message = "PSU:" + qr + " Connected"
                });

                psu.write("SYST:REM");
                psu.write("SOUR:FUNC VOLTAGE");
                psu.write("SOUR:INP 1");
                psu.write("VOLT 36");

                if (dcs.OpenSession())
                {
                    string dqr = dcs.query("*IDN?");
                    _progress.Report(new TestProgress
                    {
                        Message = "DCS:" + dqr + " Connected"
                    });

                    dcs.write("SYST:REM");
                    dcs.write("OUTP 1");
                    dcs.write("VOLT 30");
                    Thread.Sleep(1000);
                    string volt = dcs.query("MEAS:VOLT?");
                    _progress.Report(new TestProgress
                    {
                        Message = "DC outout voltage" + volt
                    });

                    string psu_volt = psu.query("MEAS:VOLT?");
                    _progress.Report(new TestProgress
                    {
                        Message = "PSU voltage" + psu_volt
                    });

                    Thread.Sleep(10000);
                    dcs.write("OUTP 0");
                    dcs.write("VOLT 20");
                    dcs.CloseSession();
                    _progress.Report(new TestProgress
                    {
                        Message = "DCS:Disconneced"
                    });

                }

                Thread.Sleep(10000);
                psu.write("SOUR:INP 0");
                psu.write("VOLT 30");
                psu.CloseSession();

                _progress.Report(new TestProgress
                {
                    Message = "PSU:Disconneced"
                });

            }
            // Here you can add serial read, VISA commands, TCP messages etc.
        }
        

        private void DbMain()
        {
            Console.WriteLine("ATS demo (EF Core 2.1) starting...");

            using (var repo = new AtsRepository())
            {
                // Seed sample plan + case if none exist
                var plans = repo.GetAllTestPlans();
                if (plans.Count == 0)
                {
                    var plan = new TestPlan { Name = "Power & Current Tests", Version = "1.0", Description = "Basic power tests" };
                    var tc = new TestCase { Name = "Idle Current", Description = "Measure idle current", Priority = 1 };
                    plan.TestCases.Add(tc);
                    repo.AddTestPlan(plan);
                    Console.WriteLine($"Added TestPlan '{plan.Name}' with TestCase '{tc.Name}' (id {tc.Id})");
                }

                // pick first test case
                var testCase = repo.GetAllTestPlans()[0].TestCases[0];

                // Add a failing run
                var run = new TestRun
                {
                    TestCaseId = testCase.Id,
                    StartTime = DateTime.UtcNow,
                    EndTime = DateTime.UtcNow.AddSeconds(3),
                    Result = "Fail",
                    Operator = "operator1",
                    FirmwareVersion = "v1.0.0",
                    RunNumber = 1,
                    Measurements = new System.Collections.Generic.List<Measurement>
                    {
                        new Measurement { MetricName = "Voltage", Value = 11.4, Unit = "V", ToleranceLower = 11.8, ToleranceUpper = 12.2 },
                        new Measurement { MetricName = "Current", Value = 0.025, Unit = "A", ToleranceLower = 0.0, ToleranceUpper = 1.0 }
                    }
                };

                repo.AddTestRun(run);
                Console.WriteLine($"Added TestRun id={run.Id} for TestCase id={testCase.Id}");

                // Query failures
                var failures = repo.GetRecentFailures(10);
                Console.WriteLine($"Recent failures: {failures.Count}");
                foreach (var f in failures)
                {
                    Console.WriteLine($"Run {f.Id} CaseId {f.TestCaseId} Result {f.Result} Start {f.StartTime}");
                }

                // Export JSON
                var json = repo.ExportTestRunToJson(run.Id);
                if (!string.IsNullOrEmpty(json))
                {
                    var outFile = Path.Combine(AppContext.BaseDirectory, $"testrun_{run.Id}.json");
                    File.WriteAllText(outFile, json);
                    Console.WriteLine($"Exported TestRun to {outFile}");
                }
            }

            Console.WriteLine("Done.");
        }
        */
        public void Run(CancellationToken token)
        {
            
            Console.WriteLine("ATS Import & Run Demo (steps stored as seeds, not DB rows)");

            var jsonPath = Path.Combine(AppContext.BaseDirectory, $"{_productid}.json");
            Console.WriteLine("JSON file: " + jsonPath);

            using (var repo = new AtsRepository())
            {
                var importer = new TestPlanImporter(jsonPath, repo);

                try
                {
                    var plan = importer.ImportFor(_productid);
                    Console.WriteLine($"Imported TestPlan '{plan.Name}' (id {plan.Id}) with {plan.TestCases.Count} cases.");
                    _progress.Report(new TestProgress { Percent = 100, Message = $"Imported TestPlan '{plan.Name}' (id {plan.Id}) with {plan.TestCases.Count} cases." });

                    var runner = new TestRunner(repo, _serialNo);

                    foreach (var tc in plan.TestCases)
                    {
                        Console.WriteLine($"  TC:{tc.Id} extId:'{tc.ExternalCaseId}' name:'{tc.Name}'");
                        _progress.Report(new TestProgress { Percent = 100, Message = $"Running  TC:{tc.Id} extId:'{tc.ExternalCaseId}' name:'{tc.Name}'" });                        

                        var run = runner.RunTestCase(tc.Id);

                        Console.WriteLine($"Run completed: id={run.Id} result={run.Result} measurements={run.Measurements.Count}");
                        _progress.Report(new TestProgress { Percent = 100, Message = $"Run completed: id={run.Id} result={run.Result} measurements={run.Measurements.Count}" });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ERROR: " + ex.Message);
                }
            }
            Console.WriteLine("Done. Press Enter to exit.");
        }




        /// <summary>
        /// Clean typed progress event data.
    }    /// </summary>
    public class TestProgress
    {
        public int Percent { get; set; }
        public string Message { get; set; }
    }
        
}
