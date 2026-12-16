using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

namespace GuildTools.App.Views;

public enum UnsavedChangesResult
{
    Cancel,
    Discard,
    Save
}

public sealed class UnsavedChangesDialog : Window
{
    public UnsavedChangesDialog()
    {
        Title = "Unsaved changes";
        Width = 360;
        Height = 150;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        CanResize = false;

        var saveButton = new Button { Content = "Save", Width = 80 };
        var discardButton = new Button { Content = "Discard", Width = 80 };
        var cancelButton = new Button { Content = "Cancel", Width = 80 };

        saveButton.Click += (_, _) => Close(UnsavedChangesResult.Save);
        discardButton.Click += (_, _) => Close(UnsavedChangesResult.Discard);
        cancelButton.Click += (_, _) => Close(UnsavedChangesResult.Cancel);

        Content = new StackPanel
        {
            Margin = new Thickness(16),
            Spacing = 16,
            Children =
            {
                new TextBlock
                {
                    Text = "There are unsaved changes. Save before closing?",
                    TextWrapping = Avalonia.Media.TextWrapping.Wrap
                },
                new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    Spacing = 8,
                    Children = { saveButton, discardButton, cancelButton }
                }
            }
        };
    }
}
