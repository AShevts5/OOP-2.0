using System;
using static System.Console;

class Car
{
    public string Brand { get; init; }
    public string LicensePlate { get; init; }

    public Car(string brand, string licensePlate)
    {
        Brand = brand;
        LicensePlate = licensePlate;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"Марка: {Brand}");
        WriteLine($"Регистрационный знак: {LicensePlate}");
    }
}

class PassengerCar : Car
{
    public string BodyType { get; init; }
    public double MaxSpeed { get; init; }

    public PassengerCar(string brand, string licensePlate,
                        string bodyType, double maxSpeed)
        : base(brand, licensePlate)
    {
        BodyType = bodyType;
        MaxSpeed = maxSpeed;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Тип кузова: {BodyType}");
        WriteLine($"Максимальная скорость: {MaxSpeed} км/ч");
    }
}

class Truck : Car
{
    public double LoadCapacity { get; init; }

    public Truck(string brand, string licensePlate, double loadCapacity)
        : base(brand, licensePlate)
    {
        LoadCapacity = loadCapacity;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Грузоподъемность: {LoadCapacity} тонн");
    }
}

class t1
{
    static void Main(string[] args)
    {
        var pCar = new PassengerCar("Toyota", "А123БВ777", "седан", 200.0);

        WriteLine("Легковой автомобиль:");
        pCar.ShowInfo();
        WriteLine();

        var truck = new Truck("Kamaz", "М456НО123", 10.5);

        WriteLine("Грузовой автомобиль:");
        truck.ShowInfo();
        WriteLine();
    }
}