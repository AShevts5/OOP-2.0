using System;
using static System.Console;

namespace OOP2;

class CreditCard
{
    private string Owner;
    private string Number;
    private string Type;
    private DateOnly ExpirationDate;
    private decimal Balance;

    public CreditCard()
    {
        Owner = "";
        Number = "";
        Type = "";
        ExpirationDate = default;
        Balance = 0;
    }

    public CreditCard(string owner, string number, string type,
                      DateOnly expirationDate, decimal balance)
    {
        Owner = owner;
        Number = number;
        Type = type;
        ExpirationDate = expirationDate;
        Balance = balance;
    }

    public void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        Balance -= amount;
    }

    public void Output()
    {
        WriteLine($"Владелец: {Owner}");
        WriteLine($"Номер: {Number}");
        WriteLine($"Тип: {Type}");
        WriteLine($"Дата действия: {ExpirationDate:dd.MM.yyyy}");
        WriteLine($"Баланс: {Balance}");
    }

    public override string ToString()
    {
        return Owner;
    }

    public override bool Equals(object? obj)
    {
        if (obj is CreditCard other)
            return Number == other.Number;

        return false;
    }

    public override int GetHashCode()
    {
        return Number.GetHashCode();
    }
}

class t6
{
    static void Main(string[] args)
    {
        var card1 = new CreditCard(
            "Серова Мила Евгеньевна",
            "4276 1234 5678 9012",
            "дебетовая",
            new DateOnly(2028, 5, 31),
            100000);

        var card2 = new CreditCard(
            "Шевцова Анна Владимировна",
            "4276 1234 5678 9012",
            "кредитная",
            new DateOnly(2027, 11, 30),
            150000);

        var card3 = new CreditCard(
            "Камалин Игорь Владимирович",
            "5536 9876 5432 1098",
            "дебетовая",
            new DateOnly(2026, 1, 31),
            2000);

        WriteLine("Карта 1:");
        card1.Output();
        WriteLine();

        card1.Deposit(15000);
        card1.Withdraw(1500);
        WriteLine("После зачисления 15000 и списания 1500:");
        card1.Output();
        WriteLine();

        WriteLine($"ToString: {card1.ToString()}");
        WriteLine($"card1 и card2 (один номер): {card1.Equals(card2)}");
        WriteLine($"card1 и card3 (разные номера): {card1.Equals(card3)}");
    }
}