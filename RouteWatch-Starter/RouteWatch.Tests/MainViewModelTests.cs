using RouteWatch.Core;
using RouteWatch.Desktop;
using Xunit;

namespace RouteWatch.Tests;

public sealed class MainViewModelTests
{
    [Fact]
    public async Task DelayedRefreshKeepsViewModelInteractiveAndBlocksOverlappingRequests()
    {
        await using var env = new TestEnvironment();
        env.Handler.Body = TestEnvironment.Fixture("branch-001.json");
        await env.Service.InitializeAsync();
        await env.Service.RefreshAsync("http://service.test", "BR-001");

        var viewModel = new MainViewModel(env.Service)
        {
            BaseAddress = "http://service.test",
            BranchCode = "BR-001",
            UseDelayTestEndpoint = true
        };
        await viewModel.LoadCommand.ExecuteAsync(null);
        env.Handler.Delay = TimeSpan.FromMilliseconds(500);

        var refresh = viewModel.RefreshCommand.ExecuteAsync(null);
        var requestDeadline = DateTime.UtcNow.AddSeconds(2);
        while (env.Handler.LastRequest is null && DateTime.UtcNow < requestDeadline)
            await Task.Delay(10);

        Assert.NotNull(env.Handler.LastRequest);
        Assert.Contains("mode=delay", env.Handler.LastRequest!.Query);
        Assert.True(viewModel.IsBusy);
        Assert.False(viewModel.RefreshCommand.CanExecute(null));

        viewModel.SelectedStatus = "InTransit";
        Assert.Equal(new[] { "TRACK-02" }, viewModel.VisibleShipments.Select(x => x.TrackingNumber));

        await refresh;

        Assert.False(viewModel.IsBusy);
        Assert.Equal(1, viewModel.VisibleCount);
        Assert.Contains("succeeded", viewModel.Message, StringComparison.OrdinalIgnoreCase);
    }
}
