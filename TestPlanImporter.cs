using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using AtsData.ImportDto;
using AtsData.Models;
using System.Collections.Generic;

namespace AtsData.Import
{
    public class TestPlanImporter
    {
        private readonly string _jsonPath;
        private readonly AtsRepository _repo;

        public TestPlanImporter(string jsonPath, AtsRepository repo)
        {
            Console.WriteLine("Importing JSON file: " + jsonPath);
            _jsonPath = jsonPath ?? throw new ArgumentNullException(nameof(jsonPath));
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public TestPlan ImportFor(string productid)
        {
            if (!File.Exists(_jsonPath)) throw new FileNotFoundException("JSON not found", _jsonPath);
            var json = File.ReadAllText(_jsonPath);
            var pf = JsonConvert.DeserializeObject<ProductFileDto>(json);

            var entry = pf?.Products?.FirstOrDefault(p =>
                string.Equals(p.ProductId, productid, StringComparison.OrdinalIgnoreCase));

            if (entry == null) throw new InvalidOperationException($"ProductID {productid}");

            var plan = new TestPlan
            {
                Name = entry.TestPlan.Name,
                Description = entry.TestPlan.Description,
                Version = entry.TestPlan.Version,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var tcDto in entry.TestPlan.TestCases)
            {
                var tc = new TestCase
                {
                    ExternalCaseId = tcDto.CaseId,
                    Name = tcDto.Name,
                    Description = tcDto.Description,
                    Priority = tcDto.Priority,
                    TagsJson = JsonConvert.SerializeObject(tcDto.Tags ?? new List<string>()),
                    CreatedAt = DateTime.UtcNow
                };

                plan.TestCases.Add(tc);

                // persist measurement templates as seed named PlanName::CaseId::measurements
                var measureSeed = new TestDataSeed
                {
                    Name = $"{entry.TestPlan.Name}::{tcDto.CaseId}::measurements",
                    JsonPayload = JsonConvert.SerializeObject(tcDto.Measurements ?? new System.Collections.Generic.List<MeasurementTemplateDto>(), Formatting.Indented),
                    CreatedAt = DateTime.UtcNow
                };
                _repo.AddSeed(measureSeed);

                // persist steps as seed named PlanName::CaseId::steps (so runner can use them at runtime)
                if (tcDto.Steps != null)
                {
                    var stepsSeed = new TestDataSeed
                    {
                        Name = $"{entry.TestPlan.Name}::{tcDto.CaseId}::steps",
                        JsonPayload = JsonConvert.SerializeObject(tcDto.Steps, Formatting.Indented),
                        CreatedAt = DateTime.UtcNow
                    };
                    _repo.AddSeed(stepsSeed);
                }
            }

            var created = _repo.AddTestPlan(plan);
            return created;
        }
    }
}