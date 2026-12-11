using System;
using static System.Console;

namespace Task2;

class BankAccount
{
    public string AccountNumber;
    public string FullName;
    public decimal Balance;

    public BankAccount()
    {
        AccountNumber = "";
        FullName = "";
        Balance = 0;
    }

    public BankAccount(string accountNumber, string fullName, decimal balance)
    {
        AccountNumber = accountNumber;
        FullName = fullName;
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

    public void Input()
    {
        Write("Номер счета: ");
        AccountNumber = ReadLine();

        Write("ФИО клиента: ");
        FullName = ReadLine();

        Write("Баланс: ");
        Balance = decimal.Parse(ReadLine());
    }

    public void Output()
    {
        WriteLine($"Номер счета: {AccountNumber}");
        WriteLine($"ФИО клиента: {FullName}");
        WriteLine($"Баланс: {Balance}");
    }

    public override string ToString()
    {
        return FullName;
    }

    public override bool Equals(object? obj)
    {
        if (obj is BankAccount other)
            return AccountNumber == other.AccountNumber;

        return false;
    }

    public override int GetHashCode()
    {
        return AccountNumber.GetHashCode();
    }
}

class t2
{
    static void Main(string[] args)
    {
        var account1 = new BankAccount("40817810", "Шевцова Анна Владимировна", 50000);
        var account2 = new BankAccount("40817810", "Зуев Кирилл Сергеевич", 10000);
        var account3 = new BankAccount("40702810", "Степачков Даниил Алексеевич", 20000);

        WriteLine("Счет 1:");
        account1.Output();
        WriteLine();

        account1.Deposit(2500);
        account1.Withdraw(1500);
        WriteLine("После зачисления 2500 и списания 1500:");
        account1.Output();
        WriteLine();

        WriteLine($"ФИО (ToString): {account1.ToString()}");
        WriteLine($"account1 и account2 (один номер счета): {account1.Equals(account2)}");
        WriteLine($"account1 и account3 (разные номера): {account1.Equals(account3)}");
        WriteLine();

        var account4 = new BankAccount();
        WriteLine("Ввод данных счета:");
        account4.Input();
        WriteLine();
        WriteLine("Введенный счет:");
        account4.Output();
    }
}