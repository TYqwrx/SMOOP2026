using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

class DoctorAppointment
{
    public int Id;
    public string Name;
    public string Qualification;
    public DateTime Date;
    public int Room;
    public int Minutes;
    public List<string> Patients = new List<string>();

    public DoctorAppointment(int id, string name, string qualification,
        DateTime date, int room, int minutes)
    {
        Id = id;
        Name = name;
        Qualification = qualification;
        Date = date;
        Room = room;
        Minutes = minutes;
    }

    public int Shift => Id % 2 == 0 ? 2 : 1;
    public int StartHour => Shift == 1 ? 8 : 14;

    public DateTime VisitTime(int index)
    {
        return Date.Date.AddHours(StartHour).AddMinutes(index * Minutes);
    }
}

class Program
{
    static int nextId = 4;
    static DateTime date = new DateTime(2026, 12, 20);
    static List<DoctorAppointment> doctors = new List<DoctorAppointment>()
    {
        new DoctorAppointment(1, "Іваненко О. М.", "Терапевт", date, 101, 20),
        new DoctorAppointment(2, "Петренко І. В.", "Невролог", date, 102, 30),
        new DoctorAppointment(3, "Коваль Н. П.", "Хірург", date, 103, 15)
    };

    static PriorityQueue<string, int> printQueue = new PriorityQueue<string, int>();
    static List<string> statistics = new List<string>();
    static string folder = AppContext.BaseDirectory;

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\nЛР №1 - Колекції. Варіант 19");
            Console.WriteLine("1 - Запис до лікаря\n2 - Аналіз текстових файлів");
            Console.WriteLine("3 - Черга друку\n0 - Вихід");
            switch (Read("Ваш вибір: "))
            {
                case "1": DoctorsMenu(); break;
                case "2": AnalyzeMenu(); break;
                case "3": PrinterMenu(); break;
                case "0": return;
                default: Console.WriteLine("Невірний пункт."); break;
            }
        }
    }

    static void DoctorsMenu()
    {
        while (true)
        {
            Console.WriteLine("\nЗАПИС ДО ЛІКАРЯ");
            Console.WriteLine("1 - Показати лікарів і записи\n2 - Додати лікаря");
            Console.WriteLine("3 - Редагувати лікаря\n4 - Видалити лікаря");
            Console.WriteLine("5 - Записати пацієнта\n0 - Назад");
            string choice = Read("Ваш вибір: ");
            if (choice == "0") return;

            if (choice == "1") ShowDoctors();
            else if (choice == "2")
            {
                var d = new DoctorAppointment(nextId++, "", "", date, 1, 20);
                FillDoctor(d);
                doctors.Add(d);
                Console.WriteLine($"Додано лікаря №{d.Id}, зміна {d.Shift}.");
            }
            else if (choice == "3" || choice == "4" || choice == "5")
            {
                ShowDoctors();
                int id = Number("Номер лікаря: ", 1, int.MaxValue);
                DoctorAppointment? d = doctors.Find(x => x.Id == id);
                if (d == null)
                {
                    Console.WriteLine("Лікаря не знайдено.");
                    continue;
                }
                if (choice == "3")
                {
                    FillDoctor(d);
                    Console.WriteLine($"Дані лікаря №{d.Id} оновлено.");
                }
                else if (choice == "4")
                {
                    if (d.Patients.Count > 0 &&
                        Read("Видалити разом із записами? (т/н): ") != "т")
                        continue;
                    doctors.Remove(d);
                    Console.WriteLine($"Лікаря №{d.Id} видалено.");
                }
                else
                {
                    if (d.Patients.Count >= 360 / d.Minutes)
                    {
                        Console.WriteLine("Вільного часу немає.");
                        continue;
                    }
                    string patient = Read("ПІБ пацієнта: ");
                    DateTime time = d.VisitTime(d.Patients.Count);
                    d.Patients.Add(patient);
                    Console.WriteLine($"Записано: {patient}, лікар {d.Name}");
                    Console.WriteLine($"{time:dd.MM.yyyy HH:mm}, каб. {d.Room}, зміна {d.Shift}.");
                }
            }
            else Console.WriteLine("Невірний пункт.");
        }
    }

    static void FillDoctor(DoctorAppointment d)
    {
        d.Name = Read("ПІБ лікаря: ");
        d.Qualification = Read("Кваліфікація: ");
        DateTime newDate;
        while (!DateTime.TryParseExact(Read("Дата (дд.мм.рррр): "),
            "dd.MM.yyyy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out newDate))
            Console.WriteLine("Невірна дата.");
        d.Date = newDate;
        d.Room = Number("Кабінет: ", 1, 999);
        d.Minutes = Number("Хвилин на пацієнта: ", 1,
            360 / Math.Max(1, d.Patients.Count));
    }

    static void ShowDoctors()
    {
        foreach (var d in doctors)
        {
            Console.WriteLine($"№{d.Id}. {d.Name} - {d.Qualification}");
            Console.WriteLine($"{d.Date:dd.MM.yyyy}, каб. {d.Room}, зміна {d.Shift}" +
                $" ({d.StartHour:00}:00-{d.StartHour + 6:00}:00), {d.Minutes} хв.");
            Console.WriteLine($"Пацієнтів: {d.Patients.Count}");
            for (int i = 0; i < d.Patients.Count; i++)
                Console.WriteLine($"  {d.VisitTime(i):HH:mm} - {d.Patients[i]}");
        }
    }

    static void AnalyzeMenu()
    {
        string[] files = File.ReadAllLines(Path.Combine(folder, "firstFile.txt"));
        while (true)
        {
            Console.WriteLine("\nАНАЛІЗ ТЕКСТУ");
            for (int i = 0; i < files.Length; i++)
                Console.WriteLine($"{i + 1} - {files[i]}");
            Console.WriteLine("0 - Назад");
            int n = Number("Оберіть файл: ", 0, files.Length);
            if (n == 0) return;

            string file = files[n - 1];
            string text = File.ReadAllText(Path.Combine(folder, file)).ToLower();
            Dictionary<string, int> words = new Dictionary<string, int>();
            foreach (Match m in Regex.Matches(text, @"[\p{L}\p{N}]+(?:['’\-][\p{L}\p{N}]+)*"))
            {
                if (words.ContainsKey(m.Value)) words[m.Value]++;
                else words.Add(m.Value, 1);
            }
            List<string> result = new List<string>();
            result.Add("Статистика файлу " + file);
            result.Add("Різних слів: " + words.Count);
            foreach (var word in words)
                result.Add($"{word.Key}: {word.Value}");
            foreach (string line in result) Console.WriteLine(line);

            if (Read("Зберегти статистику? (т/н): ") == "т")
            {
                string output = Path.GetFileNameWithoutExtension(file) + "_statistics.txt";
                File.WriteAllLines(Path.Combine(folder, output), result);
                Console.WriteLine("Збережено: " + output);
            }
            if (Read("Аналізувати ще файл? (т/н): ") != "т") return;
        }
    }

    static void PrinterMenu()
    {
        while (true)
        {
            Console.WriteLine("\nЧЕРГА ДРУКУ");
            Console.WriteLine("1 - Додати завдання\n2 - Надрукувати наступний документ");
            Console.WriteLine("3 - Показати статистику\n4 - Зберегти статистику\n0 - Назад");
            switch (Read("Ваш вибір: "))
            {
                case "0": return;
                case "1":
                    string user = Read("Користувач: ");
                    string document = Read("Документ: ");
                    int priority = Number("Пріоритет (1-5): ", 1, 5);
                    printQueue.Enqueue($"{user} | {document} | {priority}", -priority);
                    Console.WriteLine($"Додано: {document}, пріоритет {priority}.");
                    break;
                case "2":
                    if (printQueue.Count == 0)
                    {
                        Console.WriteLine("Черга порожня.");
                        break;
                    }
                    string job = printQueue.Dequeue();
                    Console.WriteLine("Надруковано: " + job);
                    statistics.Add($"{DateTime.Now:dd.MM.yyyy HH:mm:ss} | {job}");
                    break;
                case "3":
                    Console.WriteLine("Час друку | Користувач | Документ | Пріоритет");
                    foreach (var line in statistics) Console.WriteLine(line);
                    break;
                case "4":
                    File.WriteAllLines(Path.Combine(folder, "print_statistics.txt"), statistics);
                    Console.WriteLine("Збережено: print_statistics.txt");
                    break;
                default: Console.WriteLine("Невірний пункт."); break;
            }
        }
    }

    static string Read(string prompt)
    {
        Console.Write(prompt);
        string? value = Console.ReadLine();
        if (value == null) Environment.Exit(0);
        return value!.Trim();
    }

    static int Number(string prompt, int min, int max)
    {
        int value;
        while (!int.TryParse(Read(prompt), out value) || value < min || value > max)
            Console.WriteLine($"Введіть число від {min} до {max}.");
        return value;
    }
}
