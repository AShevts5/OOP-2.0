using System;
using static System.Console;

namespace Task9;

class Bas
{
    public string RouteNumber { get; init; }
    public string BusType { get; init; }
    public string TicketBenefit { get; init; }

    public Bas(string routeNumber, string busType, string ticketBenefit)
    {
        RouteNumber = routeNumber;
        BusType = busType;
        TicketBenefit = ticketBenefit;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"Номер рейса: {RouteNumber}");
        WriteLine($"Тип автобуса: {BusType}");
        WriteLine($"Льгота при покупке билета: {TicketBenefit}");
    }
}

class Bas_1 : Bas
{
    public TimeOnly DepartureTime { get; init; }

    public Bas_1(string routeNumber, string busType, string ticketBenefit,
                 TimeOnly departureTime)
        : base(routeNumber, busType, ticketBenefit)
    {
        DepartureTime = departureTime;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Время отправления: {DepartureTime:HH:mm}");
    }
}

class t9
{
    static void Main(string[] args)
    {
        var bus = new Bas(
            "65",
            "городской",
            "студенческая");

        WriteLine("Автобус:");
        bus.ShowInfo();
        WriteLine();

        var express = new Bas_1(
            "105",
            "экспресс",
            "нет",
            new TimeOnly(8, 30));

        WriteLine("Автобус-экспресс (Bas_1):");
        express.ShowInfo();
        WriteLine();
    }
}