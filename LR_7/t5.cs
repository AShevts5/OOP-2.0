using System;
using static System.Console;

namespace OOP2;

class Car
{
    private string Model;
    private string Type;
    private string IdentificationNumber;
    private int Year;

    public Car()
    {
        Model = "";
        Type = "";
        IdentificationNumber = "";
        Year = 0;
    }

    public Car(string model, string type, string identificationNumber, int year)
    {
        Model = model;
        Type = type;
        IdentificationNumber = identificationNumber;
        Year = year;
    }

    public void Input()
    {
        Write("Модель: ");
        Model = ReadLine();

        Write("Тип: ");
        Type = ReadLine();

        Write("Идентификационный номер: ");
        IdentificationNumber = ReadLine();

        Write("Год выпуска: ");
        Year = int.Parse(ReadLine());
    }

    public void Output()
    {
        WriteLine($"Модель: {Model}");
        WriteLine($"Тип: {Type}");
        WriteLine($"Идентификационный номер: {IdentificationNumber}");
        WriteLine($"Год выпуска: {Year}");
    }

    public override string ToString()
    {
        return $"{Model}, {IdentificationNumber}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is Car other)
            return Type == other.Type;

        return false;
    }

    public override int GetHashCode()
    {
        return Type.GetHashCode();
    }
}

class t5
{
    static void Main(string[] args)
    {
        var car1 = new Car("Toyota Camry", "седан", "XTA210930Y1234567", 2020);
        var car2 = new Car("Hyundai Solaris", "седан", "Z94CB41AAGR323020", 2018);
        var car3 = new Car("Kamaz 65115", "грузовой", "XTC65115051234567", 2019);

        WriteLine("Автомобиль 1:");
        car1.Output();
        WriteLine();

        WriteLine($"ToString: {car1.ToString()}");
        WriteLine($"car1 и car2 (один тип): {car1.Equals(car2)}");
        WriteLine($"car1 и car3 (разные типы): {car1.Equals(car3)}");
        WriteLine();

        var car4 = new Car();
        WriteLine("Ввод данных автомобиля:");
        car4.Input();
        WriteLine();
        WriteLine("Новый автомобиль:");
        car4.Output();
    }
}