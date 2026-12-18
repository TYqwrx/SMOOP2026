using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace Lab7Wpf;

public class User
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string IdNumber { get; set; } = "";
    public DateTime BirthDate { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; } = "";
    public string Address { get; set; } = "";
    public string ZipCode { get; set; } = "";
    public string About { get; set; } = "";
    public string Signature { get; set; } = "";
    public string PhotoPath { get; set; } = "";
    public string Login { get; set; } = "";
    public string Email { get; set; } = "";
    public string Salt { get; set; } = "";
    public string PasswordHash { get; set; } = "";
}

static class UserStorage
{
    static string path = Path.Combine(AppContext.BaseDirectory, "users.json");

    public static List<User> Load()
    {
        if (!File.Exists(path)) return new List<User>();
        return JsonSerializer.Deserialize<List<User>>(File.ReadAllText(path))
            ?? new List<User>();
    }

    public static void Save(List<User> users)
    {
        string json = JsonSerializer.Serialize(users,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(path, json);
    }

    public static string NewSalt()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
    }

    public static string Hash(string password, string salt)
    {
        byte[] result = Rfc2898DeriveBytes.Pbkdf2(password,
            Convert.FromBase64String(salt), 100000, HashAlgorithmName.SHA256, 32);
        return Convert.ToBase64String(result);
    }
}
