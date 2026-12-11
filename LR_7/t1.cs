using System;
using static System.Console;

namespace Task1;

class Student
{
    public string FullName;
    public string RecordBookNumber;
    public string GroupNumber;

    public Student()
    {
        FullName = "";
        RecordBookNumber = "";
        GroupNumber = "";
    }

    public Student(string fullName, string recordBookNumber, string groupNumber)
    {
        FullName = fullName;
        RecordBookNumber = recordBookNumber;
        GroupNumber = groupNumber;
    }

    public void Input()
    {
        Write("ФИО: ");
        FullName = ReadLine();

        Write("Номер зачетной книжки: ");
        RecordBookNumber = ReadLine();

        Write("Номер группы: ");
        GroupNumber = ReadLine();
    }

    public void Output()
    {
        WriteLine($"ФИО: {FullName}");
        WriteLine($"Номер зачетной книжки: {RecordBookNumber}");
        WriteLine($"Номер группы: {GroupNumber}");
    }

    public override string ToString()
    {
        return FullName;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Student other)
            return RecordBookNumber == other.RecordBookNumber;

        return false;
    }

    public override int GetHashCode()
    {
        return RecordBookNumber.GetHashCode();
    }
}

class t1
{
    static void Main(string[] args)
    {
        var student1 = new Student("Шевцова Анна Владимирровна", "12345", "ПИ-321");
        var student2 = new Student("Жуков Леонид Николаевич", "12345", "ПРИ-321");
        var student3 = new Student("Асламов Денис Сергеевич", "67890", "ИБ-341");

        WriteLine("Студент 1:");
        student1.Output();
        WriteLine();

        WriteLine($"ФИО студента 3 (ToString): {student3}");
        WriteLine();

        WriteLine($"student1 и student2 (один номер зачетки): {student1.Equals(student2)}");
        WriteLine($"student1 и student3 (разные номера): {student1.Equals(student3)}");
        WriteLine();

        var student4 = new Student();
        WriteLine("Ввод данных студента:");
        student4.Input();
        WriteLine();
        WriteLine("Новый студент:");
        student4.Output();
    }
}