using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Lab5Wpf;

public partial class MainWindow : Window
{
    Random rnd = new Random();
    int targetR, targetG, targetB;
    bool caught = false;

    public MainWindow()
    {
        InitializeComponent();
        NewRecipe();
    }

    private void Greeting_Click(object sender, RoutedEventArgs e)
    {
        Greeting.Text = ((Button)sender).Content.ToString()!;
    }

    private void HideText_Click(object sender, RoutedEventArgs e)
    {
        SampleText.Visibility = Visibility.Hidden;
    }

    private void ShowText_Click(object sender, RoutedEventArgs e)
    {
        SampleText.Visibility = Visibility.Visible;
    }

    private void HideBox_Click(object sender, RoutedEventArgs e)
    {
        InputBox.Visibility = Visibility.Hidden;
    }

    private void ShowBox_Click(object sender, RoutedEventArgs e)
    {
        InputBox.Visibility = Visibility.Visible;
    }

    private void ClearBox_Click(object sender, RoutedEventArgs e)
    {
        InputBox.Clear();
    }

    private void Puzzle_Click(object sender, RoutedEventArgs e)
    {
        Button button = (Button)sender;
        button.Visibility = Visibility.Hidden;
        if (button == B1) B2.Visibility = Visibility.Hidden;
        if (button == B2) B1.Visibility = Visibility.Visible;
        if (button == B3) B4.Visibility = Visibility.Hidden;
        if (button == B4) B3.Visibility = Visibility.Visible;
        if (button == B5) B2.Visibility = Visibility.Visible;

        if (B1.Visibility == Visibility.Hidden &&
            B2.Visibility == Visibility.Hidden &&
            B3.Visibility == Visibility.Hidden &&
            B4.Visibility == Visibility.Hidden &&
            B5.Visibility == Visibility.Hidden)
            PuzzleResult.Text = "Перемога! Усі кнопки приховано.";
    }

    private void PuzzleReset_Click(object sender, RoutedEventArgs e)
    {
        B1.Visibility = B2.Visibility = B3.Visibility =
            B4.Visibility = B5.Visibility = Visibility.Visible;
        PuzzleResult.Text = "Знайди порядок натискань.";
    }

    private async void RunButton_MouseEnter(object sender, MouseEventArgs e)
    {
        // Коротка пауза дає шанс швидко натиснути кнопку.
        await Task.Delay(250);
        if (caught || !RunButton.IsMouseOver) return;

        double maxX = Math.Max(0, GameCanvas.ActualWidth - RunButton.ActualWidth);
        double maxY = Math.Max(0, GameCanvas.ActualHeight - RunButton.ActualHeight);
        Canvas.SetLeft(RunButton, rnd.NextDouble() * maxX);
        Canvas.SetTop(RunButton, rnd.NextDouble() * maxY);
    }

    private void RunButton_Click(object sender, RoutedEventArgs e)
    {
        if (caught) return;
        caught = true;
        CatchResult.Text = "Перемога!";
        MessageBox.Show("Вітаємо! Ви впіймали кнопку!");
    }

    private void CatchReset_Click(object sender, RoutedEventArgs e)
    {
        caught = false;
        Canvas.SetLeft(RunButton, 20);
        Canvas.SetTop(RunButton, 20);
        CatchResult.Text = "Спробуй натиснути кнопку.";
    }

    private void NewRecipe()
    {
        targetR = rnd.Next(1, 6) * 50;
        targetG = rnd.Next(1, 6) * 50;
        targetB = rnd.Next(1, 6) * 50;
        Recipe.Text = $"Рецепт: R = {targetR}, G = {targetG}, B = {targetB}";
        Red.Value = Green.Value = Blue.Value = 0;
        UpdateColor();
    }

    private void NewRecipe_Click(object sender, RoutedEventArgs e)
    {
        NewRecipe();
    }

    private void ColorChanged(object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        UpdateColor();
    }

    private void UpdateColor()
    {
        if (Red == null || Green == null || Blue == null ||
            Crystal == null || CurrentColor == null || ColorResult == null)
            return;

        byte r = (byte)Red.Value;
        byte g = (byte)Green.Value;
        byte b = (byte)Blue.Value;
        Crystal.Fill = new SolidColorBrush(Color.FromRgb(r, g, b));
        CurrentColor.Text = $"Поточний колір: R = {r}, G = {g}, B = {b}";
        ColorResult.Text = (r == targetR && g == targetG && b == targetB)
            ? "Зілля готове!" : "Підбери колір кристала.";
    }
}
