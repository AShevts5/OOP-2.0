using System;
using System.Collections.Generic;
using static System.Console;

namespace Athletes;

class Athlete
{
    public string Country { get; }
    public string Team { get; }
    public string FullName { get; }
    public int PlayerNumber { get; }
    public int Age { get; }
    public int Height { get; }
    public double Weight { get; }

    public Athlete(string country, string team, string fullName, int playerNumber, int age, int height, double weight)
    {
        Country = country;
        Team = team;
        FullName = fullName;
        PlayerNumber = playerNumber;
        Age = age;
        Height = height;
        Weight = weight;
    }
}

class AthleteList
{
    private List<Athlete> athletes = new List<Athlete>();

    public void Input()
    {
        Write("Страна: ");
        string country = ReadLine();

        Write("Команда: ");
        string team = ReadLine();

        Write("ФИО игрока: ");
        string fullName = ReadLine();

        Write("Игровой номер: ");
        int playerNumber = int.Parse(ReadLine());

        Write("Возраст: ");
        int age = int.Parse(ReadLine());

        Write("Рост, см: ");
        int height = int.Parse(ReadLine());

        Write("Вес, кг: ");
        double weight = double.Parse(ReadLine());

        athletes.Add(new Athlete(country, team, fullName, playerNumber, age, height, weight));
        WriteLine("Спортсмен добавлен");
    }

    public void PrintAll()
    {
        if (athletes.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Athlete athlete in athletes)
            Print(athlete);
    }

    public void Sort()
    {
        athletes.Sort((a, b) => a.FullName.CompareTo(b.FullName));
        WriteLine("Сортировка по ФИО");
    }

    public Athlete Find(string fullName)
    {
        return athletes.Find(athlete => athlete.FullName == fullName);
    }

    public void PrintOlderThan20()
    {
        List<Athlete> found = athletes.FindAll(athlete => athlete.Age > 20);

        WriteLine("Условие: возраст спорсмена больше 20 лет.");

        if (found.Count == 0)
        {
            WriteLine("Таких спортсменов нет");
            return;
        }

        foreach (Athlete athlete in found)
            WriteLine(athlete.FullName.Split(' ')[0]);
    }

    public bool Remove(string fullName)
    {
        Athlete athlete = Find(fullName);

        if (athlete != null)
            return athletes.Remove(athlete);

        return false;
    }

    private void Print(Athlete athlete)
    {
        WriteLine($"{athlete.FullName}, {athlete.Country}, {athlete.Team}, № {athlete.PlayerNumber}, {athlete.Age} лет, {athlete.Height} см, {athlete.Weight} кг");
    }
}

class t7
{
    static void Main(string[] args)
    {
        AthleteList athletes = new AthleteList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавить элементы в коллекцию");
            WriteLine("2. Вывод всех элементов");
            WriteLine("3. Сортировать данные (по ФИО)");
            WriteLine("4. Поиск элемента по по ФИО");
            WriteLine("5. Вывод элементов, удовлетворяющих условию (возраст больше 20 лет)");
            WriteLine("6. Удаление элемента из коллекции");
            WriteLine("0. Выход");
            Write("Выберите действие: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    athletes.Input();
                    break;

                case "2":
                    athletes.PrintAll();
                    break;

                case "3":
                    athletes.Sort();
                    break;

                case "4":
                    Write("Критерий поиска — ФИО: ");
                    Athlete found = athletes.Find(ReadLine());

                    if (found == null)
                        WriteLine("Спортсмен не найден");
                    else
                        WriteLine($"{found.FullName}, {found.Country}, {found.Team}, № {found.PlayerNumber}, {found.Age} лет, {found.Height} см, {found.Weight} кг");
                    break;

                case "5":
                    athletes.PrintOlderThan20();
                    break;

                case "6":
                    Write("ФИО удаляемого спортсмена: ");
                    if (athletes.Remove(ReadLine()))
                        WriteLine("Элемент удален");
                    else
                        WriteLine("Спортсмен не найден");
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