using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class DetailsWindow : Window
{
    private const string DataDirectoryName = "dane";
    private const string DataFileName = "pozycje.txt";

    public DetailsWindow()
    {
        InitializeComponent();
        LoadItemByIndex(0);
    }

    public DetailsWindow(int itemIndex)
    {
        InitializeComponent();
        LoadItemByIndex(itemIndex);
    }

    public DetailsWindow(string title)
    {
        InitializeComponent();
        LoadItemByTitle(title);
    }

    private void LoadItemByIndex(int index)
    {
        List<string[]>? entries = ReadEntries();
        if (entries is null)
        {
            ShowMessage("Nie znaleziono pliku danych (dane/pozycje.txt).");
            return;
        }

        if (index < 0 || index >= entries.Count)
        {
            ShowMessage("Nie znaleziono wybranej pozycji.");
            return;
        }

        DisplayEntry(entries[index]);
    }

    private void LoadItemByTitle(string title)
    {
        List<string[]>? entries = ReadEntries();
        if (entries is null)
        {
            ShowMessage("Nie znaleziono pliku danych (dane/pozycje.txt).");
            return;
        }

        string[]? match = FindEntryByTitle(entries, title);
        if (match is null)
        {
            ShowMessage("Nie znaleziono wybranej pozycji.");
            return;
        }

        DisplayEntry(match);
    }

    private static List<string[]>? ReadEntries()
    {
        string? filePath = ResolveDataFilePath();
        if (filePath is null)
        {
            return null;
        }

        var entries = new List<string[]>();
        foreach (string line in File.ReadLines(filePath, Encoding.UTF8))
        {
            string[]? parsed = ParseLine(line);
            if (parsed is not null)
            {
                entries.Add(parsed);
            }
        }

        return entries;
    }

    private static string? ResolveDataFilePath()
    {
        string currentPath = Path.Combine(Directory.GetCurrentDirectory(), DataDirectoryName, DataFileName);
        if (File.Exists(currentPath))
        {
            return currentPath;
        }

        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        for (int level = 0; level < 5 && directory is not null; level++)
        {
            string candidate = Path.Combine(directory.FullName, DataDirectoryName, DataFileName);
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }

    private static string[]? ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return null;
        }

        string[] parts = line.Split(';');
        if (parts.Length != 3)
        {
            return null;
        }

        return [parts[0].Trim(), parts[1].Trim(), parts[2].Trim()];
    }

    private static string[]? FindEntryByTitle(List<string[]> entries, string title)
    {
        string target = title.Trim();
        foreach (string[] entry in entries)
        {
            if (string.Equals(entry[0], target, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }

        return null;
    }

    private void DisplayEntry(string[] entry)
    {
        TitleTextBlock.Text = entry[0];
        YearTextBlock.Text = entry[1];
        RatingTextBlock.Text = FormatRating(entry[2]);
        StatusTextBlock.IsVisible = false;
    }

    private void ShowMessage(string message)
    {
        TitleTextBlock.Text = "—";
        YearTextBlock.Text = "—";
        RatingTextBlock.Text = "—";
        StatusTextBlock.Text = message;
        StatusTextBlock.IsVisible = true;
    }

    private static string FormatRating(string rawRating)
    {
        return int.TryParse(rawRating, out _) ? $"{rawRating} / 10" : rawRating;
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
