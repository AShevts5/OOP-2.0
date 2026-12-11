using System;
using static System.Console;

namespace OOP2;

class Client
{
    private string Code;
    private string Surname;
    private string Name;
    private DateOnly RegistrationDate;

    public Client()
    {
        Code = "";
        Surname = "";
        Name = "";
        RegistrationDate = default;
    }

    public Client(string code, string surname, string name, DateOnly registrationDate)
    {
        Code = code;
        Surname = surname;
        Name = name;
        RegistrationDate = registrationDate;
    }

    public void Input()
    {
        Write("Код: ");
        Code = ReadLine();

        Write("Фамилия: ");
        Surname = ReadLine();

        Write("Имя: ");
        Name = ReadLine();

        Write("Дата регистрации: ");
        RegistrationDate = DateOnly.Parse(ReadLine());
    }

    public void Output()
    {
        WriteLine($"Код: {Code}");
        WriteLine($"Фамилия: {Surname}");
        WriteLine($"Имя: {Name}");
        WriteLine($"Дата регистрации: {RegistrationDate:dd.MM.yyyy}");
    }

    public override string ToString()
    {
        return $"{Surname} {Name}";
    }

    public override bool Equals(object? obj)
    {
        if (obj is Client other)
            return Code == other.Code;

        return false;
    }

    public override int GetHashCode()
    {
        return Code.GetHashCode();
    }
}

class t4
{
    static void Main(string[] args)
    {
        var client1 = new Client("C-01", "Шевцова", "Анна", new DateOnly(2025, 1, 10));
        var client2 = new Client("C-01", "Зуев", "Кирилл", new DateOnly(2024, 3, 15));
        var client3 = new Client("C-02", "Асламова", "Марина", new DateOnly(2023, 6, 1));

        WriteLine("Клиент 1:");
        client1.Output();
        WriteLine();

        WriteLine($"Имя, фамилия (ToString): {client1.ToString()}");
        WriteLine($"client1 и client2 (один код): {client1.Equals(client2)}");
        WriteLine($"client1 и client3 (разные коды): {client1.Equals(client3)}");
        WriteLine();

        var client4 = new Client();
        WriteLine("Ввод данных клиента:");
        client4.Input();
        WriteLine();
        WriteLine("Новый клиент:");
        client4.Output();
    }
}