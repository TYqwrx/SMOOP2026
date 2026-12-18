using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

class Program
{
    static List<Song> songs = new List<Song>();

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\nЛР №3. Робота з файлами");
            Console.WriteLine("1 - Статистика файлу\n2 - Цензор");
            Console.WriteLine("3 - Колекція пісень\n0 - Вихід");
            Console.Write("Ваш вибір: ");
            string? choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1": Statistics(); break;
                    case "2": Censor(); break;
                    case "3": SongsMenu(); break;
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

    static string Ask(string message)
    {
        Console.Write(message);
        return Console.ReadLine() ?? "";
    }

    static string ReadPath(string message, string file)
    {
        string path = Ask(message).Trim().Trim('"');
        if (path == "") path = Path.Combine(AppContext.BaseDirectory, file);
        return path;
    }

    static void Statistics()
    {
        string path = ReadPath("Шлях до файлу (Enter - text.txt): ", "text.txt");
        string text = File.ReadAllText(path);
        string vowels = "аеєиіїоуюяaeiouy";
        string consonants = "бвгґджзйклмнпрстфхцчшщbcdfghjklmnpqrstvwxz";
        int sentences = Regex.Split(text, @"[.!?]+")
            .Count(s => s.Any(char.IsLetterOrDigit));
        Console.WriteLine("Речень: " + sentences);
        Console.WriteLine("Великих літер: " + text.Count(char.IsUpper));
        Console.WriteLine("Малих літер: " + text.Count(char.IsLower));
        Console.WriteLine("Голосних літер: " +
            text.Count(c => vowels.Contains(char.ToLowerInvariant(c))));
        Console.WriteLine("Приголосних літер: " +
            text.Count(c => consonants.Contains(char.ToLowerInvariant(c))));
        Console.WriteLine("Цифр: " + text.Count(char.IsDigit));
    }

    static void Censor()
    {
        string path = ReadPath("Шлях до тексту (Enter - censor.txt): ", "censor.txt");
        string wordsPath = ReadPath("Шлях до слів (Enter - words.txt): ", "words.txt");
        string text = File.ReadAllText(path);
        string[] words = File.ReadAllText(wordsPath).Split(
            new[] { ' ', '\r', '\n', '\t', ',', ';' },
            StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine("Початковий текст:\n" + text);
        foreach (string word in words)
        {
            text = Regex.Replace(text, @"\b" + Regex.Escape(word) + @"\b",
                new string('*', word.Length), RegexOptions.IgnoreCase);
        }
        string result = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path))!,
            Path.GetFileNameWithoutExtension(path) + "_censored.txt");
        File.WriteAllText(result, text);
        Console.WriteLine("Результат:\n" + text);
        Console.WriteLine("Збережено: " + result);
    }

    static void SongsMenu()
    {
        while (true)
        {
            Console.WriteLine("\nКОЛЕКЦІЯ ПІСЕНЬ");
            Console.WriteLine("1 - Додати\n2 - Показати всі\n3 - Видалити");
            Console.WriteLine("4 - Змінити\n5 - Пошук\n6 - Зберегти");
            Console.WriteLine("7 - Завантажити\n8 - Пісні виконавця\n0 - Назад");
            try
            {
                switch (Ask("Ваш вибір: "))
                {
                    case "1":
                        songs.Add(ReadSong());
                        Console.WriteLine("Пісню додано.");
                        break;
                    case "2": ShowSongs(songs); break;
                    case "3":
                        int delete = SelectSong();
                        if (delete >= 0)
                        {
                            songs.RemoveAt(delete);
                            Console.WriteLine("Пісню видалено.");
                        }
                        break;
                    case "4":
                        int edit = SelectSong();
                        if (edit >= 0)
                        {
                            songs[edit] = ReadSong();
                            Console.WriteLine("Пісню змінено.");
                        }
                        break;
                    case "5":
                        string query = Ask("Введіть слово або рік: ");
                        ShowSongs(songs.Where(s => s.ToString().Contains(
                            query, StringComparison.OrdinalIgnoreCase)));
                        break;
                    case "6":
                        string save = ReadPath("Шлях (Enter - songs.json): ", "songs.json");
                        File.WriteAllText(save, JsonSerializer.Serialize(songs,
                            new JsonSerializerOptions { WriteIndented = true }));
                        Console.WriteLine("Збережено: " + save);
                        break;
                    case "7":
                        string load = ReadPath("Шлях (Enter - songs.json): ", "songs.json");
                        songs = JsonSerializer.Deserialize<List<Song>>(
                            File.ReadAllText(load)) ?? new List<Song>();
                        Console.WriteLine("Завантажено пісень: " + songs.Count);
                        break;
                    case "8":
                        string name = Ask("Введіть виконавця: ").Trim();
                        ShowSongs(songs.Where(s => s.Performers.Any(p =>
                            p.Equals(name, StringComparison.OrdinalIgnoreCase))));
                        break;
                    case "0": return;
                    default: Console.WriteLine("Невірний пункт."); break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }

    static Song ReadSong()
    {
        Song song = new Song();
        song.Title = Ask("Назва: ");
        song.Author = Ask("ПІБ автора: ");
        song.Composer = Ask("Композитор: ");
        int year;
        while (!int.TryParse(Ask("Рік написання: "), out year))
            Console.WriteLine("Введіть ціле число.");
        song.Year = year;
        string path = Ask("Шлях до тексту пісні (Enter - ввести текст): ").Trim().Trim('"');
        if (path == "")
            song.Lyrics = Ask("Текст пісні: ");
        else
            song.Lyrics = File.ReadAllText(path);
        song.Performers = Ask("Виконавці через кому: ")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return song;
    }

    static int SelectSong()
    {
        ShowSongs(songs);
        if (int.TryParse(Ask("Номер пісні: "), out int number)
            && number >= 1 && number <= songs.Count)
            return number - 1;
        Console.WriteLine("Невірний номер.");
        return -1;
    }

    static void ShowSongs(IEnumerable<Song> list)
    {
        int i = 1;
        foreach (Song song in list)
            Console.WriteLine((i++) + ". " + song);
        if (i == 1) Console.WriteLine("Пісень не знайдено.");
    }
}

class Song
{
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Composer { get; set; } = "";
    public int Year { get; set; }
    public string Lyrics { get; set; } = "";
    public string[] Performers { get; set; } = Array.Empty<string>();

    public override string ToString()
    {
        return $"{Title}, {Year}\nАвтор: {Author}; композитор: {Composer}" +
            $"\nВиконавці: {string.Join(", ", Performers)}\nТекст: {Lyrics}\n";
    }
}
