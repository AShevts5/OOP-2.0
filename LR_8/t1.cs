using System;
using System.Collections.Generic;
using static System.Console;

namespace Customers;

class Customer
{
    public string FullName { get; }
    public string Address { get; }
    public int Discount { get; }

    public Customer(string fullName, string address, int discount)
    {
        FullName = fullName;
        Address = address;
        Discount = discount;
    }
}

class CustomerList
{
    private List<Customer> customers = new List<Customer>();

    public void Input()
    {
        Write("ФИО: ");
        string fullName = ReadLine();

        Write("Адрес: ");
        string address = ReadLine();

        Write("Скидка, %: ");
        int discount = int.Parse(ReadLine());

        customers.Add(new Customer(fullName, address, discount));
        WriteLine("Покупатель добавлен");
    }

    public void PrintAll()
    {
        if (customers.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Customer customer in customers)
            WriteLine($"{customer.FullName}, {customer.Address}, скидка {customer.Discount} %");
    }

    public void Sort()
    {
        customers.Sort((a, b) => a.FullName.CompareTo(b.FullName));
    }

    public Customer Find(string fullName)
    {
        return customers.Find(customer => customer.FullName == fullName);
    }

    public void PrintWithDiscount()
    {
        List<Customer> found = customers.FindAll(customer => customer.Discount == 5);

        if (found.Count == 0)
        {
            WriteLine("Таких покупателей нет");
            return;
        }

        foreach (Customer customer in found)
            WriteLine($"{customer.FullName}, {customer.Address}, скидка {customer.Discount} %");
    }

    public bool Remove(string fullName)
    {
        Customer customer = Find(fullName);

        if (customer != null)
            return customers.Remove(customer);

        return false;
    }
}

class Program
{
    static void Main(string[] args)
    {
        CustomerList customers = new CustomerList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавлять элементы в коллекцию");
            WriteLine("2. Вывод всех элементов");
            WriteLine("3. Сортировать данные по алфавиту");
            WriteLine("4. Поиск элемента по заданному критерию");
            WriteLine("5. Вывод элементов, удовлетворяющих условию");
            WriteLine("6. Удаление элемента из коллекции");
            WriteLine("0. Выход");
            Write("Выберите действие: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    customers.Input();
                    break;

                case "2":
                    customers.PrintAll();
                    break;

                case "3":
                    customers.Sort();
                    WriteLine("Данные отсортированы по алфавиту");
                    break;

                case "4":
                    Write("ФИО: ");
                    Customer found = customers.Find(ReadLine());

                    if (found == null)
                        WriteLine("Покупатель не найден");
                    else
                        WriteLine($"{found.FullName}, {found.Address}, скидка {found.Discount} %");
                    break;

                case "5":
                    customers.PrintWithDiscount();
                    break;

                case "6":
                    Write("ФИО: ");
                    if (customers.Remove(ReadLine()))
                        WriteLine("Элемент удален");
                    else
                        WriteLine("Покупатель не найден");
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