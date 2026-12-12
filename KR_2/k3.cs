using System;
using System.Collections.Generic;
using static System.Console;

namespace OOP;

class Child
{
    public string Name { get; }
    public int Age { get; }

    public Child(string name, int age)
    {
        Name = name;
        Age = age;
    }
}

class Employee
{
    public string FullName { get; }
    public string Position { get; }
    public decimal Salary { get; }
    public List<Child> Children { get; } = new List<Child>();

    public Employee(string fullName, string position, decimal salary)
    {
        FullName = fullName;
        Position = position;
        Salary = salary;
    }
}

class k3
{
    static List<Employee> employees = new List<Employee>();

    static void Main1(string[] args)
    {
        while (true)
        {
            WriteLine("1. Ввести сотрудника");
            WriteLine("2. Список сотрудников");
            WriteLine("3. Суммарный и средний оклад");
            WriteLine("4. Работник с наибольшим окладом");
            WriteLine("5. Работники с окладом ниже указанной суммы");
            WriteLine("0. Выход");
            Write("Выберите пункт: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    AddEmployee();
                    break;
                case "2":
                    ShowAll();
                    break;
                case "3":
                    ShowTotalAndAverage();
                    break;
                case "4":
                    ShowMaxSalary();
                    break;
                case "5":
                    ShowBelowThreshold();
                    break;
                case "0":
                    return;
                default:
                    WriteLine("Нет такого пункта");
                    break;
            }

            WriteLine();
        }
    }

    static void AddEmployee()
    {
        Write("ФИО: ");
        string fullName = ReadLine();

        Write("Должность: ");
        string position = ReadLine();

        Write("Оклад: ");
        decimal salary = decimal.Parse(ReadLine());

        Write("Количество детей: ");
        int kidsCount = int.Parse(ReadLine());

        Employee employee = new Employee(fullName, position, salary);

        if (kidsCount != 0)
        {
            for (int i = 0; i < kidsCount; i++)
            {
                Write($"Имя ребенка {i + 1}: ");
                string name = ReadLine();

                Write($"Возраст ребенка {i + 1}: ");
                int age = int.Parse(ReadLine());

                employee.Children.Add(new Child(name, age));
            }
        }

        employees.Add(employee);
        WriteLine("Сотрудник добавлен");
    }

    static void ShowAll()
    {
        if (!CheckNotEmpty())
            return;

        PrintTable(employees);
    }

    static void ShowTotalAndAverage()
    {
        if (!CheckNotEmpty())
            return;

        decimal total = 0;
        foreach (Employee employee in employees)
            total += employee.Salary;

        decimal average = total / employees.Count;

        WriteLine($"{"Показатель",-20} | {"Значение",12}");
        WriteLine(new string('-', 35));
        WriteLine($"{"Суммарный оклад",-20} | {total,12:F2}");
        WriteLine($"{"Средний оклад",-20} | {average,12:F2}");
    }

    static void ShowMaxSalary()
    {
        if (!CheckNotEmpty())
            return;

        decimal maxSalary = employees[0].Salary;
        foreach (Employee employee in employees)
        {
            if (employee.Salary > maxSalary)
                maxSalary = employee.Salary;
        }

        List<Employee> richest = new List<Employee>();
        foreach (Employee employee in employees)
        {
            if (employee.Salary == maxSalary)
                richest.Add(employee);
        }

        WriteLine("Работник с наибольшим окладом:");
        PrintTable(richest);
    }

    static void ShowBelowThreshold()
    {
        if (!CheckNotEmpty())
            return;

        Write("Указанная сумма: ");
        decimal threshold = decimal.Parse(ReadLine());

        List<Employee> below = new List<Employee>();
        foreach (Employee employee in employees)
        {
            if (employee.Salary < threshold)
                below.Add(employee);
        }

        WriteLine($"Условие: оклад ниже {threshold:F2}");

        if (below.Count == 0)
        {
            WriteLine("Таких работников нет");
            return;
        }

        PrintTable(below);
    }

    static void PrintTable(List<Employee> list)
    {
        int nameWidth = "ФИО".Length;
        int positionWidth = "Должность".Length;

        foreach (Employee employee in list)
        {
            if (employee.FullName.Length > nameWidth)
                nameWidth = employee.FullName.Length;

            if (employee.Position.Length > positionWidth)
                positionWidth = employee.Position.Length;
        }

        WriteLine($"{Pad("ФИО", nameWidth)} | {Pad("Должность", positionWidth)} | {"Оклад",10} | Дети");
        WriteLine(new string('-', nameWidth + positionWidth + 28));

        foreach (Employee employee in list)
            WriteLine($"{Pad(employee.FullName, nameWidth)} | {Pad(employee.Position, positionWidth)} | {employee.Salary,10:F2} | {ChildrenText(employee)}");
    }

    static string ChildrenText(Employee employee)
    {
        if (employee.Children.Count == 0)
            return "нет";

        string text = "";
        for (int i = 0; i < employee.Children.Count; i++)
        {
            if (i > 0)
                text += ", ";

            text += $"{employee.Children[i].Name} ({employee.Children[i].Age})";
        }

        return text;
    }

    static string Pad(string text, int width)
    {
        return text.PadRight(width);
    }

    static bool CheckNotEmpty()
    {
        if (employees.Count == 0)
        {
            WriteLine("Список пуст");
            return false;
        }

        return true;
    }
}