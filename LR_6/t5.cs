using System;
using static System.Console;

namespace Task5;

class Student
{
    public string FullName { get; init; }
    public int Course { get; init; }
    public string GroupNumber { get; init; }

    public Student(string fullName, int course, string groupNumber)
    {
        FullName = fullName;
        Course = course;
        GroupNumber = groupNumber;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"ФИО: {FullName}");
        WriteLine($"Курс: {Course}");
        WriteLine($"Номер группы: {GroupNumber}");
    }
}

class Student_1 : Student
{
    public string SocialWork { get; init; }
    public bool HasScholarship { get; init; }

    public Student_1(string fullName, int course, string groupNumber,
                     string socialWork, bool hasScholarship)
        : base(fullName, course, groupNumber)
    {
        SocialWork = socialWork;
        HasScholarship = hasScholarship;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Общественная работа: {SocialWork}");
        WriteLine($"Наличие стипендии: {(HasScholarship ? "да" : "нет")}");
    }
}

class t5
{
    static void Main(string[] args)
    {
        var student = new Student(
            "Зуев Кирилл Сергеевич",
            2,
            "ИСТ-321");

        WriteLine("Студент:");
        student.ShowInfo();
        WriteLine();

        var student1 = new Student_1(
            "Шевцова Анна Владимировна",
            2,
            "ПИ-321",
            "ох большая",
            true);

        WriteLine("Студент (Student_1):");
        student1.ShowInfo();
        WriteLine();
    }
}