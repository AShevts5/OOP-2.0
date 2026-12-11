using System;
using static System.Console;

namespace Task7;

class Abitur
{
    public string FullName { get; init; }
    public string Address { get; init; }
    public int Score { get; init; }

    public Abitur(string fullName, string address, int score)
    {
        FullName = fullName;
        Address = address;
        Score = score;
    }

    public virtual void ShowInfo()
    {
        WriteLine($"ФИО: {FullName}");
        WriteLine($"Адрес: {Address}");
        WriteLine($"Балл: {Score}");
    }
}

class Abitur_1 : Abitur
{
    public string MedalType { get; init; }
    public int OlympiadPlace { get; init; }

    public Abitur_1(string fullName, string address, int score,
                    string medalType, int olympiadPlace)
        : base(fullName, address, score)
    {
        MedalType = medalType;
        OlympiadPlace = olympiadPlace;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        WriteLine($"Тип медали: {MedalType}");
        WriteLine($"Призовое место на Всероссийской олимпиаде: {OlympiadPlace}");
    }
}

class t7
{
    static void Main(string[] args)
    {
        var applicant = new Abitur(
            "Кудинов Кирилл Андреевич",
            "г. Ростов-на-Дону, ул. Пушкинская, д. 10",
            245);

        WriteLine("Абитуриент:");
        applicant.ShowInfo();
        WriteLine();

        var applicant1 = new Abitur_1(
            "Шевцова Анна Владимировна",
            "г. Ростов-на-Дону, ул. Большая Садовая, д. 69",
            278,
            "золотая",
            2);

        WriteLine("Абитуриент (Abitur_1):");
        applicant1.ShowInfo();
        WriteLine();
    }
}