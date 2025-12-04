using System;
using System.Collections.Generic;

class Program
{
    struct Book
    {
        public string Title;
        public string Author;
        public double Price;
        public int Quantity;

        public Book(string title, string author, double price, int quantity)
        {
            Title = title;
            Author = author;
            Price = price;
            Quantity = quantity;
        }
    }

    static List<Book> books = new List<Book>();
    static string correctLogin = "admin";
    static string correctPassword = "12345";

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (!Login())
            return;

        // Стартові книги
        books.Add(new Book("Метро 2033", "Дмитро Глуховський", 350, 10));
        books.Add(new Book("Відьмак", "Анджей Сапковський", 420, 8));
        books.Add(new Book("100 градусів по Фаренгейту", "Рей Бредбері", 280, 15));
        books.Add(new Book("Війна і мир", "Лев Толстой", 500, 5));
        books.Add(new Book("Гаррі Поттер", "Джоан Роулінг", 400, 12));

        ShowIntro();

        while (true)
        {
            MainMenu();
        }
    }

    static bool Login()
    {
        int attempts = 3;
        do
        {
            Console.Clear();
            Console.WriteLine($"Залишилось спроб: {attempts}");
            Console.Write("Логін: ");
            string login = Console.ReadLine();
            Console.Write("Пароль: ");
            string pass = Console.ReadLine();

            if (login == correctLogin && pass == correctPassword)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Вхід успішний!");
                Console.ResetColor();
                Console.ReadKey();
                return true;
            }
            else
            {
                attempts--;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Невірно! Спробуйте ще раз.");
                Console.ResetColor();
                Console.ReadKey();
            }
        } while (attempts > 0);

        Console.WriteLine("Доступ заборонено!");
        Console.ReadKey();
        return false;
    }

    static void ShowIntro()
    {
        Console.ForegroundColor = ConsoleColor.DarkMagenta;
        Console.WriteLine("===========================================");
        Console.WriteLine("====== Ласкаво просимо до Book Store ======");
        Console.WriteLine("===========================================");
        Console.ResetColor();
    }

    static void MainMenu()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nГоловне меню:");
        Console.WriteLine("1. Книги");
        Console.WriteLine("2. Клієнти (у розробці)");
        Console.WriteLine("3. Замовлення");
        Console.WriteLine("4. Пошук книги");
        Console.WriteLine("5. Статистика");
        Console.WriteLine("6. Вихід");
        Console.ResetColor();

        double choice = GetNumber("Виберіть пункт меню: ");

        switch (choice)
        {
            case 1: BooksMenu(); break;
            case 2: Console.WriteLine("Клієнти — у розробці..."); Console.ReadKey(); break;
            case 3: OrderMenu(); break;
            case 4: SearchBook(); break;
            case 5: ShowStatistics(); break;
            case 6: Environment.Exit(0); break;
            default:
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Неправильний вибір!");
                Console.ResetColor();
                Console.ReadKey();
                break;
        }
    }

    static void BooksMenu()
    {
        while (true)
        {
            Console.Clear();
Console.WriteLine("========= МЕНЮ КНИГ =========");
            Console.WriteLine("1. Додати книгу");
            Console.WriteLine("2. Додати багато книг");
            Console.WriteLine("3. Переглянути (таблиця)");
            Console.WriteLine("4. Сортування");
            Console.WriteLine("5. Видалити книгу");
            Console.WriteLine("6. Повернутись");
            Console.WriteLine("-----------------------------");

            double ch = GetNumber("Виберіть: ");

            if (ch == 1) AddBook();
            else if (ch == 2) AddMultipleBooks();
            else if (ch == 3) ShowAllBooksTable();
            else if (ch == 4) SortMenu();
            else if (ch == 5) DeleteBook();
            else if (ch == 6) return;
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Невірний пункт!");
                Console.ResetColor();
                Console.ReadKey();
            }
        }
    }

    static void AddBook()
    {
        Console.Clear();
        Console.Write("Назва книги: ");
        string title = Console.ReadLine();
        Console.Write("Автор: ");
        string author = Console.ReadLine();
        double price = GetNumber("Ціна (грн): ");
        int qty = (int)GetNumber("Кількість: ");

        books.Add(new Book(title, author, price, qty));

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Книгу додано!");
        Console.ResetColor();
        Console.ReadKey();
    }

    static void AddMultipleBooks()
    {
        Console.Clear();
        int count = (int)GetNumber("Скільки книг додаємо? ");

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nКнига #{i + 1}");
            Console.Write("Назва: ");
            string title = Console.ReadLine();
            Console.Write("Автор: ");
            string author = Console.ReadLine();
            double price = GetNumber("Ціна: ");
            int qty = (int)GetNumber("Кількість: ");

            books.Add(new Book(title, author, price, qty));
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nУсі книги додані!");
        Console.ResetColor();
        Console.ReadKey();
    }

    static void ShowAllBooksTable()
    {
        Console.Clear();

        if (books.Count == 0)
        {
            Console.WriteLine("Немає книг.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Список книг:\n");

        for (int i = 0; i < books.Count; i++)
        {
            Console.WriteLine($"{(i + 1).ToString().PadRight(3)} | " +
                              $"{books[i].Title.PadRight(29)} | " +
                              $"{books[i].Author.PadRight(22)} | " +
                              $"{books[i].Price.ToString().PadRight(5)} | " +
                              $"{books[i].Quantity}");
        }

        Console.ReadKey();
    }

    static void DeleteBook()
    {
        ShowAllBooksTable();

        int id = (int)GetNumber("\nВведіть номер книги для видалення: ") - 1;

        if (id < 0 || id >= books.Count)
        {
            Console.WriteLine("Помилка: такого індексу немає!");
        }
        else
        {
            books.RemoveAt(id);
            Console.WriteLine("Книгу видалено.");
        }

        Console.ReadKey();
    }

    static void SortMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("СОРТУВАННЯ:");
            Console.WriteLine("1. За назвою (A-Z)");
            Console.WriteLine("2. За ціною (зростання)");
            Console.WriteLine("3. Bubble Sort (ціна)");
            Console.WriteLine("4. Назад");

            double ch = GetNumber("Виберіть: ");
if (ch == 1)
            {
                SortByTitle();
            }
            else if (ch == 2)
            {
                SortByPrice();
            }
            else if (ch == 3)
            {
                BubbleSort();
            }
            else if (ch == 4) return;

            Console.WriteLine("Готово!");
            Console.ReadKey();
        }
    }

    static void SortByTitle()
    {
        for (int i = 0; i < books.Count - 1; i++)
        {
            for (int j = i + 1; j < books.Count; j++)
            {
                if (string.Compare(books[i].Title, books[j].Title) > 0)
                {
                    Book tmp = books[i];
                    books[i] = books[j];
                    books[j] = tmp;
                }
            }
        }
    }

    static void SortByPrice()
    {
        for (int i = 0; i < books.Count - 1; i++)
        {
            for (int j = i + 1; j < books.Count; j++)
            {
                if (books[i].Price > books[j].Price)
                {
                    Book tmp = books[i];
                    books[i] = books[j];
                    books[j] = tmp;
                }
            }
        }
    }

    static void BubbleSort()
    {
        for (int i = 0; i < books.Count - 1; i++)
        {
            for (int j = 0; j < books.Count - i - 1; j++)
            {
                if (books[j].Price > books[j + 1].Price)
                {
                    Book tmp = books[j];
                    books[j] = books[j + 1];
                    books[j + 1] = tmp;
                }
            }
        }
    }

    static void SearchBook()
    {
        Console.Clear();
        Console.Write("Введіть назву або частину назви: ");
        string query = Console.ReadLine().ToLower();
        bool found = false;

        for (int i = 0; i < books.Count; i++)
        {
            if (books[i].Title.ToLower().Contains(query))
            {
                Console.WriteLine($"Знайдено: {books[i].Title} — {books[i].Price} грн");
                found = true;
            }
        }

        if (!found) Console.WriteLine("Нічого не знайдено.");
        Console.ReadKey();
    }

    static void ShowStatistics()
    {
        Console.Clear();
        if (books.Count == 0)
        {
            Console.WriteLine("Немає даних.");
            Console.ReadKey();
            return;
        }

        double totalValue = 0;
        double sumPrices = 0;
        double minPrice = books[0].Price;
        double maxPrice = books[0].Price;
        int expensiveCount = 0;

        for (int i = 0; i < books.Count; i++)
        {
            totalValue += books[i].Price * books[i].Quantity;
            sumPrices += books[i].Price;
            if (books[i].Price > 500) expensiveCount++;
            if (books[i].Price < minPrice) minPrice = books[i].Price;
            if (books[i].Price > maxPrice) maxPrice = books[i].Price;
        }

        double avgPrice = sumPrices / books.Count;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("СТАТИСТИКА");
        Console.WriteLine($"Загальна вартість складу: {totalValue} грн");
        Console.WriteLine($"Середня ціна: {avgPrice:F2} грн");
        Console.WriteLine($"Книг дорожчих за 500 грн: {expensiveCount}");
        Console.WriteLine($"Найдешевша: {minPrice} грн | Найдорожча: {maxPrice} грн");
        Console.ResetColor();
        Console.ReadKey();
    }

    static void OrderMenu()
    {
        Console.Clear();
        ShowAllBooksTable();
        double totalPrice = 0;

        for (int i = 0; i < books.Count; i++)
        {
            int qty = (int)GetNumber($"Скільки '{books[i].Title}'? (0–{books[i].Quantity}): ");
            if (qty > 0 && qty <= books[i].Quantity)
            {
                totalPrice += qty * books[i].Price;
                books[i] = new Book(books[i].Title, books[i].Author, books[i].Price, books[i].Quantity - qty);
            }
        }
double discount = 5;
        if (totalPrice > 1000 && totalPrice < 5000) discount = 15;
        else if (totalPrice >= 10000) discount = 50;

        double discountAmount = Math.Round(totalPrice * discount / 100, 2);
        double finalPrice = totalPrice - discountAmount;

        Console.Clear();
        Console.WriteLine($"Сума: {totalPrice} грн");
        Console.WriteLine($"Знижка: {discount}% (-{discountAmount} грн)");
        Console.WriteLine($"До оплати: {finalPrice} грн");
        Console.ReadKey();
    }

    static double GetNumber(string prompt = "Введіть число: ")
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(prompt);
        Console.ResetColor();

        bool ok = double.TryParse(Console.ReadLine(), out double number);
        if (!ok || number < 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Помилка! Введіть правильне число.");
            Console.ResetColor();
            return GetNumber(prompt);
        }
        return number;
    }
}
