using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace Lab7Wpf;

public partial class RegistrationWindow : Window
{
    string photoPath = "";
    public string RegisteredLogin { get; private set; } = "";

    public RegistrationWindow()
    {
        InitializeComponent();
        BirthBox.DisplayDateEnd = DateTime.Today;
    }

    private int Age(DateTime birth)
    {
        DateTime today = DateTime.Today;
        int age = today.Year - birth.Year;
        if (birth.Date > today.AddYears(-age)) age--;
        return age;
    }

    private void BirthChanged(object sender, SelectionChangedEventArgs e)
    {
        if (AgeBox != null && BirthBox.SelectedDate.HasValue)
            AgeBox.Text = Age(BirthBox.SelectedDate.Value).ToString();
        else if (AgeBox != null)
            AgeBox.Clear();
    }

    private void Photo_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "Зображення|*.png;*.jpg;*.jpeg";
        if (dialog.ShowDialog() == true)
        {
            try
            {
                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = new Uri(dialog.FileName);
                image.EndInit();
                Photo.Source = image;
                photoPath = dialog.FileName;
            }
            catch (Exception)
            {
                Error("Не вдалося відкрити зображення.");
            }
        }
    }

    private void Error(string message)
    {
        Status.Text = message;
        Status.Foreground = Brushes.Firebrick;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string email = EmailBox.Text.Trim();
        string password = NewPassword.Password;

        if (FirstNameBox.Text.Trim() == "" || LastNameBox.Text.Trim() == "" ||
            AddressBox.Text.Trim() == "" || SignatureBox.Text.Trim() == "")
        {
            Error("Заповніть ім'я, прізвище, адресу та підпис.");
            return;
        }
        if (!Regex.IsMatch(IdBox.Text.Trim(), @"^[0-9]{6,12}$"))
        {
            Error("ID-номер повинен містити від 6 до 12 цифр.");
            return;
        }
        if (!BirthBox.SelectedDate.HasValue ||
            BirthBox.SelectedDate.Value > DateTime.Today ||
            Age(BirthBox.SelectedDate.Value) > 120)
        {
            Error("Введіть коректну дату народження.");
            return;
        }
        if (MaleBox.IsChecked != true && FemaleBox.IsChecked != true)
        {
            Error("Оберіть стать.");
            return;
        }
        if (!Regex.IsMatch(ZipBox.Text.Trim(), @"^[0-9]{5}$"))
        {
            Error("Поштовий індекс повинен містити 5 цифр.");
            return;
        }
        if (login.Length < 3)
        {
            Error("Логін повинен містити не менше 3 символів.");
            return;
        }
        if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
        {
            Error("Введіть коректну електронну пошту.");
            return;
        }
        if (password.Length < 8)
        {
            Error("Пароль повинен містити не менше 8 символів.");
            return;
        }
        if (password != ConfirmPassword.Password)
        {
            Error("Паролі не збігаються.");
            return;
        }
        try
        {
            var users = UserStorage.Load();
            if (users.Any(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase)
                || u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                || u.IdNumber == IdBox.Text.Trim()))
            {
                Error("Логін, пошта або ID вже зареєстровані.");
                return;
            }
            string salt = UserStorage.NewSalt();
            User user = new User
            {
                FirstName = FirstNameBox.Text.Trim(),
                LastName = LastNameBox.Text.Trim(),
                IdNumber = IdBox.Text.Trim(),
                BirthDate = BirthBox.SelectedDate.Value,
                Age = Age(BirthBox.SelectedDate.Value),
                Gender = MaleBox.IsChecked == true ? "Чоловіча" : "Жіноча",
                Address = AddressBox.Text.Trim(),
                ZipCode = ZipBox.Text.Trim(),
                About = AboutBox.Text.Trim(),
                Signature = SignatureBox.Text.Trim(),
                PhotoPath = photoPath,
                Login = login,
                Email = email,
                Salt = salt,
                PasswordHash = UserStorage.Hash(password, salt)
            };
            users.Add(user);
            UserStorage.Save(users);
            RegisteredLogin = login;
            DialogResult = true;
        }
        catch (Exception ex)
        {
            Error("Помилка: " + ex.Message);
        }
    }

    private void Social_Click(object sender, RoutedEventArgs e)
    {
        string name = ((Button)sender).Content.ToString()!;
        MessageBox.Show($"Імітація реєстрації через {name}. " +
            "Для збереження профілю заповніть форму.", "Імітація");
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
