using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Firm
{
    public string Name, Profile, Director, Address;
    public DateTime Founded;
    public int Employees;

    public Firm(string name, DateTime founded, string profile,
        string director, int employees, string address)
    {
        Name = name; Founded = founded; Profile = profile;
        Director = director; Employees = employees; Address = address;
    }

    public override string ToString()
    {
        return $"{Name} | {Founded:dd.MM.yyyy} | {Profile} | " +
            $"{Director} | {Employees} | {Address}";
    }
}

class Phone
{
    public string Name, Manufacturer;
    public decimal Price;
    public DateTime ReleaseDate;

    public Phone(string name, string manufacturer, decimal price,
        DateTime releaseDate)
    {
        Name = name; Manufacturer = manufacturer;
        Price = price; ReleaseDate = releaseDate;
    }

    public override string ToString()
    {
        return $"{Name} | {Manufacturer} | {Price} у.о. | {ReleaseDate:dd.MM.yyyy}";
    }
}

class Employer
{
    public string Name, Profession;
    public DateTime Birth;
    public int Experience;
    public bool HigherEducation;
    public decimal Salary;

    public Employer(string name, string profession, DateTime birth,
        int exp, bool education, decimal salary)
    {
        Name = name; Profession = profession; Birth = birth;
        Experience = exp; HigherEducation = education; Salary = salary;
    }

    public override string ToString()
    {
        string education = HigherEducation ? "так" : "ні";
        return $"{Name} | {Profession} | {Birth:dd.MM.yyyy} | " +
            $"Стаж: {Experience} р. | Вища освіта: {education} | {Salary} грн";
    }
}

class President : Employer
{
    public President(string name, DateTime birth, int exp,
        bool education, decimal salary)
        : base(name, "Президент", birth, exp, education, salary) { }
}

class Manager : Employer
{
    public Manager(string name, string profession, DateTime birth,
        int exp, bool education, decimal salary)
        : base(name, profession, birth, exp, education, salary) { }
}

class Worker : Employer
{
    public Worker(string name, string profession, DateTime birth,
        int exp, bool education, decimal salary)
        : base(name, profession, birth, exp, education, salary) { }
}

class Company
{
    public string Name = "ТехноПром";
    public List<Employer> Employees = new List<Employer>();
}

class Program
{
    static DateTime today = DateTime.Today;
    static List<Firm> firms = new List<Firm>()
    {
        new Firm("Food", today.AddYears(-3), "Маркетинг",
            "Anna White", 120, "London, King St 10"),
        new Firm("TechLab", today.AddYears(-1), "IT",
            "John Green", 280, "Berlin, Park St 5"),
        new Firm("White Studio", today.AddYears(-4), "Маркетинг",
            "Mark Black", 80, "London, Lake St 7"),
        new Firm("City Market", today.AddDays(-120), "Торгівля",
            "Oliver White", 300, "Paris, Main St 12"),
        new Firm("DataWorks", today.AddDays(-200), "IT",
            "Kate Brown", 350, "Kyiv, Central St 8"),
        new Firm("Food Express", today.AddDays(-100), "Торгівля",
            "Paul Smith", 100, "London, West St 3"),
        new Firm("Media Group", today.AddYears(-5), "Маркетинг",
            "Jane Black", 95, "Prague, East St 15")
    };

    static List<Phone> phones = new List<Phone>()
    {
        new Phone("Xperia XZ", "Sony", 90, new DateTime(2016, 9, 1)),
        new Phone("Galaxy A12", "Samsung", 180, new DateTime(2020, 11, 24)),
        new Phone("iPhone 13", "Apple", 650, new DateTime(2021, 9, 24)),
        new Phone("iPhone 13", "Apple", 620, new DateTime(2021, 9, 24)),
        new Phone("Galaxy S22", "Samsung", 550, new DateTime(2022, 2, 25)),
        new Phone("Galaxy S22", "Samsung", 530, new DateTime(2022, 2, 25)),
        new Phone("iPhone 15", "Apple", 890, new DateTime(2023, 9, 22)),
        new Phone("Xperia 5", "Sony", 700, new DateTime(2019, 10, 4)),
        new Phone("Redmi Note 12", "Xiaomi", 400, new DateTime(2023, 3, 23)),
        new Phone("Redmi Note 13", "Xiaomi", 450, new DateTime(2024, 1, 15)),
        new Phone("iPhone 16", "Apple", 1050, new DateTime(2024, 9, 20)),
        new Phone("Galaxy S24", "Samsung", 800, new DateTime(2024, 1, 31))
    };

    static Company company = new Company
    {
        Employees = new List<Employer>()
        {
            new President("Олег Бондар", new DateTime(1976, 10, 12), 28, true, 50000),
            new Manager("Ірина Коваль", "HR-менеджер",
                new DateTime(1984, 5, 12), 18, true, 33000),
            new Manager("Анна Мельник", "Менеджер продажів",
                new DateTime(1998, 10, 5), 5, true, 26000),
            new Manager("Володимир Лис", "Менеджер виробництва",
                new DateTime(1991, 6, 15), 10, true, 30000),
            new Worker("Олександр Кравець", "Інженер",
                new DateTime(1982, 10, 2), 21, true, 26000),
            new Worker("Володимир Гриценко", "Оператор",
                new DateTime(1986, 10, 14), 18, true, 25000),
            new Worker("Андрій Бойко", "Інженер",
                new DateTime(1987, 3, 3), 17, true, 24000),
            new Worker("Ірина Савчук", "Оператор",
                new DateTime(1990, 2, 8), 15, true, 23000),
            new Worker("Ольга Мороз", "Бухгалтер",
                new DateTime(1992, 10, 18), 13, true, 22000),
            new Worker("Петро Романюк", "Слюсар",
                new DateTime(1993, 7, 9), 12, false, 21000),
            new Worker("Надія Шевченко", "Бухгалтер",
                new DateTime(1995, 4, 10), 10, true, 20500),
            new Worker("Дмитро Ткач", "Оператор",
                new DateTime(1996, 10, 20), 9, false, 20000),
            new Worker("Володимир Левченко", "Інженер",
                new DateTime(1997, 6, 25), 8, true, 19500),
            new Worker("Сергій Олійник", "Слюсар",
                new DateTime(1998, 8, 15), 7, false, 19000),
            new Worker("Володимир Козак", "Оператор",
                new DateTime(2001, 10, 24), 4, true, 18000),
            new Worker("Юлія Гнатюк", "Оператор",
                new DateTime(2003, 11, 11), 2, false, 15500)
        }
    };

    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.WriteLine("\nЛР №2 - LINQ to Objects");
            Console.WriteLine("1 - Фірми\n2 - Телефони\n3 - Підприємство\n0 - Вихід");
            Console.Write("Ваш вибір: ");
            switch (Console.ReadLine())
            {
                case "1": FirmMenu(); break;
                case "2": PhoneMenu(); break;
                case "3": CompanyMenu(); break;
                case "0": return;
                case null: return;
                default: Console.WriteLine("Невірний пункт."); break;
            }
        }
    }

    static void FirmMenu()
    {
        while (true)
        {
            Console.WriteLine("\nФІРМИ");
            Console.WriteLine("1 - Усі фірми та Food");
            Console.WriteLine("2 - Профіль та кількість співробітників");
            Console.WriteLine("3 - Адреса, директор і дата заснування\n0 - Назад");
            Console.Write("Ваш вибір: ");
            switch (Console.ReadLine())
            {
                case "0": case null: return;
                case "1":
                    Show("1. Усі фірми", from f in firms select f);
                    Show("2. Назва Food", firms.Where(f => f.Name == "Food"));
                    break;
                case "2":
                    Show("3. Маркетинг", firms.Where(f => f.Profile == "Маркетинг"));
                    Show("4. Маркетинг або IT", firms.Where(f =>
                        f.Profile == "Маркетинг" || f.Profile == "IT"));
                    Show("5. Більше 100 співробітників",
                        firms.Where(f => f.Employees > 100));
                    Show("6. Від 100 до 300 співробітників",
                        firms.Where(f => f.Employees >= 100 && f.Employees <= 300));
                    break;
                case "3":
                    Show("7. Лондон", firms.Where(f => f.Address.Contains("London")));
                    Show("8. Директор White", firms.Where(f =>
                        f.Director.Split(' ').Last() == "White"));
                    Show("9. Засновані понад два роки тому", firms.Where(f =>
                        f.Founded < today.AddYears(-2)));
                    Show("10. Засновані понад 150 днів тому", firms.Where(f =>
                        (today - f.Founded).TotalDays > 150));
                    Show("11. Директор Black, назва містить White", firms.Where(f =>
                        f.Director.Split(' ').Last() == "Black" &&
                        f.Name.Split(' ').Contains("White")));
                    break;
                default: Console.WriteLine("Невірний пункт."); break;
            }
        }
    }

    static void PhoneMenu()
    {
        while (true)
        {
            Console.WriteLine("\nТЕЛЕФОНИ");
            Console.WriteLine("1 - Кількість телефонів");
            Console.WriteLine("2 - Мінімум, максимум, дати та середня ціна");
            Console.WriteLine("3 - П'ять найдорожчих і найдешевших");
            Console.WriteLine("4 - Три найстаріші та найновіші");
            Console.WriteLine("5 - Статистика\n0 - Назад");
            Console.Write("Ваш вибір: ");
            switch (Console.ReadLine())
            {
                case "0": case null: return;
                case "1":
                    Console.WriteLine("1. Усього: " + phones.Count());
                    Console.WriteLine("2. Ціна > 100: " + phones.Count(p => p.Price > 100));
                    Console.WriteLine("3. Ціна 400-700: " + phones.Count(p =>
                        p.Price >= 400 && p.Price <= 700));
                    Console.Write("Введіть виробника: ");
                    string maker = Console.ReadLine() ?? "";
                    Console.WriteLine("4. " + maker + ": " + phones.Count(p =>
                        p.Manufacturer.Equals(maker, StringComparison.OrdinalIgnoreCase)));
                    break;
                case "2":
                    Console.WriteLine("5. Найдешевший: " +
                        phones.OrderBy(p => p.Price).First());
                    Console.WriteLine("6. Найдорожчий: " +
                        phones.OrderByDescending(p => p.Price).First());
                    Console.WriteLine("7. Найстаріший: " +
                        phones.OrderBy(p => p.ReleaseDate).First());
                    Console.WriteLine("8. Найновіший: " +
                        phones.OrderByDescending(p => p.ReleaseDate).First());
                    Console.WriteLine($"9. Середня ціна: {phones.Average(p => p.Price):F2} у.о.");
                    break;
                case "3":
                    Show("10. П'ять найдорожчих",
                        phones.OrderByDescending(p => p.Price).Take(5));
                    Show("11. П'ять найдешевших",
                        phones.OrderBy(p => p.Price).Take(5));
                    break;
                case "4":
                    Show("12. Три найстаріші",
                        phones.OrderBy(p => p.ReleaseDate).Take(3));
                    Show("13. Три найновіші",
                        phones.OrderByDescending(p => p.ReleaseDate).Take(3));
                    break;
                case "5":
                    Console.WriteLine("\n14. За виробниками:");
                    foreach (var g in phones.GroupBy(p => p.Manufacturer))
                        Console.WriteLine($"{g.Key}: {g.Count()}");
                    Console.WriteLine("\n15. За моделями:");
                    foreach (var g in phones.GroupBy(p => p.Name))
                        Console.WriteLine($"{g.Key}: {g.Count()}");
                    Console.WriteLine("\n16. За роками:");
                    foreach (var g in phones.GroupBy(p => p.ReleaseDate.Year)
                        .OrderBy(g => g.Key))
                        Console.WriteLine($"{g.Key}: {g.Count()}");
                    break;
                default: Console.WriteLine("Невірний пункт."); break;
            }
        }
    }

    static void CompanyMenu()
    {
        List<Employer> people = company.Employees;
        var workers = people.OfType<Worker>();
        var managers = people.OfType<Manager>();
        while (true)
        {
            Console.WriteLine("\nПІДПРИЄМСТВО " + company.Name);
            Console.WriteLine("1 - Кількість і зарплата");
            Console.WriteLine("2 - Десять робітників за стажем");
            Console.WriteLine("3 - Менеджери та народжені у жовтні");
            Console.WriteLine("4 - Усі Володимири та премія\n0 - Назад");
            Console.Write("Ваш вибір: ");
            switch (Console.ReadLine())
            {
                case "0": case null: return;
                case "1":
                    Console.WriteLine("1. Усі працівники: " + people.Count());
                    Console.WriteLine("   Робітники (Worker): " + workers.Count());
                    Console.WriteLine("2. Зарплата всіх: " + people.Sum(p => p.Salary) + " грн");
                    Console.WriteLine("   Зарплата робітників: " + workers.Sum(p => p.Salary) + " грн");
                    break;
                case "2":
                    var top = workers.OrderByDescending(w => w.Experience)
                        .Take(10).ToList();
                    Show("3. Десять робітників з найбільшим стажем", top);
                    var young = top.Where(w => w.HigherEducation)
                        .OrderByDescending(w => w.Birth).First();
                    Console.WriteLine("Наймолодший з вищою освітою: " + young);
                    break;
                case "3":
                    Console.WriteLine("4. Наймолодший менеджер: " +
                        managers.OrderByDescending(m => m.Birth).First());
                    Console.WriteLine("   Найстарший менеджер: " +
                        managers.OrderBy(m => m.Birth).First());
                    Console.WriteLine("\n5. Робітники, народжені у жовтні (за професією):");
                    var october = workers.Where(p => p.Birth.Month == 10)
                        .ToList();
                    foreach (var g in october.GroupBy(p => p.Profession)
                        .OrderBy(g => g.Key))
                    {
                        Console.WriteLine(g.Key + ":");
                        foreach (var p in g)
                            Console.WriteLine($"  {p.Name} | {p.Birth:dd.MM.yyyy}");
                    }
                    break;
                case "4":
                    var volodymyrs = people.Where(p =>
                        p.Name.Split(' ')[0] == "Володимир").ToList();
                    Show("6. Усі Володимири", volodymyrs);
                    var winner = volodymyrs.OrderByDescending(p => p.Birth).First();
                    Console.WriteLine($"Вітаємо, {winner.Name}! Ваша премія: " +
                        $"{winner.Salary / 3:F2} грн.");
                    break;
                default: Console.WriteLine("Невірний пункт."); break;
            }
        }
    }

    static void Show<T>(string title, IEnumerable<T> items)
    {
        Console.WriteLine("\n" + title);
        foreach (var item in items) Console.WriteLine(item);
    }
}
