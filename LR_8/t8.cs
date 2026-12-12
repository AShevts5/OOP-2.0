using System;
using System.Collections.Generic;
using static System.Console;

namespace Library;

class Book
{
    public string RegistrationNumber { get; }
    public string Author { get; }
    public string Title { get; }
    public int Year { get; }
    public string Publisher { get; }
    public int Pages { get; }

    public Book(string registrationNumber, string author, string title, int year, string publisher, int pages)
    {
        RegistrationNumber = registrationNumber;
        Author = author;
        Title = title;
        Year = year;
        Publisher = publisher;
        Pages = pages;
    }
}

class BookList
{
    private List<Book> books = new List<Book>();

    public void Input()
    {
        Write("Регистрационный номер: ");
        string registrationNumber = ReadLine();

        Write("Автор: ");
        string author = ReadLine();

        Write("Название: ");
        string title = ReadLine();

        Write("Год издания: ");
        int year = int.Parse(ReadLine());

        Write("Издательство: ");
        string publisher = ReadLine();

        Write("Количество страниц: ");
        int pages = int.Parse(ReadLine());

        books.Add(new Book(registrationNumber, author, title, year, publisher, pages));
        WriteLine("Книга добавлена");
    }

    public void PrintAll()
    {
        if (books.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Book book in books)
            Print(book);
    }

    public void Sort()
    {
        books.Sort((a, b) => a.Year.CompareTo(b.Year));
        WriteLine("Сортировка по году издания");
    }

    public Book Find(string registrationNumber)
    {
        return books.Find(book => book.RegistrationNumber == registrationNumber);
    }

    public void PrintAfterYear(int year)
    {
        List<Book> found = books.FindAll(book => book.Year > year);

        WriteLine($"Условие: год издания позже {year}. ");

        if (found.Count == 0)
        {
            WriteLine("Таких книг нет");
            return;
        }

        foreach (Book book in found)
            WriteLine($"{book.Author.Split(' ')[0]}, «{book.Title}», {book.Year}");
    }

    public bool Remove(string registrationNumber)
    {
        Book book = Find(registrationNumber);

        if (book != null)
            return books.Remove(book);

        return false;
    }

    private void Print(Book book)
    {
        WriteLine($"№ {book.RegistrationNumber}, {book.Author}, «{book.Title}», {book.Year}, {book.Publisher}, {book.Pages} с.");
    }
}

class t8
{
    static void Main(string[] args)
    {
        BookList books = new BookList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавить элементы в коллекцию");
            WriteLine("2. Вывод всех элементов");
            WriteLine("3. Сортировать данные (по году издания)");
            WriteLine("4. Поиск элемента по регистрационному номеру");
            WriteLine("5. Вывод элементов, удовлетворяющих условию (изданы после заданного года)");
            WriteLine("6. Удаление элемента из коллекции");
            WriteLine("0. Выход");
            Write("Выберите действие: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    books.Input();
                    break;

                case "2":
                    books.PrintAll();
                    break;

                case "3":
                    books.Sort();
                    break;

                case "4":
                    Write("Критерий поиска — регистрационный номер: ");
                    Book found = books.Find(ReadLine());

                    if (found == null)
                        WriteLine("Книга не найдена");
                    else
                        WriteLine($"№ {found.RegistrationNumber}, {found.Author}, «{found.Title}», {found.Year}, {found.Publisher}, {found.Pages} с.");
                    break;

                case "5":
                    Write("Заданный год: ");
                    int year = int.Parse(ReadLine());
                    books.PrintAfterYear(year);
                    break;

                case "6":
                    Write("Регистрационный номер удаляемой книги: ");
                    if (books.Remove(ReadLine()))
                        WriteLine("Элемент удален");
                    else
                        WriteLine("Книга не найдена");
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