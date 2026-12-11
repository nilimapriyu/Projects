using System.Text.Json;
using FinDavos.Data.Application.DTOs;
using FinDavos.Data.Application.Interfaces;
using FinDavos.Data.Application.Services.TransformEngine;
using FinDavos.Data.Domain.Enums;

namespace FinDavos.Data.Tests;

public class TransformationEngineTests
{
    private readonly TransformationEngine _engine = new(
    [
        new PivotOperator(),
        new UnpivotOperator(),
        new GroupOperator(),
        new RankOperator(),
        new FilterOperator(),
        new SortOperator(),
        new AggregateOperator(),
        new MultiJoinOperator(),
        new CalculatedColumnOperator(),
        new DataMappingOperator()
    ]);

    private static JsonElement ToJson(object obj) =>
        JsonSerializer.SerializeToElement(obj);

    private static TransformationResultDto SampleSales() => new(
        ["Region", "Quarter", "Revenue", "Cost"],
        [
            new() { ["Region"] = "North", ["Quarter"] = "Q1", ["Revenue"] = 1000m, ["Cost"] = 400m },
            new() { ["Region"] = "North", ["Quarter"] = "Q2", ["Revenue"] = 1500m, ["Cost"] = 500m },
            new() { ["Region"] = "South", ["Quarter"] = "Q1", ["Revenue"] = 800m, ["Cost"] = 300m }
        ],
        3);

    private static Task<TransformationResultDto> NoOpLoader(Guid _, CancellationToken __) =>
        Task.FromResult(new TransformationResultDto([], [], 0));

    [Fact]
    public async Task PivotOperator_PivotsQuarterAcrossColumns()
    {
        var step = new TransformationStepDto(TransformationType.Pivot, ToJson(new PivotConfig("Region", "Quarter", "Revenue")));
        var result = await _engine.ExecutePipelineAsync(SampleSales(), [step], NoOpLoader);

        Assert.Equal(["Region", "Q1", "Q2"], result.Columns);
        Assert.Equal(2, result.TotalRows);
        Assert.Equal(1000m, result.Rows[0]["Q1"]);
        Assert.Equal(1500m, result.Rows[0]["Q2"]);
    }

    [Fact]
    public async Task UnpivotOperator_UnpivotsRevenueAndCost()
    {
        var step = new TransformationStepDto(TransformationType.Unpivot, ToJson(new UnpivotConfig(["Region", "Quarter"], ["Revenue", "Cost"])));
        var result = await _engine.ExecutePipelineAsync(SampleSales(), [step], NoOpLoader);

        Assert.Equal(6, result.TotalRows);
        Assert.Contains("Attribute", result.Columns);
        Assert.Contains("Value", result.Columns);
    }

    [Fact]
    public async Task GroupAndSort_GroupsByRegionAndSortsDescending()
    {
        var groupStep = new TransformationStepDto(
            TransformationType.Group,
            ToJson(new GroupConfig(["Region"], [new AggregateSpec("Revenue", "Sum", "TotalRevenue")])));
        var sortStep = new TransformationStepDto(
            TransformationType.Sort,
            ToJson(new SortConfig([new SortRule("TotalRevenue", Descending: true)])));

        var result = await _engine.ExecutePipelineAsync(SampleSales(), [groupStep, sortStep], NoOpLoader);

        Assert.Equal(2, result.TotalRows);
        Assert.Equal("North", result.Rows[0]["Region"]);
        Assert.Equal(2500m, result.Rows[0]["TotalRevenue"]);
    }

    [Fact]
    public async Task FilterRankCalcMap_ChainsFourOperatorsCleanly()
    {
        var steps = new[]
        {
            new TransformationStepDto(TransformationType.Filter, ToJson(new FilterConfig("Revenue", "gte", "1000"))),
            new TransformationStepDto(TransformationType.CalculatedColumn, ToJson(new CalculatedColumnConfig("Profit", "Revenue - Cost"))),
            new TransformationStepDto(TransformationType.Rank, ToJson(new RankConfig("Profit", Descending: true))),
            new TransformationStepDto(TransformationType.DataMapping, ToJson(new DataMappingConfig(new() { ["Profit"] = "NetProfit" }, ["Cost"])))
        };

        var result = await _engine.ExecutePipelineAsync(SampleSales(), steps, NoOpLoader);

        Assert.Equal(2, result.TotalRows);
        Assert.DoesNotContain("Cost", result.Columns);
        Assert.Contains("NetProfit", result.Columns);
        Assert.Equal(1000m, result.Rows[0]["NetProfit"]);
        Assert.Equal(1, result.Rows[0]["Rank"]);
    }

    [Fact]
    public async Task AggregateOperator_ComputesGlobalTotals()
    {
        var step = new TransformationStepDto(
            TransformationType.Aggregate,
            ToJson(new[] { new AggregateSpec("Revenue", "Sum", "GrandTotal"), new AggregateSpec("Revenue", "Count", "RowCount") }));

        var result = await _engine.ExecutePipelineAsync(SampleSales(), [step], NoOpLoader);

        Assert.Equal(1, result.TotalRows);
        Assert.Equal(3300m, result.Rows[0]["GrandTotal"]);
        Assert.Equal(3, result.Rows[0]["RowCount"]);
    }

    [Fact]
    public async Task MultiJoinOperator_JoinsSecondDatasetByRegion()
    {
        var rightId = Guid.NewGuid();
        var rightData = new TransformationResultDto(
            ["Region", "Manager"],
            [new() { ["Region"] = "North", ["Manager"] = "Alice" }],
            1);

        var step = new TransformationStepDto(
            TransformationType.MultiJoin,
            ToJson(new MultiJoinConfig(rightId, "Region", "Region", "Inner")));

        var result = await _engine.ExecutePipelineAsync(
            SampleSales(),
            [step],
            (id, _) => Task.FromResult(id == rightId ? rightData : throw new KeyNotFoundException()));

        Assert.Equal(2, result.TotalRows);
        Assert.All(result.Rows, r => Assert.Equal("Alice", r["Manager"]));
    }
}
