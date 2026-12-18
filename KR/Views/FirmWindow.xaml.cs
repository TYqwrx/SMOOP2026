using System.Windows;
using FirmDirectory.Models;
using FirmDirectory.ViewModels;

namespace FirmDirectory.Views;

public partial class FirmWindow : Window
{
    private readonly MainViewModel vm;
    private readonly Firm? original;
    private readonly Firm draft;

    public FirmWindow(MainViewModel model, Firm? firm)
    {
        InitializeComponent();
        vm = model;
        original = firm;
        draft = firm?.Copy() ?? new Firm { Ownership = vm.Types[0] };
        Title = firm == null ? "Додавання фірми" : "Редагування фірми";
        OwnershipBox.ItemsSource = vm.Types;
        DataContext = draft;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ErrorText.Text = vm.SaveFirm(draft, original);
            if (ErrorText.Text == "") DialogResult = true;
        }
        catch (Exception ex)
        {
            ErrorText.Text = "Помилка запису. " + ex.Message;
        }
    }
}
