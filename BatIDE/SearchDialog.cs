using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using AvaloniaEdit;
using System.Text.RegularExpressions;

namespace BatIDE;

internal sealed class SearchDialog : Window
{
    private readonly TextEditor editor;
    private readonly TextBox find = new();
    private readonly TextBox replacement = new();
    private readonly CheckBox matchCase = new() { Content = "Match case" };
    private readonly CheckBox wholeWord = new() { Content = "Match whole word" };
    private readonly CheckBox regex = new() { Content = "Regex" };
    private readonly TextBlock status = new();
    private int? lastEmptyMatch;

    public SearchDialog(TextEditor editor, bool replace)
    {
        this.editor = editor;

        Title = replace ? "Find and replace" : "Find";
        Width = 386;
        SizeToContent = SizeToContent.Height;
        CanResize = false;
        ShowInTaskbar = false;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;

        var findNext = new Button { Content = "Find next", IsDefault = true };
        var close = new Button { Content = "Close", IsCancel = true };
        findNext.Click += (_, _) => FindNext();
        close.Click += (_, _) => HideSearch();

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 6,
            Children = { findNext }
        };

        var content = new StackPanel
        {
            Margin = new Thickness(12),
            Spacing = 6,
            Children = { new TextBlock { Text = "Find:" }, find }
        };

        if (replace)
        {
            var replaceOne = new Button { Content = "Replace" };
            var replaceAll = new Button { Content = "Replace all" };
            replaceOne.Click += (_, _) => Replace();
            replaceAll.Click += (_, _) => ReplaceAll();

            content.Children.Add(new TextBlock { Text = "Replace:" });
            content.Children.Add(replacement);
            buttons.Children.Add(replaceOne);
            buttons.Children.Add(replaceAll);
        }

        buttons.Children.Add(close);
        content.Children.Add(new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 10,
            Children = { matchCase, wholeWord, regex }
        });
        content.Children.Add(status);
        content.Children.Add(buttons);
        Content = content;

        find.TextChanged += (_, _) => lastEmptyMatch = null;
        matchCase.IsCheckedChanged += (_, _) => lastEmptyMatch = null;
        wholeWord.IsCheckedChanged += (_, _) => lastEmptyMatch = null;
        regex.IsCheckedChanged += (_, _) => lastEmptyMatch = null;
    }

    public bool HasSearchTerm => !string.IsNullOrEmpty(find.Text);

    public void ShowSearch(Window owner)
    {
        var selection = editor.SelectedText;
        if (selection.Length != 0 && !selection.Contains('\n') && !selection.Contains('\r'))
        {
            find.Text = selection;
        }

        lastEmptyMatch = null;
        status.Text = "";
        if (!IsVisible)
        {
            Show(owner);
        }

        Activate();
        find.Focus();
        find.SelectAll();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (e.CloseReason == WindowCloseReason.WindowClosing && !e.IsProgrammatic)
        {
            e.Cancel = true;
            HideSearch();
        }

        base.OnClosing(e);
    }

    private void HideSearch()
    {
        Hide();
        editor.TextArea.Focus();
    }

    public void FindNext()
    {
        Search(FindNext);
    }

    private void FindNext(Regex pattern)
    {
        var text = editor.Text;
        var offset = editor.SelectionStart + editor.SelectionLength;
        if (editor.SelectionLength == 0 && lastEmptyMatch == offset)
        {
            offset++;
        }

        var match = offset <= text.Length ? pattern.Match(text, offset) : Match.Empty;
        if (!match.Success && offset != 0)
        {
            match = pattern.Match(text);
        }

        if (!match.Success)
        {
            status.Text = "Not found";
            return;
        }

        lastEmptyMatch = match.Length == 0 ? match.Index : null;
        editor.Select(match.Index, match.Length);
        editor.ScrollToLine(editor.Document.GetLineByOffset(match.Index).LineNumber);
    }

    private void Replace()
    {
        Search(pattern =>
        {
            var offset = editor.SelectionStart;
            var match = pattern.Match(editor.Text, offset);
            if (editor.SelectionLength > 0 && match.Success && match.Index == offset && match.Length == editor.SelectionLength)
            {
                var newText = replacement.Text ?? "";
                editor.SelectedText = newText;
                editor.Select(offset + newText.Length, 0);
            }

            FindNext(pattern);
        });
    }

    private void ReplaceAll()
    {
        Search(pattern =>
        {
            var document = editor.Document;
            var selectionStart = editor.SelectionLength > 0 ? editor.SelectionStart : 0;
            var text = editor.SelectionLength > 0 ? editor.SelectedText : editor.Text;
            var matches = pattern.Matches(text).ToArray();

            using (document.RunUpdate())
            {
                for (var i = matches.Length - 1; i >= 0; i--)
                {
                    var match = matches[i];
                    document.Replace(selectionStart + match.Index, match.Length, replacement.Text ?? "");
                }
            }

            if (matches.Length > 0)
            {
                editor.Select(0, 0);
            }

            status.Text = $"{matches.Length} occurrence(s) replaced";
        });
    }

    private void Search(Action<Regex> action)
    {
        if (find.Text is not { Length: > 0 } term)
        {
            return;
        }

        try
        {
            var pattern = regex.IsChecked == true ? term : Regex.Escape(term);
            if (wholeWord.IsChecked == true)
            {
                pattern = @"\b(?:" + pattern + @")\b";
            }

            var options = RegexOptions.Multiline;
            if (matchCase.IsChecked != true)
            {
                options |= RegexOptions.IgnoreCase;
            }

            status.Text = "";
            action(new Regex(pattern, options, TimeSpan.FromSeconds(1)));
        }
        catch (ArgumentException error)
        {
            status.Text = error.Message;
        }
        catch (RegexMatchTimeoutException)
        {
            status.Text = "Search timed out.";
        }
    }
}
