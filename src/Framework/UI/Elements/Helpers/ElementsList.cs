using Allure.Net.Commons;
using Microsoft.Playwright;

namespace Framework.UI.Elements.Helpers;

/// <summary>Manages a collection of identical elements.</summary>
/// <param name="locator">Locator matching every element of the list.</param>
/// <param name="name">List name for reporting.</param>
/// <param name="createElement">Creates the wrapper of one element, e.g. <c>(l, n) => new Button(l, n)</c>.</param>
public sealed class ElementsList<TElement>(ILocator locator, string name, Func<ILocator, string, TElement> createElement)
    where TElement : BaseElement
{
    /// <summary>Gets a specific element from the list by index.</summary>
    public TElement GetByIndex(int index) => createElement(locator.Nth(index), $"{name} [{index}]");

    /// <summary>Gets the number of elements in the list.</summary>
    public Task<int> GetCountAsync() =>
        AllureApi.Step($"ElementsList '{name}' — Get count", () => locator.CountAsync());

    /// <summary>Gets the text content of all elements in the list.</summary>
    /// <param name="expectedCount">
    /// When provided, waits until that many elements are present to avoid reading a partially rendered list.
    /// </param>
    public Task<IReadOnlyList<string>> GetAllTextsAsync(int? expectedCount = null) =>
        AllureApi.Step($"ElementsList '{name}' — Get all texts", async () =>
        {
            if (expectedCount > 0)
            {
                await GetByIndex(expectedCount.Value - 1).WaitForDisplayedAsync();
            }
            else if (await GetCountAsync() > 0)
            {
                await GetByIndex(0).WaitForDisplayedAsync();
            }

            return await locator.AllInnerTextsAsync();
        });

    /// <summary>Iterates over the elements and performs an action on each one.</summary>
    public Task ExecuteForEachAsync(Func<TElement, int, Task> action) =>
        AllureApi.Step($"ElementsList '{name}' — Execute action for each element", async () =>
        {
            var count = await GetCountAsync();
            for (var i = 0; i < count; i++)
            {
                await action(GetByIndex(i), i);
            }
        });
}
