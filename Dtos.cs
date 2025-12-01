using System.Collections.Generic;
using Newtonsoft.Json;

namespace AtsData.ImportDto
{
    public class ProductFileDto
    {
        [JsonProperty("version")] public string Version { get; set; }
        [JsonProperty("products")] public List<ProductEntryDto> Products { get; set; }
    }

    public class ProductEntryDto
    {
        [JsonProperty("productId")] public string ProductId { get; set; }
        [JsonProperty("model")] public string Model { get; set; }
        [JsonProperty("variant")] public string Variant { get; set; }
        [JsonProperty("metadata")] public Dictionary<string, object> Metadata { get; set; }
        [JsonProperty("testPlan")] public TestPlanDto TestPlan { get; set; }
    }

    public class TestPlanDto
    {
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
        [JsonProperty("version")] public string Version { get; set; }
        [JsonProperty("testCases")] public List<TestCaseDto> TestCases { get; set; }
    }

    public class TestCaseDto
    {
        [JsonProperty("caseId")] public string CaseId { get; set; }
        [JsonProperty("name")] public string Name { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
        [JsonProperty("priority")] public int Priority { get; set; }
        [JsonProperty("tags")] public List<string> Tags { get; set; }
        [JsonProperty("measurements")] public List<MeasurementTemplateDto> Measurements { get; set; }
        [JsonProperty("steps")] public List<TestStepDto> Steps { get; set; }
    }

    public class MeasurementTemplateDto
    {
        [JsonProperty("metricName")] public string MetricName { get; set; }
        [JsonProperty("unit")] public string Unit { get; set; }
        [JsonProperty("nominal")] public double? Nominal { get; set; }
        [JsonProperty("toleranceLower")] public double ToleranceLower { get; set; }
        [JsonProperty("toleranceUpper")] public double ToleranceUpper { get; set; }
        [JsonProperty("boundaryOffsets")] public BoundaryOffsetDto BoundaryOffsets { get; set; }
        [JsonProperty("notes")] public string Notes { get; set; }
    }

    public class BoundaryOffsetDto
    {
        [JsonProperty("lower")] public double? Lower { get; set; }
        [JsonProperty("upper")] public double? Upper { get; set; }
    }

    public class TestStepDto
    {
        [JsonProperty("stepId")] public string StepId { get; set; }
        [JsonProperty("action")] public string Action { get; set; }
        [JsonProperty("parameters")] public Dictionary<string, object> Parameters { get; set; }
        [JsonProperty("description")] public string Description { get; set; }
    }
}
