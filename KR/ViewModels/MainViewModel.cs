using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using FirmDirectory.Models;
using FirmDirectory.Services;

namespace FirmDirectory.ViewModels;

public class MainViewModel
{
    private readonly ObservableCollection<Firm> firms;
    public ICollectionView Firms { get; }
    private string Search { get; set; } = "";
    private string Ownership { get; set; } = "Усі";
    public string[] Types { get; } = ["Приватна", "Державна", "Комунальна"];
    public string[] Filters => ["Усі", .. Types];
    public Firm? Selected { get; set; }

    public MainViewModel()
    {
        firms = new ObservableCollection<Firm>(FirmStore.Load());
        Firms = CollectionViewSource.GetDefaultView(firms);
        Firms.Filter = Matches;
    }

    public void ApplyFilter(string text, string ownership)
    {
        Search = text;
        Ownership = ownership;
        Firms.Refresh();
    }

    private bool Matches(object item)
    {
        var firm = (Firm)item;
        if (Ownership != "Усі" && firm.Ownership != Ownership)
            return false;

        // Кожне слово має знайтися хоча б в одному з полів.
        var words = Search.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return words.All(word => firm.Fields().Any(value =>
            value.Contains(word, StringComparison.OrdinalIgnoreCase)));
    }

    public string SaveFirm(Firm draft, Firm? original)
    {
        string error = draft.Validate();
        if (error != "") return error;
        draft.Name = draft.Name.Trim();
        draft.Address = draft.Address.Trim();
        if (firms.Any(f => f != original &&
            f.Name.Equals(draft.Name, StringComparison.OrdinalIgnoreCase) &&
            f.Address.Equals(draft.Address, StringComparison.OrdinalIgnoreCase)))
            return "Фірма з такою назвою та адресою вже є.";

        var next = firms.ToList();
        if (original == null) next.Add(draft);
        else next[firms.IndexOf(original)] = draft;
        FirmStore.Save(next);

        if (original == null) firms.Add(draft);
        else firms[firms.IndexOf(original)] = draft;
        return "";
    }

    public void Delete(Firm firm)
    {
        var next = firms.ToList();
        next.Remove(firm);
        FirmStore.Save(next);
        firms.Remove(firm);
    }
}
