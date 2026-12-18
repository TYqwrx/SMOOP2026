using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Xml.Serialization;

namespace Lab9Wpf;

public class StudentsViewModel : INotifyPropertyChanged
{
    private readonly string path =
        Path.Combine(AppContext.BaseDirectory, "Students.xml");
    private readonly XmlSerializer serializer =
        new(typeof(List<Student>));
    private readonly Func<string, bool> confirm;
    private bool loaded;

    public ObservableCollection<Student> Students { get; } = new();
    public string[] Genders { get; } = new[] { "Чоловіча", "Жіноча" };

    private Student? selectedStudent;
    private string lastName = "", firstName = "", age = "";
    private string? gender;
    private string message = "";

    public Student? SelectedStudent
    {
        get => selectedStudent;
        set
        {
            if (selectedStudent == value) return;
            selectedStudent = value;
            OnChanged();
            LastName = value?.LastName ?? "";
            FirstName = value?.FirstName ?? "";
            Age = value?.Age.ToString() ?? "";
            Gender = value?.Gender;
            CommandManager.InvalidateRequerySuggested();
        }
    }

    public string LastName
    {
        get => lastName;
        set { lastName = value; OnChanged(); }
    }
    public string FirstName
    {
        get => firstName;
        set { firstName = value; OnChanged(); }
    }
    public string Age
    {
        get => age;
        set { age = value; OnChanged(); }
    }
    public string? Gender
    {
        get => gender;
        set { gender = value; OnChanged(); }
    }
    public string Message
    {
        get => message;
        set { message = value; OnChanged(); }
    }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ClearCommand { get; }

    public StudentsViewModel(Func<string, bool> confirm)
    {
        this.confirm = confirm;
        AddCommand = new RelayCommand(_ => Add(), _ => loaded);
        EditCommand = new RelayCommand(_ => Edit(),
            _ => loaded && SelectedStudent != null);
        DeleteCommand = new RelayCommand(Delete,
            p => loaded && p is IList list && list.Count > 0);
        ClearCommand = new RelayCommand(_ => Clear());
        Load();
    }

    private void Load()
    {
        try
        {
            using var file = File.OpenRead(path);
            var data = (List<Student>)serializer.Deserialize(file)!;
            foreach (var student in data) Students.Add(student);
            loaded = true;
            Message = "Дані завантажено з Students.xml.";
        }
        catch (Exception ex)
        {
            Message = "Не вдалося прочитати XML: " + ex.Message;
        }
    }

    private bool Save(List<Student> data)
    {
        try
        {
            using (var file = File.Create(path + ".tmp"))
                serializer.Serialize(file, data);
            File.Move(path + ".tmp", path, true);
            return true;
        }
        catch (Exception ex)
        {
            Message = "Помилка збереження XML: " + ex.Message;
            return false;
        }
    }

    private Student? ReadForm()
    {
        if (string.IsNullOrWhiteSpace(LastName))
            Message = "Введіть прізвище.";
        else if (string.IsNullOrWhiteSpace(FirstName))
            Message = "Введіть ім'я.";
        else if (string.IsNullOrWhiteSpace(Gender))
            Message = "Оберіть стать.";
        else if (!int.TryParse(Age, out int number)
            || number < 16 || number > 100)
            Message = "Вік має бути цілим числом від 16 до 100.";
        else
            return new Student
            {
                LastName = LastName.Trim(),
                FirstName = FirstName.Trim(),
                Age = number, Gender = Gender
            };
        return null;
    }

    private void Add()
    {
        var student = ReadForm();
        if (student == null) return;
        var data = Students.ToList();
        data.Add(student);
        if (!Save(data)) return;
        Students.Add(student);
        Clear();
        Message = "Студента додано.";
    }

    private void Edit()
    {
        if (SelectedStudent == null) return;
        int index = Students.IndexOf(SelectedStudent);
        if (index < 0) return;
        var student = ReadForm();
        if (student == null) return;
        var data = Students.ToList();
        data[index] = student;
        if (!Save(data)) return;
        Students[index] = student;
        SelectedStudent = student;
        Message = "Зміни збережено.";
    }

    private void Delete(object? parameter)
    {
        if (parameter is not IList selected) return;
        var items = selected.Cast<Student>().ToList();
        if (items.Count == 0) return;
        if (!confirm($"Видалити обрані записи ({items.Count})?"))
            return;
        var data = Students.Where(s => !items.Contains(s)).ToList();
        if (!Save(data)) return;
        foreach (var item in items) Students.Remove(item);
        Clear();
        Message = $"Видалено записів: {items.Count}.";
    }

    private void Clear()
    {
        SelectedStudent = null;
        LastName = FirstName = Age = "";
        Gender = null;
        Message = "";
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
