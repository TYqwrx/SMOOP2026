using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Lab7Wpf;

public partial class MainWindow : Window
{
    bool purple = false;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string password = PasswordBoxLogin.Password;
        if (login == "" || password == "")
        {
            Status.Text = "Введіть логін і пароль.";
            Status.Foreground = Brushes.Firebrick;
            return;
        }
        try
        {
            User? user = UserStorage.Load().FirstOrDefault(u =>
                u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));

            if (user == null ||
                UserStorage.Hash(password, user.Salt) != user.PasswordHash)
            {
                Status.Text = "Невірний логін або пароль.";
                Status.Foreground = Brushes.Firebrick;
                return;
            }
            Status.Text = $"Вхід успішний. Вітаємо, {user.FirstName}!";
            Status.Foreground = Brushes.DarkGreen;
            PasswordBoxLogin.Clear();
        }
        catch (Exception ex)
        {
            Status.Text = "Помилка: " + ex.Message;
            Status.Foreground = Brushes.Firebrick;
        }
    }

    private void Register_Click(object sender, RoutedEventArgs e)
    {
        RegistrationWindow window = new RegistrationWindow { Owner = this };
        if (window.ShowDialog() == true)
        {
            LoginBox.Text = window.RegisteredLogin;
            Status.Text = "Реєстрація успішна. Тепер увійдіть.";
            Status.Foreground = Brushes.DarkGreen;
        }
    }

    private void Social_Click(object sender, RoutedEventArgs e)
    {
        string provider = ((Button)sender).Content.ToString()!;
        Status.Text = $"Імітація входу через {provider}: успішно.";
        Status.Foreground = Brushes.DarkGreen;
        MessageBox.Show($"Навчальна імітація входу через {provider}. " +
            "Зовнішнє підключення не виконується.", "Імітація");
    }

    private void Forgot_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("У навчальному додатку надсилання листів не реалізовано.",
            "Відновлення пароля");
    }

    private void Theme_Click(object sender, RoutedEventArgs e)
    {
        purple = !purple;
        Application.Current.Resources["AccentBrush"] = new SolidColorBrush(
            purple ? Colors.MediumPurple : Color.FromRgb(41, 126, 121));
    }
}
