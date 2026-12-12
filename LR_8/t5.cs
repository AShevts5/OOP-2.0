using System;
using System.Collections.Generic;
using static System.Console;

namespace Calls;

class Call
{
    public DateOnly Date { get; }
    public string CityCode { get; }
    public string CityName { get; }
    public int Duration { get; }
    public decimal Tariff { get; }
    public string Phone { get; }

    public Call(DateOnly date, string cityCode, string cityName, int duration, decimal tariff, string phone)
    {
        Date = date;
        CityCode = cityCode;
        CityName = cityName;
        Duration = duration;
        Tariff = tariff;
        Phone = phone;
    }
}

class CallList
{
    private List<Call> calls = new List<Call>();

    public void Input()
    {
        Write("Дата разговора: ");
        DateOnly date = DateOnly.Parse(ReadLine());

        Write("Код города: ");
        string cityCode = ReadLine();

        Write("Название города: ");
        string cityName = ReadLine();

        Write("Время разговора, мин.: ");
        int duration = int.Parse(ReadLine());

        Write("Тариф за минуту: ");
        decimal tariff = decimal.Parse(ReadLine());

        Write("Номер телефона абонента: ");
        string phone = ReadLine();

        calls.Add(new Call(date, cityCode, cityName, duration, tariff, phone));
        WriteLine("Разговор добавлен");
    }

    public void PrintAll()
    {
        if (calls.Count == 0)
        {
            WriteLine("Список пуст");
            return;
        }

        foreach (Call call in calls)
            Print(call);
    }

    public void Sort()
    {
        calls.Sort((a, b) => a.Date.CompareTo(b.Date));
        WriteLine("Сортировка по дате разговора");
    }

    public List<Call> Find(string phone)
    {
        return calls.FindAll(call => call.Phone == phone);
    }

    public void PrintCityTotal(string cityName)
    {
        List<Call> found = calls.FindAll(call => call.CityName == cityName);

        WriteLine($"Условие: город «{cityName}»");

        if (found.Count == 0)
        {
            WriteLine("Разговоров с этим городом нет");
            return;
        }

        int totalDuration = 0;
        decimal totalSum = 0;

        foreach (Call call in found)
        {
            Print(call);
            totalDuration += call.Duration;
            totalSum += call.Duration * call.Tariff;
        }

        WriteLine($"Общее время разговоров: {totalDuration} мин.");
        WriteLine($"Сумма: {totalSum} руб.");
    }

    public int Remove(string phone)
    {
        return calls.RemoveAll(call => call.Phone == phone);
    }

    private void Print(Call call)
    {
        WriteLine($"{call.Date:dd.MM.yyyy}, {call.CityName} (код {call.CityCode}), {call.Duration} мин., тариф {call.Tariff}, тел. {call.Phone}, сумма {call.Duration * call.Tariff} руб.");
    }
}

class t5
{
    static void Main(string[] args)
    {
        CallList calls = new CallList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавить элементы в коллекцию");
            WriteLine("2. Вывод всех элементов");
            WriteLine("3. Сортировать данные (по дате разговора)");
            WriteLine("4. Поиск элемента по по номеру телефона");
            WriteLine("5. Вывод элементов, удовлетворяющих условию (заданный город: общее время и сумма)");
            WriteLine("6. Удаление элемента из коллекции");
            WriteLine("0. Выход");
            Write("Выберите действие: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    calls.Input();
                    break;

                case "2":
                    calls.PrintAll();
                    break;

                case "3":
                    calls.Sort();
                    break;

                case "4":
                    Write("Критерий поиска — номер телефона: ");
                    List<Call> found = calls.Find(ReadLine());

                    if (found.Count == 0)
                        WriteLine("Разговор не найден");
                    else
                    {
                        foreach (Call call in found)
                            WriteLine($"{call.Date:dd.MM.yyyy}, {call.CityName} (код {call.CityCode}), {call.Duration} мин., тариф {call.Tariff}, тел. {call.Phone}, сумма {call.Duration * call.Tariff} руб.");
                    }
                    break;

                case "5":
                    Write("Название города: ");
                    calls.PrintCityTotal(ReadLine());
                    break;

                case "6":
                    Write("Номер телефона удаляемых разговоров: ");
                    int removed = calls.Remove(ReadLine());

                    if (removed > 0)
                        WriteLine($"Удалено разговоров: {removed}");
                    else
                        WriteLine("Разговор не найден");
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