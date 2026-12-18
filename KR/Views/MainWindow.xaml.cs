using System.Windows;
using FirmDirectory.Models;
using FirmDirectory.ViewModels;

namespace FirmDirectory.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel vm = null!;

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            vm = new MainViewModel();
            DataContext = vm;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Помилка читання. " + ex.Message, "Довідник фірм");
            Loaded += (_, _) => Close();
        }
    }

    private void Find_Click(object sender, RoutedEventArgs e)
    {
        vm.ApplyFilter(Query.Text, TypeBox.SelectedItem as string ?? "Усі");
    }

    private void Reset_Click(object sender, RoutedEventArgs e) => ResetFilter();

    private void ResetFilter()
    {
        Query.Clear();
        TypeBox.SelectedIndex = 0;
        vm.ApplyFilter("", "Усі");
    }

    private void OpenEditor(Firm? original)
    {
        var editor = new FirmWindow(vm, original) { Owner = this };
        if (editor.ShowDialog() == true)
            ResetFilter();
    }

    private void Add_Click(object sender, RoutedEventArgs e) => OpenEditor(null);

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (vm.Selected == null) MessageBox.Show("Оберіть фірму зі списку.");
        else OpenEditor(vm.Selected);
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        var firm = vm.Selected;
        if (firm == null)
        {
            MessageBox.Show("Оберіть фірму зі списку.");
            return;
        }
        if (MessageBox.Show(this, $"Видалити «{firm.Name}»?", "Підтвердження",
            MessageBoxButton.YesNo, MessageBoxImage.Question,
            MessageBoxResult.No) != MessageBoxResult.Yes) return;

        try { vm.Delete(firm); }
        catch (Exception ex) { MessageBox.Show("Помилка запису. " + ex.Message); }
    }
}
