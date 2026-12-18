using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Lab8Wpf;

public class Candidate : INotifyPropertyChanged
{
    private string fullName = "";
    private int birthYear = DateTime.Today.Year - 25;
    private string education = "Вища";
    private string english = "Не володію";
    private string german = "Не володію";
    private string french = "Не володію";
    private bool computer;
    private int experience;
    private bool recommendations;

    public string FullName { get => fullName; set => Set(ref fullName, value); }
    public int BirthYear { get => birthYear; set => Set(ref birthYear, value); }
    public string Education { get => education; set => Set(ref education, value); }
    public string English { get => english; set => Set(ref english, value); }
    public string German { get => german; set => Set(ref german, value); }
    public string French { get => french; set => Set(ref french, value); }
    public bool Computer { get => computer; set => Set(ref computer, value); }
    public int Experience { get => experience; set => Set(ref experience, value); }
    public bool Recommendations { get => recommendations; set => Set(ref recommendations, value); }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void Set<T>(ref T field, T value,
        [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public Candidate Copy()
    {
        return new Candidate
        {
            FullName = FullName, BirthYear = BirthYear, Education = Education,
            English = English, German = German, French = French,
            Computer = Computer, Experience = Experience,
            Recommendations = Recommendations
        };
    }
}
