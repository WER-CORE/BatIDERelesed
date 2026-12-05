using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform;
using AvaloniaEdit;
using AvaloniaEdit.CodeCompletion;
using AvaloniaEdit.Document;
using AvaloniaEdit.Editing;

namespace BatIDE;

public sealed class BatTextEditor : TextEditor
{
    private static readonly Lazy<BatchCompletion[]> Commands = new(LoadCommands);
    private CompletionWindow? completionWindow;

    public BatTextEditor()
    {
        TextArea.SelectionBrush = new SolidColorBrush(Color.FromArgb(60, 0, 192, 0));
        Options.EnableHyperlinks = false;
        Options.EnableEmailHyperlinks = false;
        TextArea.TextEntered += CodeTXT_TextEntered;
        TextArea.TextEntering += CodeTXT_TextEntering;
    }

    protected override Type StyleKeyOverride => typeof(TextEditor);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyModifiers == KeyModifiers.Control && e.Key == Key.Space)
        {
            ShowCompletion(manual: true);
            e.Handled = true;
        }

        base.OnKeyDown(e);
    }

    private void CodeTXT_TextEntered(object? sender, TextInputEventArgs e)
    {
        if (e.Text is { Length: 1 } && IsCommandCharacter(e.Text[0]))
        {
            ShowCompletion(manual: false);
        }
    }

    private void CodeTXT_TextEntering(object? sender, TextInputEventArgs e)
    {
        if (completionWindow is not null && e.Text is { Length: > 0 } && !IsCommandCharacter(e.Text[0]))
        {
            completionWindow.Hide();
        }
    }

    private void ShowCompletion(bool manual)
    {
        if (completionWindow is not null)
        {
            return;
        }

        var end = CaretOffset;
        var start = end;
        while (start > 0 && IsCommandCharacter(Document.GetCharAt(start - 1)))
        {
            start--;
        }

        var prefix = Document.GetText(start, end - start);
        if ((!manual && prefix.Length < 2)
            || !Commands.Value.Any(command => command.Text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        var window = new CompletionWindow(TextArea)
        {
            StartOffset = start,
            CloseWhenCaretAtBeginning = !manual
        };

        foreach (var command in Commands.Value)
        {
            window.CompletionList.CompletionData.Add(command);
        }

        completionWindow = window;
        window.Closed += (_, _) => completionWindow = null;
        window.Show();
        window.CompletionList.SelectItem(prefix);
    }

    private static bool IsCommandCharacter(char character)
    {
        return char.IsLetterOrDigit(character) || character is '_' or '.' or '@';
    }

    private static BatchCompletion[] LoadCommands()
    {
        using var stream = AssetLoader.Open(new Uri("avares://BatIDE/BatchCommands.txt"));
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(command => new BatchCompletion(command))
            .ToArray();
    }

    private sealed class BatchCompletion(string text) : ICompletionData
    {
        public string Text { get; } = text;
        public object Content => Text;
        public object? Description => null;
        public IImage? Image => null;
        public double Priority => 0;

        public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
        {
            textArea.Document.Replace(completionSegment, Text);
        }
    }
}
