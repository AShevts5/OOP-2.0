using System;
using System.Collections.Generic;
using static System.Console;

namespace OOP;

class Schedule
{
    public string DayOfWeek { get; }
    public int PairsCount { get; }
    public TimeSpan StartTime { get; }
    public TimeSpan EndTime { get; }
    public string Subject { get; }
    public string TeacherLastName { get; }

    public Schedule(string dayOfWeek, int pairsCount, TimeSpan startTime, TimeSpan endTime,
                    string subject, string teacherLastName)
    {
        DayOfWeek = dayOfWeek;
        PairsCount = pairsCount;
        StartTime = startTime;
        EndTime = endTime;
        Subject = subject;
        TeacherLastName = teacherLastName;
    }

    public void Display()
    {
        WriteLine($"{DayOfWeek} | пар в день: {PairsCount} | {StartTime:hh\\:mm}-{EndTime:hh\\:mm} | {Subject} | {TeacherLastName}");
    }
}

class ScheduleList
{
    private readonly string[] informaticsSubjects =
    {
        "информатика",
        "программирование",
        "базы данных",
        "проектирование баз данных",
        "информационные системы",
        "информационные технологии",
        "компьютерные сети",
        "операционные системы",
        "веб-программирование",
        "алгоритмы и структуры данных"
    };

    private List<Schedule> items = new List<Schedule>();

    public void Input()
    {
        Write("День недели: ");
        string dayOfWeek = ReadLine();

        Write("Количество пар в этот день: ");
        int pairsCount = int.Parse(ReadLine());

        Write("Время начала (чч:мм): ");
        TimeSpan startTime = TimeSpan.Parse(ReadLine());

        Write("Время конца (чч:мм): ");
        TimeSpan endTime = TimeSpan.Parse(ReadLine());

        Write("Название предмета: ");
        string subject = ReadLine();

        Write("Фамилия преподавателя: ");
        string teacherLastName = ReadLine();

        items.Add(new Schedule(dayOfWeek, pairsCount, startTime, endTime, subject, teacherLastName));
        WriteLine("Занятие добавлено");
    }

    public void PrintAll()
    {
        if (items.Count == 0)
        {
            WriteLine("Расписание пусто");
            return;
        }

        foreach (Schedule item in items)
            item.Display();
    }

    public void PrintInformatics()
    {
        List<Schedule> found = items.FindAll(item => IsInformatics(item.Subject));

        WriteLine("Предметная область «Информатика»");

        if (found.Count == 0)
        {
            WriteLine("Таких занятий нет");
            return;
        }

        foreach (Schedule item in found)
            item.Display();
    }

    private bool IsInformatics(string subject)
    {
        foreach (string areaSubject in informaticsSubjects)
        {
            if (subject.Contains(areaSubject, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}

class k2
{
    static void Main1(string[] args)
    {
        ScheduleList schedule = new ScheduleList();
        bool running = true;

        while (running)
        {
            WriteLine("1. Добавить занятие");
            WriteLine("2. Вывести все занятия");
            WriteLine("3. Вывести занятия по предметной области «Информатика»");
            WriteLine("0. Выход");
            Write("Выберите действие: ");

            string choice = ReadLine();
            WriteLine();

            switch (choice)
            {
                case "1":
                    schedule.Input();
                    break;

                case "2":
                    schedule.PrintAll();
                    break;

                case "3":
                    schedule.PrintInformatics();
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