using System;
using System.Collections.Generic;
using static System.Console;

namespace OOP2
{
    class Student
    {
        public string FullName { get; }
        public string Group { get; }
        public double AverageGrade { get; }
        public decimal Income { get; }

        public string Surname =>
            FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];

        public Student(string fullName, string group, double averageGrade, decimal income)
        {
            FullName = fullName;
            Group = group;
            AverageGrade = averageGrade;
            Income = income;
        }

        public override string ToString() =>
            $"{FullName}, группа {Group}, балл {AverageGrade}, доход {Income}";
    }

    class StudentCollection
    {
        private readonly List<Student> students = new List<Student>();

        public void Add(Student student) => students.Add(student);

        public void PrintAll()
        {
            foreach (Student student in students)
                WriteLine(student);
        }

        public void Sort()
        {
            students.Sort((a, b) =>
                string.Compare(
                    a.Surname,
                    b.Surname,
                    StringComparison.CurrentCultureIgnoreCase));
        }

        public Student Find(string surname)
        {
            return students.Find(student =>
                student.Surname.Equals(
                    surname,
                    StringComparison.CurrentCultureIgnoreCase));
        }

        public void PrintLowIncome(decimal minimumWage)
        {
            foreach (Student student in students.FindAll(
                         student => student.Income < 2 * minimumWage))
            {
                WriteLine(student.Surname);
            }
        }

        public bool Delete(string surname)
        {
            Student student = Find(surname);
            return student != null && students.Remove(student);
        }
    }

    class t3
    {
        static void Main()
        {
            StudentCollection collection = new StudentCollection();

            while (true)
            {
                WriteLine("\n1 — добавить");
                WriteLine("2 — вывести всех");
                WriteLine("3 — сортировать по фамилии");
                WriteLine("4 — найти студента");
                WriteLine("5 — вывести студентов с низким доходом");
                WriteLine("6 — удалить");
                WriteLine("0 — выход");
                Write("Выбор: ");

                switch (ReadLine())
                {
                    case "1":
                        Write("ФИО: ");
                        string fullName = ReadLine() ?? "";

                        Write("Группа: ");
                        string group = ReadLine() ?? "";

                        Write("Средний балл: ");
                        double averageGrade = double.Parse(ReadLine() ?? "");

                        Write("Доход на члена семьи: ");
                        decimal income = decimal.Parse(ReadLine() ?? "");

                        collection.Add(
                            new Student(fullName, group, averageGrade, income));
                        break;

                    case "2":
                        collection.PrintAll();
                        break;

                    case "3":
                        collection.Sort();
                        collection.PrintAll();
                        break;

                    case "4":
                        Write("Фамилия: ");
                        Student found = collection.Find(ReadLine() ?? "");

                        if (found == null)
                            WriteLine("Студент не найден.");
                        else
                            WriteLine(found);
                        break;

                    case "5":
                        Write("Минимальная зарплата: ");
                        decimal minimumWage = decimal.Parse(ReadLine() ?? "");
                        collection.PrintLowIncome(minimumWage);
                        break;

                    case "6":
                        Write("Фамилия: ");
                        bool deleted = collection.Delete(ReadLine() ?? "");

                        WriteLine(deleted
                            ? "Удалён."
                            : "Студент не найден.");
                        break;

                    case "0":
                        return;
                }
            }
        }
    }
}
