using System;
using static System.Console;

namespace OOP
{
    public class ScheduleItem
    {
        public required string DayOfWeek { get; init; }
        public required int PairNumber { get; init; }
        public required TimeSpan StartTime { get; init; }
        public required TimeSpan EndTime { get; init; }
        public required string Subject { get; init; }
        public required string TeacherLastName { get; init; }

        public void Display()
        {
            WriteLine($"{DayOfWeek} | Пара {PairNumber} | {StartTime:hh\\:mm}-{EndTime:hh\\:mm} | {Subject} | {TeacherLastName}");
        }
    }

    class k2
    {
        static void Main()
        {
            var schedule = new[]
            {
                new ScheduleItem
                {
                    DayOfWeek = "Понедельник",
                    PairNumber = 1,
                    StartTime = new TimeSpan(8, 30, 0),
                    EndTime = new TimeSpan(10, 5, 0),
                    Subject = "Информатика",
                    TeacherLastName = "Веретенникова"
                },
                new ScheduleItem
                {
                    DayOfWeek = "Понедельник",
                    PairNumber = 2,
                    StartTime = new TimeSpan(10, 15, 0),
                    EndTime = new TimeSpan(11, 50, 0),
                    Subject = "Математика",
                    TeacherLastName = "Лукьянова"
                },
                new ScheduleItem
                {
                    DayOfWeek = "Вторник",
                    PairNumber = 1,
                    StartTime = new TimeSpan(8, 30, 0),
                    EndTime = new TimeSpan(10, 5, 0),
                    Subject = "Информатика",
                    TeacherLastName = "Серов"
                },
                new ScheduleItem
                {
                    DayOfWeek = "Среда",
                    PairNumber = 3,
                    StartTime = new TimeSpan(12, 0, 0),
                    EndTime = new TimeSpan(13, 35, 0),
                    Subject = "Физика",
                    TeacherLastName = "Шейдаков"
                }
            };

            WriteLine("Занятия по предметной области «Информатика»:");
            foreach (var item in schedule)
            {
                if (item.Subject.Equals("Информатика", StringComparison.OrdinalIgnoreCase))
                    item.Display();
            }
        }
    }
}