using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagement
{
    internal class Program
    {
        static List<Book> books = new List<Book>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            books.Add(new Book(1, "Война и мир", "Лев Толстой", 1869, 4));
            books.Add(new Book(2, "Преступление и наказание", "Фёдор Достоевский", 1866, 3));
            books.Add(new Book(3, "Мастер и Маргарита", "Михаил Булгаков", 1967, 5));
            books.Add(new Book(4, "Евгений Онегин", "Александр Пушкин", 1833, 2));
            books.Add(new Book(5, "Анна Каренина", "Лев Толстой", 1878, 0));
            books.Add(new Book(6, "Путь Абая", "Мухтар Ауэзов", 1942, 6));

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("======= СИСТЕМА УПРАВЛЕНИЯ БИБЛИОТЕКОЙ =======");
                Console.WriteLine("1. Показать все книги");
                Console.WriteLine("2. Добавить книгу");
                Console.WriteLine("3. Удалить книгу по ID");
                Console.WriteLine("4. Найти книгу по названию или автору");
                Console.WriteLine("5. Изменить количество экземпляров");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите пункт: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowAll(); break;
                    case "2": AddBook(); break;
                    case "3": RemoveBook(); break;
                    case "4": SearchBooks(); break;
                    case "5": ChangeCopies(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Неверный пункт меню."); break;
                }
            }

            Console.WriteLine("Работа программы завершена.");
        }

        static bool IsEmpty()
        {
            if (books.Count == 0)
            {
                Console.WriteLine("В библиотеке нет книг.");
                return true;
            }
            return false;
        }

        static void ShowAll()
        {
            if (IsEmpty()) return;

            PrintHeader();
            foreach (Book b in books)
            {
                Console.WriteLine(b);
            }

            int total = 0;
            for (int i = 0; i < books.Count; i++)
            {
                total += books[i].AvailableCopies;
            }
            Console.WriteLine($"Всего книг: {books.Count}, доступных экземпляров: {total}");
        }

        static void AddBook()
        {
            int id = ReadInt("Введите ID: ", 1, int.MaxValue);

            if (books.Find(b => b.Id == id) != null)
            {
                Console.WriteLine($"Ошибка: книга с ID {id} уже существует.");
                return;
            }

            string title = ReadText("Введите название: ");
            string author = ReadText("Введите автора: ");
            int year = ReadInt("Введите год издания: ", 1, DateTime.Now.Year);
            int copies = ReadInt("Количество экземпляров: ", 0, int.MaxValue);

            books.Add(new Book(id, title, author, year, copies));
            Console.WriteLine($"Книга «{title}» добавлена.");
        }

        static void RemoveBook()
        {
            if (IsEmpty()) return;

            int id = ReadInt("Введите ID книги для удаления: ", 1, int.MaxValue);
            Book? book = books.Find(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine($"Книга с ID {id} не найдена.");
                return;
            }

            books.Remove(book);
            Console.WriteLine($"Книга «{book.Title}» удалена.");
        }

        static void SearchBooks()
        {
            if (IsEmpty()) return;

            string query = ReadText("Введите название или автора (можно часть): ");

            List<Book> found = books.FindAll(b =>
                b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(query, StringComparison.OrdinalIgnoreCase));

            if (found.Count == 0)
            {
                Console.WriteLine("Ничего не найдено.");
                return;
            }

            PrintHeader();
            foreach (Book b in found)
            {
                Console.WriteLine(b);
            }
            Console.WriteLine($"Найдено книг: {found.Count}");
        }

        static void ChangeCopies()
        {
            if (IsEmpty()) return;

            int id = ReadInt("Введите ID книги: ", 1, int.MaxValue);
            Book? book = books.Find(b => b.Id == id);

            if (book == null)
            {
                Console.WriteLine($"Книга с ID {id} не найдена.");
                return;
            }

            Console.WriteLine($"«{book.Title}»: сейчас доступно {book.AvailableCopies} экз.");
            Console.WriteLine("1 — установить новое значение");
            Console.WriteLine("2 — добавить экземпляры");
            Console.WriteLine("3 — выдать (уменьшить) экземпляры");
            Console.Write("Выберите действие: ");

            switch (Console.ReadLine())
            {
                case "1":
                    book.AvailableCopies = ReadInt("Новое количество: ", 0, int.MaxValue);
                    break;
                case "2":
                    int add = ReadInt("Сколько добавить: ", 1, int.MaxValue - book.AvailableCopies);
                    book.AvailableCopies += add;
                    break;
                case "3":
                    if (book.AvailableCopies == 0)
                    {
                        Console.WriteLine("Нет доступных экземпляров — уменьшать нечего.");
                        return;
                    }
                    int take = ReadInt($"Сколько выдать (не больше {book.AvailableCopies}): ", 1, book.AvailableCopies);
                    book.AvailableCopies -= take;
                    break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    return;
            }

            Console.WriteLine($"Теперь доступно: {book.AvailableCopies} экз.");
        }

        static void PrintHeader()
        {
            Console.WriteLine($"{"ID",-5} {"Название",-30} {"Автор",-22} {"Год",6} {"Экз.",10}");
            Console.WriteLine(new string('-', 77));
        }

        static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                    return value;
                Console.WriteLine($"Ошибка: введите целое число от {min} до {max}.");
            }
        }

        static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string text = (Console.ReadLine() ?? "").Trim();
                if (text.Length > 0)
                    return text;
                Console.WriteLine("Ошибка: значение не может быть пустым.");
            }
        }
    }
}
