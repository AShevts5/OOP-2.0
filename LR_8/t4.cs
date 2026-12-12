using System;
using System.Collections.Generic;
using static System.Console;

namespace BusStation;

class Trip
{
    public string Number { get; }
    public string BusType { get; }
    public string Destination { get; }
    public TimeOnly Departure { get; }
    public TimeOnly Arrival { get; }

    public Trip(string number, string busType, string destination, TimeOnly departure, TimeOnly arrival)
    {
        Number = number;
        BusType = busType;
        Destination = destination;
        Departure = departure;
        Arrival = arrival;
    }
}

class TripList
{
    private List<Trip> trips = new List<Trip>();

    public void Input()
    {
        Write("Номер рейса: ");
        string number = ReadLine();

        Write("Тип автобуса: ");
        string busType = ReadLine();

        Write("Пункт назначения: ");
        string destination = ReadLine();

        Write("Время отправления (чч:мм): ");
        TimeOnly departure = TimeOnly.Parse(ReadLine());

        Write("Время прибытия (чч:мм): ");
        TimeOnly arrival = TimeOnly.Parse(ReadLine());

        trips.Add(new Trip(number, busType, destination, departure, arrival));
        WriteLine("Рейс добавлен");
    }

    public void PrintAll()
    {
        if (trips.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Trip trip in trips)
            Print(trip);
    }

    public void Sort()
    {
        trips.Sort((a, b) => a.Departure.CompareTo(b.Departure));
        WriteLine("Сортировка по времени отправления");
    }

    public Trip Find(string number)
    {
        return trips.Find(trip => trip.Number == number);
    }

    public void PrintArrivingBefore(TimeOnly time)
    {
        List<Trip> found = trips.FindAll(trip => trip.Arrival < time);

        WriteLine($"Условие: время прибытия раньше {time:HH:mm}");

        if (found.Count == 0)
        {
            WriteLine("Таких рейсов нет");
            return;
        }

        foreach (Trip trip in found)
            Print(trip);
    }

    public bool Remove(string number)
    {
        Trip trip = Find(number);

        if (trip != null)
            return trips.Remove(trip);

        return false;
    }

    private void Print(Trip trip)
    {
        WriteLine($"Рейс {trip.Number}, {trip.BusType}, {trip.Destination}, отправление {trip.Departure:HH:mm}, прибытие {trip.Arrival:HH:mm}");
    }
}

class t4
{
    static void Main(string[] args)
    {
        TripList trips = new TripList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавить элементы в коллекцию");
            WriteLine("2. Вывод всех элементов");
            WriteLine("3. Сортировать данные (по времени отправления)");
            WriteLine("4. Поиск элемента по по номеру рейса");
            WriteLine("5. Вывод элементов, удовлетворяющих условию (прибытие раньше заданного времени)");
            WriteLine("6. Удаление элемента из коллекции");
            WriteLine("0. Выход");
            Write("Выберите действие: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    trips.Input();
                    break;

                case "2":
                    trips.PrintAll();
                    break;

                case "3":
                    trips.Sort();
                    break;

                case "4":
                    Write("Критерий поиска — номер рейса: ");
                    Trip found = trips.Find(ReadLine());

                    if (found == null)
                        WriteLine("Рейс не найден");
                    else
                        WriteLine($"Рейс {found.Number}, {found.BusType}, {found.Destination}, отправление {found.Departure:HH:mm}, прибытие {found.Arrival:HH:mm}");
                    break;

                case "5":
                    Write("Заданное время (чч:мм): ");
                    TimeOnly time = TimeOnly.Parse(ReadLine());
                    trips.PrintArrivingBefore(time);
                    break;

                case "6":
                    Write("Номер удаляемого рейса: ");
                    if (trips.Remove(ReadLine()))
                        WriteLine("Элемент удален");
                    else
                        WriteLine("Рейс не найден");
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