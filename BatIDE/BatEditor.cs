using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace BatIDE;

public partial class BatEditor : Window
{
    private readonly List<string> listprojectstring = [];
    private int loadedProjectIndex = -1;
    private SearchDialog? findDialog;
    private SearchDialog? replaceDialog;

    public BatEditor()
    {
        InitializeComponent();

        var path = Settings1.Default.path;
        var name = Settings1.Default.name;
        NameProject.Text = name + " - " + path;
        CodeTXT.Text = File.ReadAllText(path);
        CodeTXT.Document.UndoStack.ClearAll();

        AddProject(path, name);
        Opened += (_, _) => CodeTXT.TextArea.Focus();
        CodeTXT.KeyDown += CodeTXT_KeyDown;
    }

    protected override void OnClosed(EventArgs e)
    {
        Form1.IsActivedFormEditor = false;
        findDialog?.Close();
        replaceDialog?.Close();
        (EditorBackground.Source as Bitmap)?.Dispose();
        EditorBackground.Source = null;
        base.OnClosed(e);
    }

    private void CloseEditor_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void HideEditor_Click(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseEditor_MouseEnter(object? sender, PointerEventArgs e)
    {
        CloseEditor.Background = Brushes.Red;
    }

    private void CloseEditor_MouseLeave(object? sender, PointerEventArgs e)
    {
        CloseEditor.Background = Brushes.Black;
    }

    private void HideEditor_MouseEnter(object? sender, PointerEventArgs e)
    {
        HideEditor.Background = Brushes.Aqua;
    }

    private void HideEditor_MouseLeave(object? sender, PointerEventArgs e)
    {
        HideEditor.Background = Brushes.Black;
    }

    private async void saveToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        if (ListProject.SelectedIndex < 0)
        {
            await EditorDialogs.ShowMessageAsync(this, "!", "Please click on the project you want to save");
            return;
        }

        try
        {
            File.WriteAllText(listprojectstring[ListProject.SelectedIndex], CodeTXT.Text);
        }
        catch (Exception error) when (FileDialogs.IsFileError(error))
        {
            await EditorDialogs.ShowMessageAsync(this, "!", error.Message);
        }
    }

    private async void createToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        await AddProjectAsync(create: true);
    }

    private async void openToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        await AddProjectAsync(create: false);
    }

    private async Task AddProjectAsync(bool create)
    {
        try
        {
            var path = await FileDialogs.SelectProjectAsync(this, create);
            if (path is null)
            {
                return;
            }

            AddProject(path, Settings1.Default.name);
        }
        catch (Exception error) when (FileDialogs.IsFileError(error))
        {
            await EditorDialogs.ShowMessageAsync(this, "!", error.Message);
        }
    }

    private void AddProject(string path, string name)
    {
        var comparer = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        if (!listprojectstring.Contains(path, comparer))
        {
            listprojectstring.Add(path);
            ListProject.Items.Add(name);
        }
    }

    private async void backgroundEditorCodeToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Open",
                FileTypeFilter = [FilePickerFileTypes.ImageAll, FilePickerFileTypes.All]
            });

            using var file = files.FirstOrDefault();
            if (file is null)
            {
                return;
            }

            await using var stream = await file.OpenReadAsync();
            var previousBackground = EditorBackground.Source as Bitmap;
            EditorBackground.Source = new Bitmap(stream);
            previousBackground?.Dispose();
        }
        catch (Exception error) when (FileDialogs.IsFileError(error) || error is ArgumentException or InvalidOperationException)
        {
            await EditorDialogs.ShowMessageAsync(this, "!", error.Message);
        }
    }

    private async void ListProject_SelectedIndexChanged(object? sender, SelectionChangedEventArgs e)
    {
        var index = ListProject.SelectedIndex;
        if (index < 0 || index == loadedProjectIndex)
        {
            return;
        }

        var path = listprojectstring[index];
        try
        {
            CodeTXT.Text = File.ReadAllText(path);
            CodeTXT.Document.UndoStack.ClearAll();
            NameProject.Text = ListProject.Items[index] + " - " + path;
            loadedProjectIndex = index;
        }
        catch (Exception error) when (FileDialogs.IsFileError(error))
        {
            ListProject.SelectedIndex = loadedProjectIndex;
            await EditorDialogs.ShowMessageAsync(this, "!", error.Message);
        }
    }

    private void BatEditor_MouseDown(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            BeginMoveDrag(e);
        }
    }

    private async void documentalToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        var documentation = new Uri("https://learn.microsoft.com/en-us/windows-server/administration/windows-commands/windows-commands");
        try
        {
            if (!await Launcher.LaunchUriAsync(documentation))
            {
                await EditorDialogs.ShowMessageAsync(this, "!", "Could not open Windows command documentation.");
            }
        }
        catch (Exception error) when (error is Win32Exception or InvalidOperationException)
        {
            await EditorDialogs.ShowMessageAsync(this, "!", error.Message);
        }
    }

    private void сommentingToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        string selectedText = CodeTXT.SelectedText;
        if (selectedText == "" || selectedText == "::")
        {
            return;
        }

        // Retain the document's line endings when editing a selection.
        string[] lines = Regex.Split(selectedText, "(\\r\\n|\\n|\\r)");
        bool isCommented = lines[0].Trim().StartsWith("::", StringComparison.Ordinal)
            || lines[0].Trim().StartsWith("//", StringComparison.Ordinal);

        for (int i = 0; i < lines.Length; i += 2)
        {
            lines[i] = isCommented ? lines[i].TrimStart(':', '/', ' ') : "::" + lines[i];
        }

        string processedText = string.Concat(lines);
        var selectionStart = CodeTXT.SelectionStart;
        CodeTXT.SelectedText = processedText;
        CodeTXT.Select(selectionStart, processedText.Length);
    }

    private async void testToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        if (ListProject.SelectedIndex < 0)
        {
            await EditorDialogs.ShowMessageAsync(this, "!", "Please click on the project you want to test");
            return;
        }

        try
        {
            var path = listprojectstring[ListProject.SelectedIndex];
            using var bat = Process.Start(BatchFileRunner.CreateStartInfo(path));
            if (!OperatingSystem.IsWindows() && bat is not null)
            {
                await bat.WaitForExitAsync();
                if (bat.ExitCode != 0 && IsVisible)
                {
                    await EditorDialogs.ShowMessageAsync(this, "!", $"Wine exited with code {bat.ExitCode}.");
                }
            }
        }
        catch (Exception error) when (FileDialogs.IsFileError(error) || error is Win32Exception or InvalidOperationException)
        {
            await EditorDialogs.ShowMessageAsync(this, "!", error.Message);
        }
    }

    private void button2_Click(object? sender, RoutedEventArgs e)
    {
        CodeTXT.Undo();
        CodeTXT.TextArea.Focus();
    }

    private void button1_Click(object? sender, RoutedEventArgs e)
    {
        CodeTXT.Redo();
        CodeTXT.TextArea.Focus();
    }

    private void findAndReplaceToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        replaceDialog ??= new SearchDialog(CodeTXT, replace: true);
        replaceDialog.ShowSearch(this);
    }

    private void findToolStripMenuItem1_Click(object? sender, RoutedEventArgs e)
    {
        ShowFindDialog();
    }

    private void ShowFindDialog()
    {
        findDialog ??= new SearchDialog(CodeTXT, replace: false);
        findDialog.ShowSearch(this);
    }

    private async void findToGOToolStripMenuItem_Click(object? sender, RoutedEventArgs e)
    {
        await EditorDialogs.ShowGoToDialogAsync(this, CodeTXT);
        CodeTXT.TextArea.Focus();
    }

    private void CodeTXT_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.F3 && e.KeyModifiers == KeyModifiers.None)
        {
            FindNext();
            e.Handled = true;
        }
        else if (e.Key == Key.R && e.KeyModifiers == KeyModifiers.Control)
        {
            CodeTXT.Redo();
            e.Handled = true;
        }
    }

    private void FindNext()
    {
        if (findDialog is null || !findDialog.HasSearchTerm)
        {
            ShowFindDialog();
        }
        else
        {
            findDialog.FindNext();
        }
    }
}
