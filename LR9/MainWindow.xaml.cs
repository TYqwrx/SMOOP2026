using System.Windows;

namespace Lab9Wpf;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new StudentsViewModel(text =>
            MessageBox.Show(this, text, "Підтвердження",
                MessageBoxButton.YesNo, MessageBoxImage.Question)
            == MessageBoxResult.Yes);
    }
}
