namespace FisCatNeonSimulator.Core;

public sealed class MenuDialog
{
    private readonly IReadOnlyList<string> _items;

    public MenuDialog(IEnumerable<string> items, int visibleItemCount)
    {
        ArgumentNullException.ThrowIfNull(items);

        _items = Array.AsReadOnly(items.ToArray());
        if (_items.Count == 0)
        {
            throw new ArgumentException("A menünek legalább egy elemet kell tartalmaznia.", nameof(items));
        }

        if (visibleItemCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(visibleItemCount));
        }

        VisibleItemCount = visibleItemCount;
    }

    public IReadOnlyList<string> Items => _items;

    public int VisibleItemCount { get; }

    public int SelectedItemIndex { get; private set; }

    public int VisibleItemStartIndex { get; private set; }

    public IReadOnlyList<MenuDialogItem> VisibleItems => _items
        .Skip(VisibleItemStartIndex)
        .Take(VisibleItemCount)
        .Select((text, index) => new MenuDialogItem(
            text,
            index + VisibleItemStartIndex == SelectedItemIndex))
        .ToArray();

    public void MoveSelectionUp()
    {
        if (SelectedItemIndex == 0)
        {
            return;
        }

        SelectedItemIndex--;
        if (SelectedItemIndex < VisibleItemStartIndex)
        {
            VisibleItemStartIndex--;
        }
    }

    public void MoveSelectionDown()
    {
        if (SelectedItemIndex >= _items.Count - 1)
        {
            return;
        }

        SelectedItemIndex++;
        if (SelectedItemIndex >= VisibleItemStartIndex + VisibleItemCount)
        {
            VisibleItemStartIndex++;
        }
    }

    public void ResetSelection()
    {
        SelectedItemIndex = 0;
        VisibleItemStartIndex = 0;
    }
}

public sealed record MenuDialogItem(string Text, bool IsSelected);
