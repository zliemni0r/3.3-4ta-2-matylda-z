using System;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnCountClick(object? sender, RoutedEventArgs e)
    {
        string? path = ResolveDataFilePath();
        if (path is null)
        {
            CountText.Text = "Nie znaleziono pliku dane/pozycje.txt.";
            return;
        }

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);
        CountText.Text = $"Pozycji w pliku: {lines.Length}";
    }

    private static string? ResolveDataFilePath()
    {
        string directPath = Path.Combine("dane", "pozycje.txt");
        if (File.Exists(directPath))
        {
            return directPath;
        }

        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 5 && directory is not null; i++)
        {
            string candidate = Path.Combine(directory.FullName, "dane", "pozycje.txt");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }
}