using System;
using System.Collections.Generic;
using static System.Console;

namespace Warehouse;

class Product
{
    public string Name { get; }
    public int Quantity { get; }
    public decimal Price { get; }
    public DateOnly ArrivalDate { get; }

    public Product(string name, int quantity, decimal price, DateOnly arrivalDate)
    {
        Name = name;
        Quantity = quantity;
        Price = price;
        ArrivalDate = arrivalDate;
    }
}

class ProductList
{
    private List<Product> products = new List<Product>();

    public void Input()
    {
        Write("Наименование: ");
        string name = ReadLine();

        Write("Количество: ");
        int quantity = int.Parse(ReadLine());

        Write("Цена единицы: ");
        decimal price = decimal.Parse(ReadLine());

        Write("Дата поступления: ");
        DateOnly arrivalDate = DateOnly.Parse(ReadLine());

        products.Add(new Product(name, quantity, price, arrivalDate));
        WriteLine("Товар добавлен");
    }

    public void PrintAll()
    {
        if (products.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Product product in products)
            Print(product);
    }

    public void Sort()
    {
        products.Sort((a, b) => a.Name.CompareTo(b.Name));
    }

    public Product Find(string name)
    {
        return products.Find(product => product.Name == name);
    }

    public void PrintExpensive()
    {
        List<Product> found = products.FindAll(product => product.Quantity * product.Price > 100000);

        if (found.Count == 0)
        {
            WriteLine("Таких товаров нет");
            return;
        }

        foreach (Product product in found)
            Print(product);
    }

    public bool Remove(string name)
    {
        Product product = Find(name);

        if (product != null)
            return products.Remove(product);

        return false;
    }

    private void Print(Product product)
    {
        decimal cost = product.Quantity * product.Price;
        WriteLine($"{product.Name}, {product.Quantity} шт., цена {product.Price} руб., поступление {product.ArrivalDate:dd.MM.yyyy}, стоимость {cost} руб.");
    }
}

class t2
{
    static void Main(string[] args)
    {
        ProductList products = new ProductList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавлять элементы в коллекцию");
            WriteLine("2. Вывод всех элементов");
            WriteLine("3. Сортировать данные");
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
                    products.Input();
                    break;

                case "2":
                    products.PrintAll();
                    break;

                case "3":
                    products.Sort();
                    WriteLine("Данные отсортированы по алфавиту");
                    break;

                case "4":
                    Write("Наименование: ");
                    Product found = products.Find(ReadLine());

                    if (found == null)
                        WriteLine("Товар не найден");
                    else
                    {
                        decimal cost = found.Quantity * found.Price;
                        WriteLine($"{found.Name}, {found.Quantity} шт., цена {found.Price} руб., поступление {found.ArrivalDate:dd.MM.yyyy}, стоимость {cost} руб.");
                    }
                    break;

                case "5":
                    products.PrintExpensive();
                    break;

                case "6":
                    Write("Наименование: ");
                    if (products.Remove(ReadLine()))
                        WriteLine("Элемент удален");
                    else
                        WriteLine("Товар не найден");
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