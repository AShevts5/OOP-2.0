using System;
using static System.Console;

namespace Task10;

class Team
{
    public string FullName { get; init; }
    public int PlayerNumber { get; init; }

    public Team(string fullName, int playerNumber)
    {
        FullName = fullName;
        PlayerNumber = playerNumber;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"ФИО игрока: {FullName}");
        WriteLine($"Игровой номер: {PlayerNumber}");
    }
}

class Team_1 : Team
{
    public int Age { get; init; }
    public int Height { get; init; }
    public double Weight { get; init; }

    public Team_1(string fullName, int playerNumber,
                  int age, int height, double weight)
        : base(fullName, playerNumber)
    {
        Age = age;
        Height = height;
        Weight = weight;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Возраст: {Age}");
        WriteLine($"Рост: {Height} см");
        WriteLine($"Вес: {Weight} кг");
    }
}

class t10
{
    static void Main(string[] args)
    {
        var player = new Team(
            "Шевцова Анна Владимировна",
            7);

        WriteLine("Игрок:");
        player.ShowInfo();
        WriteLine();

        var player1 = new Team_1(
            "Жуков Леонид Андреевич",
            10,
            21,
            172,
            68);

        WriteLine("Игрок (Team_1):");
        player1.ShowInfo();
        WriteLine();
    }
}