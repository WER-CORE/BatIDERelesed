using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace BatIDE;

public partial class Form1 : Window
{
    public static bool IsActivedFormEditor;

    public Form1()
    {
        InitializeComponent();
    }

    private void CloseForms_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Open_MouseEnter(object? sender, PointerEventArgs e)
    {
        OpenFileButton.Content = "Open x";
        OpenFileButton.Background = Brushes.Green;
    }

    private void Open_MouseLeave(object? sender, PointerEventArgs e)
    {
        OpenFileButton.Content = "Open";
        OpenFileButton.Background = Brushes.Black;
    }

    private void Create_MouseEnter(object? sender, PointerEventArgs e)
    {
        Create.Content = "Create x";
        Create.Background = Brushes.Green;
    }

    private void Create_MouseLeave(object? sender, PointerEventArgs e)
    {
        Create.Content = "Create";
        Create.Background = Brushes.Black;
    }

    private async void Create_Click(object? sender, RoutedEventArgs e)
    {
        await OpenProjectAsync(create: true);
    }

    private async void Open_Click(object? sender, RoutedEventArgs e)
    {
        await OpenProjectAsync(create: false);
    }

    private async Task OpenProjectAsync(bool create)
    {
        try
        {
            var path = await FileDialogs.SelectProjectAsync(this, create);
            if (path is null)
            {
                return;
            }

            if (!IsActivedFormEditor)
            {
                var batEditor = new BatEditor();
                batEditor.Show();
                IsActivedFormEditor = true;
            }
        }
        catch (Exception error) when (FileDialogs.IsFileError(error))
        {
            await EditorDialogs.ShowMessageAsync(this, "!", error.Message);
        }
    }

    private void CloseForms_MouseEnter_1(object? sender, PointerEventArgs e)
    {
        CloseForms.Background = Brushes.Red;
    }

    private void CloseForms_MouseLeave_1(object? sender, PointerEventArgs e)
    {
        CloseForms.Background = Brushes.Black;
    }

    private void HideForms_Click_1(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void HideForms_MouseEnter_1(object? sender, PointerEventArgs e)
    {
        HideForms.Background = Brushes.Aqua;
    }

    private void HideForms_MouseLeave_1(object? sender, PointerEventArgs e)
    {
        HideForms.Background = Brushes.Black;
    }
}
