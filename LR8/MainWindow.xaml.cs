using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Lab8Wpf;

public partial class MainWindow : Window
{
    public ObservableCollection<Candidate> Candidates { get; } = new()
    {
        new Candidate
        {
            FullName = "Коваль Олена Іванівна", BirthYear = 1995,
            Education = "Вища", English = "Вільно", German = "Зі словником",
            Computer = true, Experience = 7, Recommendations = true
        },
        new Candidate
        {
            FullName = "Бондар Андрій Петрович", BirthYear = 2000,
            Education = "Середня спеціальна", English = "Зі словником",
            Computer = true, Experience = 3
        },
        new Candidate
        {
            FullName = "Мельник Ірина Сергіївна", BirthYear = 1990,
            Education = "Вища", English = "Вільно", French = "Зі словником",
            Computer = true, Experience = 10, Recommendations = true
        },
        new Candidate
        {
            FullName = "Шевченко Максим Олегович", BirthYear = 2003,
            Education = "Середня", German = "Зі словником", Experience = 1
        }
    };

    private ICollectionView view;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        view = CollectionViewSource.GetDefaultView(Candidates);
        UpdateCount();
    }

    private void UpdateCount()
    {
        CountText.Text = $"Показано: {view.Cast<Candidate>().Count()} з {Candidates.Count}";
    }

    private void Filter_Click(object sender, RoutedEventArgs e)
    {
        string education = ((ComboBoxItem)EducationFilter.SelectedItem).Content.ToString()!;
        int min = int.Parse(((ComboBoxItem)ExperienceFilter.SelectedItem).Content.ToString()!);
        bool pc = ComputerFilter.IsChecked == true;
        bool rec = RecommendationsFilter.IsChecked == true;

        view.Filter = obj =>
        {
            Candidate c = (Candidate)obj;
            return (education == "Усі" || c.Education == education)
                && c.Experience >= min
                && (!pc || c.Computer)
                && (!rec || c.Recommendations);
        };
        UpdateCount();
    }

    private void All_Click(object sender, RoutedEventArgs e)
    {
        EducationFilter.SelectedIndex = 0;
        ExperienceFilter.SelectedIndex = 0;
        ComputerFilter.IsChecked = false;
        RecommendationsFilter.IsChecked = false;
        view.Filter = null;
        UpdateCount();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        CandidateWindow window = new CandidateWindow(new Candidate()) { Owner = this };
        if (window.ShowDialog() == true)
        {
            Candidates.Add(window.Draft);
            UpdateCount();
        }
    }

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (CandidatesGrid.SelectedItem is not Candidate selected)
        {
            MessageBox.Show("Оберіть кандидата зі списку.");
            return;
        }

        CandidateWindow window = new CandidateWindow(selected.Copy()) { Owner = this };
        if (window.ShowDialog() == true)
        {
            int index = Candidates.IndexOf(selected);
            Candidates[index] = window.Draft;
            UpdateCount();
        }
    }
}
