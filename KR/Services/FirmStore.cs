using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using FirmDirectory.Models;

namespace FirmDirectory.Services;

public static class FirmStore
{
    private static readonly string Folder = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FirmDirectory");
    private static readonly string FileName = Path.Combine(Folder, "firms.json");

    public static List<Firm> Load()
    {
        string source = File.Exists(FileName) ? FileName :
            Path.Combine(AppContext.BaseDirectory, "Data", "firms.json");
        string json = File.ReadAllText(source);
        var firms = JsonSerializer.Deserialize<List<Firm>>(json);
        if (firms == null || firms.Any(f => f == null || f.Validate() != ""))
            throw new InvalidDataException("Перевірте записи у файлі " + source);
        return firms;
    }

    public static void Save(List<Firm> firms)
    {
        Directory.CreateDirectory(Folder);
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };
        string temp = FileName + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(firms, options));
        File.Move(temp, FileName, true);
    }
}
