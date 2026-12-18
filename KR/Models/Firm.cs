namespace FirmDirectory.Models;

public class Firm
{
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phones { get; set; } = "";
    public string Director { get; set; } = "";
    public string Ownership { get; set; } = "";
    public string Materials { get; set; } = "";
    public string Products { get; set; } = "";

    public Firm Copy() => (Firm)MemberwiseClone();

    public string[] Fields() =>
        [Name, Address, Phones, Director, Ownership, Materials, Products];

    public string Validate()
    {
        if (Fields().Any(string.IsNullOrWhiteSpace))
            return "Заповніть усі поля картки.";

        foreach (string phone in Phones.Split(','))
        {
            int digits = phone.Count(char.IsAsciiDigit);
            if (digits < 7 || digits > 15 ||
                phone.Any(c => !char.IsAsciiDigit(c) && !" +()-".Contains(c)))
                return "Укажіть від 7 до 15 цифр у кожному номері. Номери розділіть комою.";
        }
        return "";
    }
}
