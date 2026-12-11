using System;
using static System.Console;

namespace Task8;

class Student
{
    public string FullName { get; init; }
    public string GroupNumber { get; init; }
    public int FamilyMembers { get; init; }
    public decimal AverageIncome { get; init; }

    public Student(string fullName, string groupNumber,
                   int familyMembers, decimal averageIncome)
    {
        FullName = fullName;
        GroupNumber = groupNumber;
        FamilyMembers = familyMembers;
        AverageIncome = averageIncome;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"ФИО студента: {FullName}");
        WriteLine($"Номер группы: {GroupNumber}");
        WriteLine($"Количество членов семьи: {FamilyMembers}");
        WriteLine($"Средний доход на одного члена семьи: {AverageIncome}");
    }
}

class Student_1 : Student
{
    public string SocialLoadType { get; init; }

    public Student_1(string fullName, string groupNumber,
                     int familyMembers, decimal averageIncome,
                     string socialLoadType)
        : base(fullName, groupNumber, familyMembers, averageIncome)
    {
        SocialLoadType = socialLoadType;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Вид общественной нагрузки: {SocialLoadType}");
    }
}

class t8
{
    static void Main(string[] args)
    {
        var student = new Student(
            "Зуев Кирилл Сергеевич",
            "ИСТ-321",
            4,
            35000m);

        WriteLine("Студент:");
        student.ShowInfo();
        WriteLine();

        var student1 = new Student_1(
            "Шевцова Анна Владимировна",
            "ПИ-321",
            3,
            42000m,
            "староста группы");

        WriteLine("Студент (Student_1):");
        student1.ShowInfo();
        WriteLine();
    }
}