using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Lab6Wpf;

public partial class MainWindow : Window
{
    decimal accumulator;
    string operation = "";
    bool newNumber = true;
    bool error = false;
    decimal[] fuelPrices = { 55m, 58m, 62m };
    decimal revenue = 0;

    public MainWindow()
    {
        InitializeComponent();
        UpdateFuel();
        UpdateCafe();
        UpdateMode();
    }

    // Калькулятор
    private void Number_Click(object sender, RoutedEventArgs e)
    {
        string digit = ((Button)sender).Content.ToString()!;
        if (error) ResetCalculator();

        if (newNumber)
        {
            if (operation == "") History.Clear();
            Display.Text = "0";
            newNumber = false;
        }
        if (digit == ".")
        {
            if (!Display.Text.Contains(".")) Display.Text += ".";
        }
        else if (Display.Text == "0")
            Display.Text = digit;
        else if (Display.Text.Length < 24)
            Display.Text += digit;
    }

    private decimal ReadNumber()
    {
        return decimal.Parse(Display.Text, CultureInfo.InvariantCulture);
    }

    private string FormatNumber(decimal number)
    {
        return number.ToString("0.############################",
            CultureInfo.InvariantCulture);
    }

    private bool Calculate()
    {
        try
        {
            decimal value = ReadNumber();
            switch (operation)
            {
                case "+": accumulator += value; break;
                case "-": accumulator -= value; break;
                case "*": accumulator *= value; break;
                case "/": accumulator /= value; break;
            }
            Display.Text = FormatNumber(accumulator);
            return true;
        }
        catch (DivideByZeroException)
        {
            Display.Text = "Ділення на нуль";
            error = true;
            return false;
        }
        catch (OverflowException)
        {
            Display.Text = "Завелике число";
            error = true;
            return false;
        }
    }

    private void Operator_Click(object sender, RoutedEventArgs e)
    {
        if (error) return;
        string next = ((Button)sender).Content.ToString()!;
        if (operation == "")
        {
            accumulator = ReadNumber();
            History.Text = Display.Text + " " + next + " ";
        }
        else if (newNumber)
            History.Text = FormatNumber(accumulator) + " " + next + " ";
        else
        {
            string value = Display.Text;
            if (!Calculate()) return;
            History.Text += value + " " + next + " ";
        }
        operation = next;
        newNumber = true;
    }

    private void Equals_Click(object sender, RoutedEventArgs e)
    {
        if (error || operation == "" || newNumber) return;
        string value = Display.Text;
        if (Calculate())
        {
            History.Text += value + " =";
            operation = "";
            newNumber = true;
        }
    }

    private void ResetCalculator()
    {
        accumulator = 0;
        operation = "";
        newNumber = true;
        error = false;
        History.Clear();
        Display.Text = "0";
    }

    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        ResetCalculator();
    }

    private void ClearEntry_Click(object sender, RoutedEventArgs e)
    {
        if (error) ResetCalculator();
        if (operation == "") History.Clear();
        Display.Text = "0";
        newNumber = false;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (error)
        {
            ResetCalculator();
            return;
        }
        if (newNumber && operation != "") Display.Text = "0";
        if (operation == "") History.Clear();
        if (Display.Text.Length > 1)
            Display.Text = Display.Text.Remove(Display.Text.Length - 1);
        else
            Display.Text = "0";
        if (Display.Text == "-") Display.Text = "0";
        newNumber = false;
    }

    // Заправка BestOil
    private void FuelChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) UpdateFuel();
    }

    private void UpdateFuel()
    {
        FuelPrice.Text = fuelPrices[FuelType.SelectedIndex].ToString("F2");
    }

    private void ModeChanged(object sender, RoutedEventArgs e)
    {
        if (IsLoaded) UpdateMode();
    }

    private void UpdateMode()
    {
        bool litres = LitresMode.IsChecked == true;
        LitresInput.IsEnabled = litres;
        MoneyInput.IsEnabled = !litres;
        FuelResultGroup.Header = litres ? "До оплати" : "До видачі";
        FuelResult.Text = litres ? "0.00 грн" : "0.00 л";
    }

    private void CafeChanged(object sender, RoutedEventArgs e)
    {
        if (IsLoaded) UpdateCafe();
    }

    private void UpdateCafe()
    {
        HotdogQty.IsEnabled = Hotdog.IsChecked == true;
        BurgerQty.IsEnabled = Burger.IsChecked == true;
        FriesQty.IsEnabled = Fries.IsChecked == true;
        ColaQty.IsEnabled = Cola.IsChecked == true;
    }

    private decimal ReadAmount(TextBox box)
    {
        string text = box.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal number) || number < 0)
            throw new Exception("Введіть невід'ємне число.");
        return number;
    }

    private decimal CafeItem(CheckBox check, TextBox box, decimal price)
    {
        if (check.IsChecked != true) return 0;
        if (!int.TryParse(box.Text, out int count) || count <= 0)
            throw new Exception("Введіть цілу додатну кількість товару.");
        return count * price;
    }

    private void Pay_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            decimal price = fuelPrices[FuelType.SelectedIndex];
            bool litresMode = LitresMode.IsChecked == true;
            decimal fuel = litresMode ? ReadAmount(LitresInput) * price
                                       : ReadAmount(MoneyInput);
            fuel = Math.Round(fuel, 2);
            decimal cafe = CafeItem(Hotdog, HotdogQty, 55m)
                + CafeItem(Burger, BurgerQty, 75m)
                + CafeItem(Fries, FriesQty, 45m)
                + CafeItem(Cola, ColaQty, 30m);
            decimal total = fuel + cafe;
            if (total == 0)
            {
                MessageBox.Show("Замовлення порожнє.");
                return;
            }
            FuelResult.Text = litresMode ? $"{fuel:F2} грн" : $"{fuel / price:F2} л";
            CafeResult.Text = $"{cafe:F2} грн";
            TotalResult.Text = $"Всього: {total:F2} грн";
            revenue += total;
            RevenueResult.Text = $"Виручка за день: {revenue:F2} грн";
            OrderStatus.Text = "Замовлення розраховано.";
            PayButton.IsEnabled = false;
            FuelGroup.IsEnabled = CafeGroup.IsEnabled = false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка");
        }
    }

    private void NewOrder_Click(object sender, RoutedEventArgs e)
    {
        PayButton.IsEnabled = true;
        FuelGroup.IsEnabled = CafeGroup.IsEnabled = true;
        FuelType.SelectedIndex = 0;
        LitresMode.IsChecked = true;
        LitresInput.Text = MoneyInput.Text = "0";
        Hotdog.IsChecked = Burger.IsChecked = Fries.IsChecked = Cola.IsChecked = false;
        HotdogQty.Text = BurgerQty.Text = FriesQty.Text = ColaQty.Text = "0";
        UpdateFuel();
        UpdateMode();
        UpdateCafe();
        CafeResult.Text = "0.00 грн";
        TotalResult.Text = "Всього: 0.00 грн";
        OrderStatus.Text = "Введіть замовлення.";
    }
}
