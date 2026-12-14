using Allure.Net.Commons;
using Microsoft.Playwright;

namespace Framework.UI.Browsers;

/// <summary>Wraps the active Playwright page and tracks open tabs.</summary>
public sealed class Browser
{
    private readonly Lock _lock = new();
    private readonly List<IPage> _pages = [];
    private readonly string _downloadDir;
    private IPage? _page;

    /// <param name="page">Initial page.</param>
    /// <param name="downloadDir">Isolated directory for downloads.</param>
    public Browser(IPage page, string downloadDir)
    {
        _page = page;
        _downloadDir = downloadDir;
        Track(page);
        page.Context.Page += (_, newPage) => Track(newPage);
    }

    /// <summary>The currently active Playwright page.</summary>
    public IPage Page => _page ?? throw new InvalidOperationException("There are no open tabs.");

    public Task OpenUrlAsync(string url) =>
        AllureApi.Step($"Browser — Open URL: \"{url}\"", async () => { await Page.GotoAsync(url); });

    public string GetCurrentUrl() => AllureApi.Step("Browser — Get current URL", () => Page.Url);

    public Task RefreshAsync() =>
        AllureApi.Step("Browser — Refresh page", async () => { await Page.ReloadAsync(); });

    public Task NavigateBackAsync() =>
        AllureApi.Step("Browser — Navigate back", async () => { await Page.GoBackAsync(); });

    public Task NavigateForwardAsync() =>
        AllureApi.Step("Browser — Navigate forward", async () => { await Page.GoForwardAsync(); });

    /// <summary>Accepts the alert dialogs triggered by the provided action.</summary>
    public Task AcceptAlertAsync(Func<Task> action) =>
        AllureApi.Step("Browser — Accept alert dialog", async () =>
        {
            var page = Page;
            async void Accept(object? sender, IDialog dialog) => await dialog.AcceptAsync();
            page.Dialog += Accept;

            try
            {
                await action();
            }
            finally
            {
                page.Dialog -= Accept;
            }
        });

    /// <summary>Opens a new tab, makes it the active one and optionally navigates to a URL.</summary>
    public Task<IPage> NewTabAsync(string? url = null) =>
        AllureApi.Step(url is null ? "Browser — Open new tab" : $"Browser — Open new tab and navigate to: \"{url}\"", async () =>
        {
            var newPage = await Page.Context.NewPageAsync();

            // Track explicitly in case the context Page event has not fired yet
            Track(newPage);
            _page = newPage;

            if (url is not null)
            {
                await OpenUrlAsync(url);
            }

            return newPage;
        });

    /// <summary>Switches focus to the tab at the specified index.</summary>
    public Task SwitchToTabAsync(int index) =>
        AllureApi.Step($"Browser — Switch to tab index [{index}]", async () =>
        {
            _page = GetOpenTab(index);
            await _page.BringToFrontAsync();
        });

    /// <summary>Runs an action that opens a new tab, waits for it to load and makes it the active one.</summary>
    public Task<IPage> OpenLinkInNewTabAsync(Func<Task> clickAction) =>
        AllureApi.Step("Browser — Open link in new tab", async () =>
        {
            var newPage = await Page.Context.RunAndWaitForPageAsync(clickAction);
            await newPage.WaitForLoadStateAsync();

            Track(newPage);
            _page = newPage;
            return newPage;
        });

    /// <summary>Closes the tab at the specified index. If it was active, the last open tab becomes active.</summary>
    public Task CloseTabAsync(int index) =>
        AllureApi.Step($"Browser — Close tab index [{index}]", async () =>
        {
            await GetOpenTab(index).CloseAsync();

            if (_page is { IsClosed: true })
            {
                _page = GetOpenTabs().LastOrDefault();
            }
        });

    /// <summary>Returns the number of currently open tabs.</summary>
    public int GetTabsCount() => AllureApi.Step("Browser — Get tabs count", () => GetOpenTabs().Count);

    /// <summary>Runs an action that triggers a download and saves the file into the test's download directory.</summary>
    /// <returns>Full path of the saved file.</returns>
    public Task<string> DownloadAndSaveAsync(Func<Task> action, string fileName) =>
        AllureApi.Step($"Browser — Download and save file: \"{fileName}\"", async () =>
        {
            var download = await Page.RunAndWaitForDownloadAsync(action);
            var filePath = Path.Combine(_downloadDir, fileName);
            await download.SaveAsAsync(filePath);
            return filePath;
        });

    private void Track(IPage page)
    {
        lock (_lock)
        {
            if (!_pages.Contains(page))
            {
                _pages.Add(page);
            }
        }
    }

    private List<IPage> GetOpenTabs()
    {
        lock (_lock)
        {
            _pages.RemoveAll(p => p.IsClosed);
            return [.. _pages];
        }
    }

    private IPage GetOpenTab(int index)
    {
        var tabs = GetOpenTabs();
        return index >= 0 && index < tabs.Count
            ? tabs[index]
            : throw new ArgumentOutOfRangeException(
                nameof(index), $"Tab index {index} is out of bounds. Open tabs: {tabs.Count}");
    }
}
