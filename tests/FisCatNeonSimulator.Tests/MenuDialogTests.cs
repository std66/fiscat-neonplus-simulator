using FisCatNeonSimulator.Core;

namespace FisCatNeonSimulator.Tests;

public class MenuDialogTests
{
    [Fact]
    public void StartsWithFirstItemSelected()
    {
        var dialog = new MenuDialog(new[] { "Első", "Második", "Harmadik" }, 2);

        Assert.Equal(0, dialog.SelectedItemIndex);
        Assert.Equal(
            new[] { "Első", "Második" },
            dialog.VisibleItems.Select(item => item.Text));
        Assert.True(dialog.VisibleItems[0].IsSelected);
        Assert.False(dialog.VisibleItems[1].IsSelected);
    }

    [Fact]
    public void SelectionMovesAndScrollsWithoutWrapping()
    {
        var dialog = new MenuDialog(new[] { "Első", "Második", "Harmadik" }, 2);

        dialog.MoveSelectionDown();
        dialog.MoveSelectionDown();
        dialog.MoveSelectionDown();

        Assert.Equal(2, dialog.SelectedItemIndex);
        Assert.Equal(1, dialog.VisibleItemStartIndex);
        Assert.Equal(
            new[] { "Második", "Harmadik" },
            dialog.VisibleItems.Select(item => item.Text));
        Assert.True(dialog.VisibleItems[1].IsSelected);

        dialog.MoveSelectionUp();
        dialog.MoveSelectionUp();
        dialog.MoveSelectionUp();

        Assert.Equal(0, dialog.SelectedItemIndex);
        Assert.Equal(0, dialog.VisibleItemStartIndex);
    }
}
