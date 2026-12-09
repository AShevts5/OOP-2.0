using System;
using static System.Console;

class University
{
    public string Name;
    public string Address;

    public University(string name, string address)
    {
        Name = name;
        Address = address;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"Наименование университета: {Name}");
        WriteLine($"Адрес: {Address}");
    }
}

class Faculty : University
{
    public string FacultyName { get; init; }
    public string DeanFullName { get; init; }

    public Faculty(string name, string address,
                   string facultyName, string deanFullName)
        : base(name, address)
    {
        FacultyName = facultyName;
        DeanFullName = deanFullName;
    }

    public override void ShowInfo()
    {
        WriteLine($"Наименование факультета: {FacultyName}");
        WriteLine($"ФИО декана: {DeanFullName}");
        base.ShowInfo();
    }
}

class t3
{
    static void Main(string[] args)
    {
        var university = new University(
            "РГЭУ (РИНХ)",
            "г. Ростов-на-Дону, ул. Большая Садовая, д. 69");

        WriteLine("Университет:");
        university.ShowInfo();
        WriteLine();

        var faculty = new Faculty(
            "РГЭУ (РИНХ)",
            "г. Ростов-на-Дону, ул. Большая Садовая, д. 69",
            "Факультет Компьютерных технологий и информационной безопасности",
            "Тищенко Евгений Николаевич");

        WriteLine("Факультет:");
        faculty.ShowInfo();
        WriteLine();
    }
}