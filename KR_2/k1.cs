using System;
using System.Collections.Generic;
using static System.Console;

namespace OOP
{
    public class Book
    {
        private string _inventoryNumber;
        private string _title;
        private string _author;
        private int _year;
        private decimal _price;
        private string _genre;

        public string InventoryNumber
        {
            get => _inventoryNumber;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Инвентарный номер не может быть пустым.");
                _inventoryNumber = value.Trim();
            }
        }

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Название не может быть пустым.");
                _title = value.Trim();
            }
        }

        public string Author
        {
            get => _author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Автор не может быть пустым.");
                _author = value.Trim();
            }
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < 1000 || value > DateTime.Now.Year + 1)
                    throw new ArgumentException($"Год должен быть от 1000 до {DateTime.Now.Year + 1}.");
                _year = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Цена не может быть отрицательной.");
                _price = value;
            }
        }

        public string Genre
        {
            get => _genre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Жанр не может быть пустым.");
                _genre = value.Trim();
            }
        }

        public Book(string inventoryNumber, string title, string author,
                    int year, decimal price, string genre)
        {
            InventoryNumber = inventoryNumber;
            Title = title;
            Author = author;
            Year = year;
            Price = price;
            Genre = genre;
        }

        public void Display()
        {
            WriteLine($"[{InventoryNumber}] \"{Title}\" - {Author}");
            WriteLine($"Год: {Year}, Жанр: {Genre}, Цена: {Price:C2}");
        }
    }

    public class Library
    {
        private List<Book> _books;

        public Library()
        {
            _books = new List<Book>();
        }

        // пункт 1 - добавление новой книги
        public void AddBook()
        {
            WriteLine("Инвентарный номер: ");
            string inv = ReadLine();
            WriteLine("Название: ");
            string title = ReadLine();
            WriteLine("Автор: ");
            string author = ReadLine();
            WriteLine("Год издания: ");
            int year = int.Parse(ReadLine());
            WriteLine("Цена: ");
            decimal price = decimal.Parse(ReadLine());
            WriteLine("Жанр: ");
            string genre = ReadLine();

            _books.Add(new Book(inv, title, author, year, price, genre));
            WriteLine("Книга добавлена.");
        }

        // пункт 2 - Просмотр каталога
        public void DisplayCatalog()
        {
            if (_books.Count == 0)
            {
                WriteLine("Каталог пуст.");
                return;
            }
            for (int i = 0; i < _books.Count; i++)
            {
                WriteLine($"{i + 1}.");
                _books[i].Display();
            }
        }

        // пункт 3 - Книги, которые дешевле указанной суммы
        public void FindByPrice()
        {
            WriteLine("Введите максимальную цену: ");
            decimal maxPrice = decimal.Parse(ReadLine());

            bool found = false;
            foreach (Book book in _books)
            {
                if (book.Price < maxPrice)
                {
                    book.Display();
                    found = true;
                }
            }
            if (!found) WriteLine("Книги не найдены.");
        }

        // пункт 4 - Поиск по произвольному критерию
        public void Search()
        {
            WriteLine("1. По автору\n2. По названию\n3. По жанру\n4. По году");
            Write("Критерий: ");
            string choice = ReadLine();
            Write("Значение: ");
            string criteria = ReadLine().ToLower();

            bool found = false;
            foreach (Book book in _books)
            {
                string value = choice switch
                {
                    "1" => book.Author.ToLower(),
                    "2" => book.Title.ToLower(),
                    "3" => book.Genre.ToLower(),
                    "4" => book.Year.ToString(),
                    _ => ""
                };

                if (value.Contains(criteria))
                {
                    book.Display();
                    found = true;
                }
            }
            if (!found) WriteLine("Книги не найдены.");
        }

        // пункт 5 - Расчет стоимости выбранных книг
        public void CalculateTotal()
        {
            Write("Введите номера книг через запятую: ");
            string[] numbers = ReadLine().Split(',');

            decimal total = 0;
            foreach (string numStr in numbers)
            {
                if (int.TryParse(numStr.Trim(), out int index) &&
                    index >= 1 && index <= _books.Count)
                {
                    total += _books[index - 1].Price;
                }
            }
            WriteLine($"Итоговая стоимость: {total:C2}");
        }
    }

    class k1
    {
        static void Main()
        {
            Library library = new Library();
            bool running = true;

            while (running)
            {
                WriteLine("\n1. Добавить новую книгу");
                WriteLine("2. Просмотр каталога");
                WriteLine("3. Книги дешевле указанной суммы");
                WriteLine("4. Поиск по критерию");
                WriteLine("5. Расчет стоимости выбранных книг");
                WriteLine("0. Выход");
                Write("Выберите действие: ");

                string choice = ReadLine();

                switch (choice)
                {
                    case "1": library.AddBook(); break;
                    case "2": library.DisplayCatalog(); break;
                    case "3": library.FindByPrice(); break;
                    case "4": library.Search(); break;
                    case "5": library.CalculateTotal(); break;
                    case "0": running = false; break;
                    default: WriteLine("Неверный выбор."); break;
                }
            }
        }
    }
}