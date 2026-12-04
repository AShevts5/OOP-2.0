using System;
using System.Collections.Generic;
using static System.Console;

namespace OOP
{
    public class Child
    {
        public required string Name { get; init; }
        public required int Age { get; init; }
    }

    public class Employee
    {
        public required string FullName { get; init; }
        public required string Position { get; init; }
        public decimal Salary { get; set; }
        public List<Child> Children { get; init; } = new();

        public void DisplayTable()
        {
            Write($"{FullName,-25} {Position,-20} {Salary,10:C2}");
            if (Children.Count > 0)
            {
                Write($" | Дети: ");
                foreach (var child in Children)
                    Write($"{child.Name}({child.Age}) ");
            }
            WriteLine();
        }
    }

    class k3
    {
        static void Main()
        {
            Write("Количество сотрудников: ");
            int count = int.Parse(ReadLine());
            var employees = new List<Employee>();

            for (int i = 0; i < count; i++)
            {
                WriteLine($"\nСотрудник {i + 1}:");
                Write("ФИО: ");
                string fio = ReadLine();
                Write("Должность: ");
                string pos = ReadLine();
                Write("Оклад: ");
                decimal salary = decimal.Parse(ReadLine());
                Write("Количество детей: ");
                int kidsCount = int.Parse(ReadLine());

                var emp = new Employee
                {
                    FullName = fio,
                    Position = pos,
                    Salary = salary
                };

                // Пункт 5: если детей > 0, ввести имя и возраст каждого
                for (int j = 0; j < kidsCount; j++)
                {
                    Write($"Имя ребёнка {j + 1}: ");
                    string name = ReadLine();
                    Write($"Возраст ребёнка {j + 1}: ");
                    int age = int.Parse(ReadLine());
                    emp.Children.Add(new Child { Name = name, Age = age });
                }

                employees.Add(emp);
            }


            WriteLine("\n=== Список сотрудников ===");
            WriteLine($"{"ФИО",-25} {"Должность",-20} {"Оклад",10: C2}");
            foreach (var e in employees)
                e.DisplayTable();

            // 2) Суммарный и средний оклад
            decimal total = 0;
            foreach (var e in employees) total += e.Salary;
            decimal avg = total / employees.Count;
            WriteLine($"\nСуммарный оклад: {total:C2}");
            WriteLine($"Средний оклад: {avg:C2}");

            // 3) Работник с наибольшим окладом
            Employee maxEmp = employees[0];
            foreach (var e in employees)
                if (e.Salary > maxEmp.Salary) maxEmp = e;
            WriteLine($"\nНаибольший оклад: {maxEmp.FullName} — {maxEmp.Salary:C2}");

            // 4) Работники с окладом ниже указанной суммы
            Write("\nВведите пороговую сумму: ");
            decimal threshold = decimal.Parse(ReadLine());
            WriteLine($"\nСотрудники с окладом ниже {threshold:C2}:");
            foreach (var e in employees)
                if (e.Salary < threshold)
                    WriteLine($"{e.FullName} - {e.Salary:C2}");
                else {
                    Write("Таковых сотрудников нет");
                }
        }
    }
}