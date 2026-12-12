using System;
using System.Collections.Generic;
using static System.Console;

namespace Employees;

class Employee
{
    public string FullName { get; }
    public string PersonnelNumber { get; }
    public int Hours { get; }
    public decimal HourlyRate { get; }

    public Employee(string fullName, string personnelNumber, int hours, decimal hourlyRate)
    {
        FullName = fullName;
        PersonnelNumber = personnelNumber;
        Hours = hours;
        HourlyRate = hourlyRate;
    }
}

class EmployeeList
{
    private List<Employee> employees = new List<Employee>();

    public void Input()
    {
        Write("ФИО: ");
        string fullName = ReadLine();

        Write("Табельный номер: ");
        string personnelNumber = ReadLine();

        Write("Количество отработанных часов: ");
        int hours = int.Parse(ReadLine());

        Write("Почасовой тариф: ");
        decimal hourlyRate = decimal.Parse(ReadLine());

        employees.Add(new Employee(fullName, personnelNumber, hours, hourlyRate));
        WriteLine("Сотрудник добавлен");
    }

    public void PrintAll()
    {
        if (employees.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Employee employee in employees)
            Print(employee);
    }

    public void Sort()
    {
        employees.Sort((a, b) => a.FullName.CompareTo(b.FullName));
        WriteLine("Сортировка по ФИО");
    }

    public Employee Find(string personnelNumber)
    {
        return employees.Find(employee => employee.PersonnelNumber == personnelNumber);
    }

    public void PrintSalaries()
    {
        WriteLine("Условие: заработная плата каждого сотрудника");

        if (employees.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Employee employee in employees)
            WriteLine($"{employee.FullName}: {employee.Hours * employee.HourlyRate} руб.");
    }

    public bool Remove(string personnelNumber)
    {
        Employee employee = Find(personnelNumber);

        if (employee != null)
            return employees.Remove(employee);

        return false;
    }

    private void Print(Employee employee)
    {
        WriteLine($"{employee.FullName}, таб. № {employee.PersonnelNumber}, {employee.Hours} ч., тариф {employee.HourlyRate} руб.");
    }
}

class t6
{
    static void Main(string[] args)
    {
        EmployeeList employees = new EmployeeList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавить элементы в коллекцию");
            WriteLine("2. Вывод всех элементов");
            WriteLine("3. Сортировать данные (по ФИО)");
            WriteLine("4. Поиск элемента по по табельному номеру");
            WriteLine("5. Вывод элементов, удовлетворяющих условию (заработная плата каждого сотрудника)");
            WriteLine("6. Удаление элемента из коллекции");
            WriteLine("0. Выход");
            Write("Выберите действие: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    employees.Input();
                    break;

                case "2":
                    employees.PrintAll();
                    break;

                case "3":
                    employees.Sort();
                    break;

                case "4":
                    Write("Критерий поиска — табельный номер: ");
                    Employee found = employees.Find(ReadLine());

                    if (found == null)
                        WriteLine("Сотрудник не найден");
                    else
                        WriteLine($"{found.FullName}, таб. № {found.PersonnelNumber}, {found.Hours} ч., тариф {found.HourlyRate} руб.");
                    break;

                case "5":
                    employees.PrintSalaries();
                    break;

                case "6":
                    Write("Табельный номер удаляемого сотрудника: ");
                    if (employees.Remove(ReadLine()))
                        WriteLine("Элемент удален");
                    else
                        WriteLine("Сотрудник не найден");
                    break;

                case "0":
                    running = false;
                    break;

                default:
                    WriteLine("Нет такого пункта");
                    break;
            }

            WriteLine();
        }
    }
}