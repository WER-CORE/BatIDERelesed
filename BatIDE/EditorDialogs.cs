using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using AvaloniaEdit;

namespace BatIDE;

internal static class EditorDialogs
{
    public static Task ShowMessageAsync(Window owner, string title, string message)
    {
        var ok = new Button { Content = "OK", IsDefault = true, IsCancel = true };
        var dialog = new Window
        {
            Title = title,
            Width = 360,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(16),
                Spacing = 12,
                Children =
                {
                    new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
                    ok
                }
            }
        };

        ok.Click += (_, _) => dialog.Close();
        return dialog.ShowDialog(owner);
    }

    public static async Task ShowGoToDialogAsync(Window owner, TextEditor editor)
    {
        var lineNumber = new NumericUpDown
        {
            Minimum = 1,
            Maximum = editor.Document.LineCount,
            Value = editor.Document.GetLineByOffset(editor.SelectionStart).LineNumber,
            FormatString = "0",
            Increment = 1,
            ShowButtonSpinner = false
        };
        var ok = new Button { Content = "OK", IsDefault = true };
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        var dialog = new Window
        {
            Title = "Go To Line",
            Width = 270,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(12),
                Spacing = 8,
                Children =
                {
                    new TextBlock { Text = $"Line number (1 - {editor.Document.LineCount}):" },
                    lineNumber,
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Spacing = 6,
                        Children = { ok, cancel }
                    }
                }
            }
        };

        dialog.Opened += (_, _) => lineNumber.Focus();
        ok.Click += (_, _) => dialog.Close((int?)lineNumber.Value);
        cancel.Click += (_, _) => dialog.Close();

        if (await dialog.ShowDialog<int?>(owner) is int line)
        {
            editor.Select(editor.Document.GetLineByNumber(line).Offset, 0);
            editor.ScrollToLine(line);
        }
    }
}
