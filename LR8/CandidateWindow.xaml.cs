using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace Lab8Wpf;

public partial class CandidateWindow : Window
{
    public Candidate Draft { get; }
    public int[] Years { get; } = Enumerable.Range(DateTime.Today.Year - 100, 83)
        .Reverse().ToArray();
    public int[] ExperienceYears { get; } = Enumerable.Range(0, 71).ToArray();
    public string[] EducationLevels { get; } = new[]
        { "Середня", "Середня спеціальна", "Вища" };
    public string[] LanguageLevels { get; } = new[]
        { "Не володію", "Вільно", "Зі словником" };

    public CandidateWindow(Candidate candidate)
    {
        Draft = candidate;
        InitializeComponent();
        DataContext = this;
    }

    private void NameChanged(object sender, TextChangedEventArgs e)
    {
        if (ErrorText != null) ErrorText.Text = "";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        Draft.FullName = Draft.FullName.Trim();
        if (!Regex.IsMatch(Draft.FullName, @"^[\p{L}'’\-]+(?:\s+[\p{L}'’\-]+){2,}$"))
        {
            ErrorText.Text = "Введіть ПІБ (щонайменше три слова без цифр).";
            return;
        }
        int age = DateTime.Today.Year - Draft.BirthYear;
        if (age < 18 || age > 100)
        {
            ErrorText.Text = "Оберіть коректний рік народження.";
            return;
        }
        if (Draft.Experience > age - 16)
        {
            ErrorText.Text = "Стаж завеликий для зазначеного року народження.";
            return;
        }

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
