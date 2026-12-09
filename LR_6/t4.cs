using System;
using static System.Console;

class BankClient
{
    public string FullName { get; init; }
    public string Address { get; init; }
    public string CardNumber { get; init; }

    public BankClient(string fullName, string address, string cardNumber)
    {
        FullName = fullName;
        Address = address;
        CardNumber = cardNumber;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"ФИО: {FullName}");
        WriteLine($"Адрес: {Address}");
        WriteLine($"Номер кредитной карты: {CardNumber}");
    }
}

class Student : BankClient
{
    public string GroupNumber { get; init; }

    public Student(string fullName, string address, string cardNumber,
                   string groupNumber)
        : base(fullName, address, cardNumber)
    {
        GroupNumber = groupNumber;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Номер группы: {GroupNumber}");
    }
}

class Teacher : BankClient
{
    public string DepartmentName { get; init; }

    public Teacher(string fullName, string address, string cardNumber,
                   string departmentName)
        : base(fullName, address, cardNumber)
    {
        DepartmentName = departmentName;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Наименование кафедры: {DepartmentName}");
    }
}

class t4
{
    static void Main(string[] args)
    {
        var student = new Student(
            "Кудинов Кирилл Андреевич",
            "г. Ростов-на-Дону, ул. Пушкинская, д. 10",
            "4276 1234 5678 9012",
            "ИСТ-321");

        WriteLine("Студент:");
        student.ShowInfo();
        WriteLine();

        var teacher = new Teacher(
            "Дегтярев Сергей Сергеевич",
            "г. Ростов-на-Дону, ул. Большая Садовая, д. 69",
            "5536 9876 5432 1098",
            "Кафедра информационных систем и прикладной информатики");

        WriteLine("Преподаватель:");
        teacher.ShowInfo();
        WriteLine();
    }
}