using System;
using static System.Console;

namespace Task6;

class Firm
{
    public string FullName { get; init; }
    public string PersonnelNumber { get; init; }
    public int HoursWorked { get; init; }

    public Firm(string fullName, string personnelNumber, int hoursWorked)
    {
        FullName = fullName;
        PersonnelNumber = personnelNumber;
        HoursWorked = hoursWorked;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"ФИО сотрудника: {FullName}");
        WriteLine($"Табельный номер: {PersonnelNumber}");
        WriteLine($"Отработано часов за месяц: {HoursWorked}");
    }
}

class Firm_1 : Firm
{
    public string Department { get; init; }
    public int Age { get; init; }

    public Firm_1(string fullName, string personnelNumber, int hoursWorked,
                  string department, int age)
        : base(fullName, personnelNumber, hoursWorked)
    {
        Department = department;
        Age = age;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Отдел: {Department}");
        WriteLine($"Возраст: {Age}");
    }
}

class t6
{
    static void Main(string[] args)
    {
        var employee = new Firm(
            "Жуков Леонид Николаевич",
            "46535",
            170);

        WriteLine("Сотрудник:");
        employee.ShowInfo();
        WriteLine();

        var employee1 = new Firm_1(
            "Шевцова Анна Владимировна",
            "53654",
            167,
            "Отдел информационных технологий",
            19);

        WriteLine("Сотрудник (Firm_1):");
        employee1.ShowInfo();
        WriteLine();
    }
}
