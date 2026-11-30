using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using RouteWatch.Core;
using Xunit;

namespace RouteWatch.Tests;

public sealed class ShipmentTests
{
    [Fact]
    public async Task TC01_ValidApiResponseStoresEveryFieldAndRejectsOtherBranches()
    {
        await using var env = new TestEnvironment();
        await env.Service.InitializeAsync();

        env.Handler.Body = TestEnvironment.Fixture("branch-001.json");
        var received = await env.Service.RefreshAsync("http://service.test", "BR-001");

        Assert.Equal(2, received);
        Assert.Equal("?branchCode=BR-001", env.Handler.LastRequest!.Query);
        var saved = await env.Service.GetBranchAsync("BR-001");
        Assert.Collection(saved,
            shipment =>
            {
                Assert.Equal("TRACK-01", shipment.TrackingNumber);
                Assert.Equal("BR-001", shipment.BranchCode);
                Assert.Equal("Cagayan de Oro", shipment.Origin);
                Assert.Equal("Valencia", shipment.Destination);
                Assert.Equal("Pending", shipment.Status);
                Assert.Equal(DateTimeOffset.Parse("2026-11-10T08:30:00Z", CultureInfo.InvariantCulture), shipment.LastUpdatedUtc);
            },
            shipment =>
            {
                Assert.Equal("TRACK-02", shipment.TrackingNumber);
                Assert.Equal("BR-001", shipment.BranchCode);
                Assert.Equal("Depot, North", shipment.Origin);
                Assert.Equal("Dock \"A\"", shipment.Destination);
                Assert.Equal("InTransit", shipment.Status);
                Assert.Equal(DateTimeOffset.Parse("2026-11-10T09:15:00Z", CultureInfo.InvariantCulture), shipment.LastUpdatedUtc);
            });

        var before = Snapshot(saved);
        env.Handler.Body = TestEnvironment.Fixture("branch-002.json");
        await Assert.ThrowsAsync<InvalidDataException>(() => env.Service.RefreshAsync("http://service.test", "BR-001"));
        Assert.Equal(before, Snapshot(await env.Service.GetBranchAsync("BR-001")));
    }

    [Fact]
    public async Task TC02_HttpFailurePreservesExistingBranchRecords()
    {
        await using var env = new TestEnvironment();
        await env.Service.InitializeAsync();
        env.Handler.Body = TestEnvironment.Fixture("branch-001.json");
        await env.Service.RefreshAsync("http://service.test", "BR-001");
        var before = Snapshot(await env.Service.GetBranchAsync("BR-001"));

        env.Handler.Status = System.Net.HttpStatusCode.InternalServerError;
        env.Handler.Body = TestEnvironment.Fixture("empty-001.json");

        await Assert.ThrowsAsync<HttpRequestException>(() => env.Service.RefreshAsync("http://service.test", "BR-001"));
        Assert.Equal(before, Snapshot(await env.Service.GetBranchAsync("BR-001")));
    }

    [Fact]
    public async Task TC03_InvalidJsonReportsFailureAndPreservesExistingRecords()
    {
        await using var env = new TestEnvironment();
        await env.Service.InitializeAsync();
        env.Handler.Body = TestEnvironment.Fixture("branch-001.json");
        await env.Service.RefreshAsync("http://service.test", "BR-001");
        var before = Snapshot(await env.Service.GetBranchAsync("BR-001"));
        env.Handler.Body = TestEnvironment.Fixture("invalid.json");

        var error = await Assert.ThrowsAsync<InvalidDataException>(() => env.Service.RefreshAsync("http://service.test", "BR-001"));

        Assert.Contains("invalid", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(before, Snapshot(await env.Service.GetBranchAsync("BR-001")));
    }

    [Fact]
    public async Task TC04_RepeatedAndPartialSyncUpdatesWithoutDuplicatesOrDeletions()
    {
        await using var env = new TestEnvironment();
        await env.Service.InitializeAsync();

        env.Handler.Body = TestEnvironment.Fixture("branch-001.json");
        Assert.Equal(2, await env.Service.RefreshAsync("http://service.test", "BR-001"));
        Assert.Equal(2, await env.Service.RefreshAsync("http://service.test", "BR-001"));
        Assert.Equal(2, (await env.Service.GetBranchAsync("BR-001")).Count);

        env.Handler.Body = TestEnvironment.Fixture("branch-001-update.json");
        Assert.Equal(2, await env.Service.RefreshAsync("http://service.test", "BR-001"));
        var afterUpdate = await env.Service.GetBranchAsync("BR-001");
        Assert.Equal(3, afterUpdate.Count);
        Assert.Equal(3, afterUpdate.Select(x => (x.BranchCode, x.TrackingNumber)).Distinct().Count());
        var updated = Assert.Single(afterUpdate, x => x.TrackingNumber == "TRACK-01");
        Assert.Equal("Delivered", updated.Status);
        Assert.Equal("Valencia", updated.Destination);
        Assert.Equal(DateTimeOffset.Parse("2026-11-12T10:00:00Z", CultureInfo.InvariantCulture), updated.LastUpdatedUtc);
        Assert.Contains(afterUpdate, x => x.TrackingNumber == "TRACK-02");
        Assert.Contains(afterUpdate, x => x.TrackingNumber == "TRACK-03");

        env.Handler.Body = TestEnvironment.Fixture("empty-001.json");
        Assert.Equal(0, await env.Service.RefreshAsync("http://service.test", "BR-001"));
        Assert.Equal(3, (await env.Service.GetBranchAsync("BR-001")).Count);
    }

    [Fact]
    public async Task TC05_BranchReadsFiltersAndSummariesRemainIsolated()
    {
        await using var env = new TestEnvironment();
        await env.Service.InitializeAsync();
        env.Handler.Body = TestEnvironment.Fixture("branch-001.json");
        await env.Service.RefreshAsync("http://service.test", "BR-001");
        env.Handler.Body = TestEnvironment.Fixture("branch-002.json");
        await env.Service.RefreshAsync("http://service.test", "BR-002");

        var firstBranch = await env.Service.GetBranchAsync("BR-001");
        var secondBranch = await env.Service.GetBranchAsync("BR-002");
        Assert.Equal(new[] { "TRACK-01", "TRACK-02" }, firstBranch.Select(x => x.TrackingNumber));
        Assert.Equal(new[] { "TRACK-01" }, secondBranch.Select(x => x.TrackingNumber));
        Assert.All(firstBranch, x => Assert.Equal("BR-001", x.BranchCode));
        Assert.All(secondBranch, x => Assert.Equal("BR-002", x.BranchCode));
        Assert.Equal("Cagayan de Oro", Assert.Single(firstBranch, x => x.TrackingNumber == "TRACK-01").Origin);
        Assert.Equal("Davao", Assert.Single(secondBranch, x => x.TrackingNumber == "TRACK-01").Origin);
        Assert.Equal(2, ShipmentReports.Summarize(firstBranch).Total);
        Assert.Equal(1, ShipmentReports.Summarize(secondBranch).Total);
        Assert.Single(ShipmentReports.Filter(secondBranch, "Delivered"));
        Assert.Empty(ShipmentReports.Filter(firstBranch, "Delivered"));
    }

    [Fact]
    public async Task TC06_FilterChangesDisplayedRowsButSummaryUsesFullBranch()
    {
        await using var env = new TestEnvironment();
        await env.Service.InitializeAsync();
        env.Handler.Body = TestEnvironment.Fixture("branch-001.json");
        await env.Service.RefreshAsync("http://service.test", "BR-001");
        var branch = await env.Service.GetBranchAsync("BR-001");

        var filtered = ShipmentReports.Filter(branch, "InTransit");
        var summary = ShipmentReports.Summarize(branch);
        Assert.Equal(new[] { "TRACK-02" }, filtered.Select(x => x.TrackingNumber));
        Assert.Equal(2, summary.Total);
        Assert.Equal(1, summary.Pending);
        Assert.Equal(1, summary.InTransit);
        Assert.Equal(0, summary.Delivered);
        Assert.Equal(0, summary.Exception);
        Assert.Equal(2, ShipmentReports.Filter(branch, "All").Count);
    }

    [Fact]
    public async Task TC07_CsvExportPreservesColumnsAndEscapesSpecialCharacters()
    {
        await using var env = new TestEnvironment();
        await env.Service.InitializeAsync();
        await using (var db = new ShipmentDb(env.Options))
        {
            db.Shipments.Add(new Shipment
            {
                BranchCode = "BR-001", TrackingNumber = "TRACK,\"04\"", Origin = "North, \"Dock\"",
                Destination = "Line 1\nLine 2", Status = "InTransit",
                LastUpdatedUtc = DateTimeOffset.Parse("2026-11-10T09:15:00Z", CultureInfo.InvariantCulture)
            });
            await db.SaveChangesAsync();
        }
        var displayed = await env.Service.GetBranchAsync("BR-001");

        var csv = ShipmentReports.Csv(displayed);

        using var reader = new StringReader(csv);
        using var parser = new TextFieldParser(reader) { TextFieldType = FieldType.Delimited, HasFieldsEnclosedInQuotes = true };
        parser.SetDelimiters(",");
        Assert.Equal(new[] { "TrackingNumber", "Origin", "Destination", "Status", "LastUpdatedUtc" }, parser.ReadFields());
        var row = Assert.Single(new[] { parser.ReadFields() });
        Assert.Equal(new[] { "TRACK,\"04\"", "North, \"Dock\"", "Line 1\nLine 2", "InTransit", "2026-11-10T09:15:00Z" }, row);
        Assert.True(parser.EndOfData);
    }

    [Fact]
    public async Task TC08_FileDatabasePersistsAcrossIndependentServiceSessions()
    {
        var directory = Path.Combine(Path.GetTempPath(), "routewatch-persistence-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "shipments.db");
        try
        {
            var options = new DbContextOptionsBuilder<ShipmentDb>().UseSqlite($"Data Source={path};Pooling=False").Options;
            var handler = new FakeHttpHandler { Body = TestEnvironment.Fixture("branch-001.json") };
            using (var client = new HttpClient(handler))
            {
                var firstSession = new ShipmentService(client, options);
                await firstSession.InitializeAsync();
                Assert.Equal(2, await firstSession.RefreshAsync("http://service.test", "BR-001"));
            }
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();

            using var secondClient = new HttpClient(new FakeHttpHandler());
            var reopened = new ShipmentService(secondClient, options);
            var saved = await reopened.GetBranchAsync("BR-001");
            Assert.Equal(2, saved.Count);
            Assert.Equal("Cagayan de Oro", Assert.Single(saved, x => x.TrackingNumber == "TRACK-01").Origin);
            Assert.Equal("InTransit", Assert.Single(saved, x => x.TrackingNumber == "TRACK-02").Status);
        }
        finally
        {
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
            if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true);
        }
    }

    private static (string Branch, string Tracking, string Origin, string Destination, string Status, DateTimeOffset Updated)[] Snapshot(IEnumerable<Shipment> shipments) =>
        shipments.Select(x => (x.BranchCode, x.TrackingNumber, x.Origin, x.Destination, x.Status, x.LastUpdatedUtc)).ToArray();
}
