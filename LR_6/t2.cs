using System;
using static System.Console;

class Client
{
    public string Inn { get; init; }
    public string Address { get; init; }

    public Client(string inn, string address)
    {
        Inn = inn;
        Address = address;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"ИНН: {Inn}");
        WriteLine($"Адрес: {Address}");
    }
}

// физическое лицо
class Individual : Client
{
    public string FullName { get; init; }
    public string Gender { get; init; }
    public int BirthYear { get; init; }

    public Individual(string inn, string address,
                      string fullName, string gender, int birthYear)
        : base(inn, address)
    {
        FullName = fullName;
        Gender = gender;
        BirthYear = birthYear;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"ФИО: {FullName}");
        WriteLine($"Пол: {Gender}");
        WriteLine($"Год рождения: {BirthYear}");
    }
}

// юридическое лицо
class LegalEntity : Client
{
    public string Name { get; init; }
    public string LegalForm { get; init; }
    public DateOnly CreationDate { get; init; }

    public LegalEntity(string inn, string address,
                       string name, string legalForm, DateOnly creationDate)
        : base(inn, address)
    {
        Name = name;
        LegalForm = legalForm;
        CreationDate = creationDate;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Наименование: {Name}");
        WriteLine($"Организационно-правовая форма: {LegalForm}");
        WriteLine($"Дата создания: {CreationDate:dd.MM.yyyy}");
    }
}

class t2
{
    static void Main(string[] args)
    {
        var person = new Individual(
            "770123456789",
            "г. Ростов-на-Дону, ул. Ленина, д. 10",
            "Шевцова Анна Владимировна",
            "женский",
            2007);

        WriteLine("Физическое лицо:");
        person.ShowInfo();
        WriteLine();

        var company = new LegalEntity(
            "7707654321",
            "г. Ростов-на-Дону, ул. Обороны, д. 24",
            "Быстрые отчеты",
            "ООО",
            new DateOnly(2018, 4, 12));

        WriteLine("Юридическое лицо:");
        company.ShowInfo();
        WriteLine();
    }
}