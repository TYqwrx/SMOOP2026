using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Xml.Serialization;

public class Appointment
{
    public string Doctor { get; set; } = "";
    public string Qualification { get; set; } = "";
    public DateTime Date { get; set; }
    public int Room { get; set; }
    public int Minutes { get; set; }
    public List<string> Patients { get; set; } = new List<string>();
}

class Program
{
    static Appointment[] doctors =
    {
        new Appointment { Doctor = "Коваль Олена Іванівна",
            Qualification = "Терапевт", Date = new DateTime(2026, 12, 21),
            Room = 101, Minutes = 20 },
        new Appointment { Doctor = "Бондар Ігор Петрович",
            Qualification = "Невролог", Date = new DateTime(2026, 12, 21),
            Room = 102, Minutes = 30 },
        new Appointment { Doctor = "Шевченко Марія Олегівна",
            Qualification = "Офтальмолог", Date = new DateTime(2026, 12, 21),
            Room = 103, Minutes = 15 },
        new Appointment { Doctor = "Мельник Андрій Сергійович",
            Qualification = "Хірург", Date = new DateTime(2026, 12, 21),
            Room = 104, Minutes = 30 }
    };

    static string folder = Path.Combine(AppContext.BaseDirectory, "Data");

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        Directory.CreateDirectory(folder);

        while (true)
        {
            Console.WriteLine("\nЛР №4. Серіалізація. Варіант 19");
            Console.WriteLine("1 - Показати лікарів та записи");
            Console.WriteLine("2 - Записати пацієнта");
            Console.WriteLine("3 - Зберегти BIN, XML, JSON");
            Console.WriteLine("4 - Завантажити BIN");
            Console.WriteLine("5 - Завантажити XML");
            Console.WriteLine("6 - Завантажити JSON\n0 - Вихід");
            Console.Write("Ваш вибір: ");
            try
            {
                switch (Console.ReadLine())
                {
                    case "1": Show(); break;
                    case "2": Book(); break;
                    case "3": Save(); break;
                    case "4": LoadBinary(); break;
                    case "5": LoadXml(); break;
                    case "6": LoadJson(); break;
                    case "0": case null: return;
                    default: Console.WriteLine("Невірний пункт."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }

    static DateTime StartTime(int index)
    {
        // Непарні номери - перша зміна, парні - друга.
        int hour = index % 2 == 0 ? 9 : 14;
        return doctors[index].Date.Date.AddHours(hour);
    }

    static void Show()
    {
        for (int i = 0; i < doctors.Length; i++)
        {
            Appointment d = doctors[i];
            int shift = i % 2 + 1;
            Console.WriteLine($"\n{i + 1}. {d.Doctor}, {d.Qualification}");
            Console.WriteLine($"{d.Date:dd.MM.yyyy}, каб. {d.Room}, " +
                $"зміна {shift}, огляд {d.Minutes} хв.");
            Console.WriteLine($"Прийом: {StartTime(i):HH:mm} - " +
                $"{StartTime(i).AddHours(4):HH:mm}");
            if (d.Patients.Count == 0)
                Console.WriteLine("Записів немає.");
            for (int j = 0; j < d.Patients.Count; j++)
            {
                DateTime time = StartTime(i).AddMinutes(j * d.Minutes);
                Console.WriteLine($"  {time:HH:mm} - {d.Patients[j]}");
            }
        }
    }

    static void Book()
    {
        Show();
        Console.Write("Номер лікаря: ");
        if (!int.TryParse(Console.ReadLine(), out int number)
            || number < 1 || number > doctors.Length)
        {
            Console.WriteLine("Невірний номер.");
            return;
        }
        Appointment d = doctors[number - 1];
        if ((d.Patients.Count + 1) * d.Minutes > 240)
        {
            Console.WriteLine("Вільного часу немає.");
            return;
        }
        Console.Write("ПІБ пацієнта: ");
        string name = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Введіть ПІБ.");
            return;
        }
        DateTime time = StartTime(number - 1)
            .AddMinutes(d.Patients.Count * d.Minutes);
        d.Patients.Add(name.Trim());
        Console.WriteLine($"Записано: {name}, {d.Date:dd.MM.yyyy} " +
            $"о {time:HH:mm}, кабінет {d.Room}");
    }

    static void Save()
    {
        // Двійковий формат: записуємо поля у визначеному порядку.
        using (BinaryWriter writer = new BinaryWriter(
            File.Create(Path.Combine(folder, "doctors.bin"))))
        {
            writer.Write(doctors.Length);
            foreach (Appointment d in doctors)
            {
                writer.Write(d.Doctor);
                writer.Write(d.Qualification);
                writer.Write(d.Date.ToBinary());
                writer.Write(d.Room);
                writer.Write(d.Minutes);
                writer.Write(d.Patients.Count);
                foreach (string patient in d.Patients)
                    writer.Write(patient);
            }
        }
        XmlSerializer xml = new XmlSerializer(typeof(Appointment[]));
        using (FileStream file = File.Create(Path.Combine(folder, "doctors.xml")))
            xml.Serialize(file, doctors);

        string json = JsonSerializer.Serialize(doctors,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(Path.Combine(folder, "doctors.json"), json);
        Console.WriteLine("Збережено: doctors.bin, doctors.xml, doctors.json");
        Console.WriteLine("Папка: " + folder);
    }

    static void LoadBinary()
    {
        using BinaryReader reader = new BinaryReader(
            File.OpenRead(Path.Combine(folder, "doctors.bin")));
        Appointment[] restored = new Appointment[reader.ReadInt32()];
        for (int i = 0; i < restored.Length; i++)
        {
            Appointment d = new Appointment();
            d.Doctor = reader.ReadString();
            d.Qualification = reader.ReadString();
            d.Date = DateTime.FromBinary(reader.ReadInt64());
            d.Room = reader.ReadInt32();
            d.Minutes = reader.ReadInt32();
            int count = reader.ReadInt32();
            for (int j = 0; j < count; j++)
                d.Patients.Add(reader.ReadString());
            restored[i] = d;
        }
        doctors = restored;
        Console.WriteLine("Завантажено з doctors.bin");
        Show();
    }

    static void LoadXml()
    {
        XmlSerializer xml = new XmlSerializer(typeof(Appointment[]));
        using FileStream file = File.OpenRead(Path.Combine(folder, "doctors.xml"));
        doctors = (Appointment[])xml.Deserialize(file)!;
        Console.WriteLine("Завантажено з doctors.xml");
        Show();
    }

    static void LoadJson()
    {
        string json = File.ReadAllText(Path.Combine(folder, "doctors.json"));
        doctors = JsonSerializer.Deserialize<Appointment[]>(json)!;
        Console.WriteLine("Завантажено з doctors.json");
        Show();
    }
}
