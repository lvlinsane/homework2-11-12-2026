using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace ShopManager
{
    internal class Program
    {
        static List<Product> products = new List<Product>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            products.Add(new Product(1, "Ноутбук", 75000m, 10));
            products.Add(new Product(2, "Смартфон", 45000m, 25));
            products.Add(new Product(3, "Наушники", 5500m, 0));
            products.Add(new Product(4, "Клавиатура", 3200m, 15));
            products.Add(new Product(5, "Компьютерная мышь", 1800m, 30));
            products.Add(new Product(6, "Монитор", 22000m, 8));
            products.Add(new Product(7, "Веб-камера", 4100m, 0));

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("================= МЕНЮ =================");
                Console.WriteLine("1.  Показать все товары");
                Console.WriteLine("2.  Добавить товар");
                Console.WriteLine("3.  Удалить товар по ID");
                Console.WriteLine("4.  Найти товар по названию");
                Console.WriteLine("5.  Изменить цену и количество");
                Console.WriteLine("6.  Самый дорогой и самый дешёвый товар");
                Console.WriteLine("7.  Общая стоимость товаров на складе");
                Console.WriteLine("8.  Товары дороже заданной суммы");
                Console.WriteLine("9.  Сортировка по цене");
                Console.WriteLine("10. Количество товаров с нулевым остатком");
                Console.WriteLine("11. Удалить товары с нулевым остатком");
                Console.WriteLine("0.  Выход");
                Console.Write("Выберите пункт: ");

                switch (Console.ReadLine())
                {
                    case "1": ShowAll(); break;
                    case "2": AddProduct(); break;
                    case "3": RemoveProduct(); break;
                    case "4": FindByName(); break;
                    case "5": EditProduct(); break;
                    case "6": ShowMinMax(); break;
                    case "7": ShowTotalValue(); break;
                    case "8": ShowMoreExpensive(); break;
                    case "9": SortByPrice(); break;
                    case "10": CountZeroStock(); break;
                    case "11": RemoveZeroStock(); break;
                    case "0": exit = true; break;
                    default: Console.WriteLine("Неверный пункт меню."); break;
                }
            }

            Console.WriteLine("Работа программы завершена.");
        }

        static bool IsEmpty()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Список товаров пуст.");
                return true;
            }
            return false;
        }

        static void ShowAll()
        {
            if (IsEmpty()) return;

            PrintHeader();
            foreach (Product p in products)
            {
                Console.WriteLine(p);
            }
            Console.WriteLine($"Всего товаров: {products.Count}");
        }

        static void AddProduct()
        {
            int id = ReadInt("Введите ID: ");

            if (FindIndexById(id) != -1)
            {
                Console.WriteLine($"Ошибка: товар с ID {id} уже существует.");
                return;
            }

            Console.Write("Введите название: ");
            string name = (Console.ReadLine() ?? "").Trim();
            if (name.Length == 0)
            {
                Console.WriteLine("Ошибка: название не может быть пустым.");
                return;
            }

            decimal price = ReadDecimal("Введите цену: ");
            int quantity = ReadInt("Введите количество: ");

            products.Add(new Product(id, name, price, quantity));
            Console.WriteLine("Товар успешно добавлен.");
        }

        static void RemoveProduct()
        {
            if (IsEmpty()) return;

            int id = ReadInt("Введите ID товара для удаления: ");
            int index = FindIndexById(id);

            if (index == -1)
            {
                Console.WriteLine($"Товар с ID {id} не найден.");
                return;
            }

            Console.WriteLine($"Удалён товар: {products[index].Name}");
            products.RemoveAt(index);
        }

        static void FindByName()
        {
            if (IsEmpty()) return;

            Console.Write("Введите название (или его часть): ");
            string query = (Console.ReadLine() ?? "").Trim();

            List<Product> found = products.FindAll(p =>
                p.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);

            if (found.Count == 0)
            {
                Console.WriteLine("Товары не найдены.");
                return;
            }

            PrintHeader();
            foreach (Product p in found)
            {
                Console.WriteLine(p);
            }
        }

        static void EditProduct()
        {
            if (IsEmpty()) return;

            int id = ReadInt("Введите ID товара: ");
            Product? p = products.Find(x => x.Id == id);

            if (p == null)
            {
                Console.WriteLine($"Товар с ID {id} не найден.");
                return;
            }

            Console.WriteLine($"Текущие данные: цена {p.Price:F2}, количество {p.Quantity}");
            p.Price = ReadDecimal("Новая цена: ");
            p.Quantity = ReadInt("Новое количество: ");
            Console.WriteLine("Данные товара обновлены.");
        }

        static void ShowMinMax()
        {
            if (IsEmpty()) return;

            decimal max = products[0].Price;
            decimal min = products[0].Price;

            for (int i = 1; i < products.Count; i++)
            {
                if (products[i].Price > max) max = products[i].Price;
                if (products[i].Price < min) min = products[i].Price;
            }

            Product? mostExpensive = products.Find(p => p.Price == max);
            Product? cheapest = products.Find(p => p.Price == min);

            Console.WriteLine($"Самый дорогой товар: {mostExpensive?.Name} — {max:F2}");
            Console.WriteLine($"Самый дешёвый товар: {cheapest?.Name} — {min:F2}");
        }

        static void ShowTotalValue()
        {
            if (IsEmpty()) return;

            decimal total = 0;
            foreach (Product p in products)
            {
                total += p.Price * p.Quantity;
            }

            Console.WriteLine($"Общая стоимость товаров на складе: {total:F2}");
        }

        static void ShowMoreExpensive()
        {
            if (IsEmpty()) return;

            decimal limit = ReadDecimal("Введите сумму: ");
            List<Product> result = products.FindAll(p => p.Price > limit);

            if (result.Count == 0)
            {
                Console.WriteLine($"Товаров дороже {limit:F2} нет.");
                return;
            }

            PrintHeader();
            foreach (Product p in result)
            {
                Console.WriteLine(p);
            }
            Console.WriteLine($"Найдено: {result.Count}");
        }

        static void SortByPrice()
        {
            if (IsEmpty()) return;

            Console.Write("1 — по возрастанию, 2 — по убыванию: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                products.Sort((a, b) => a.Price.CompareTo(b.Price));
            }
            else if (choice == "2")
            {
                products.Sort((a, b) => b.Price.CompareTo(a.Price));
            }
            else
            {
                Console.WriteLine("Неверный выбор.");
                return;
            }

            Console.WriteLine("Товары отсортированы.");
            ShowAll();
        }

        static void CountZeroStock()
        {
            if (IsEmpty()) return;

            List<Product> zero = products.FindAll(p => p.Quantity == 0);

            if (zero.Count == 0)
            {
                Console.WriteLine("Товаров с нулевым остатком нет.");
                return;
            }

            Console.WriteLine($"Товаров с нулевым остатком: {zero.Count}");
            foreach (Product p in zero)
            {
                Console.WriteLine($" - {p.Name} (ID {p.Id})");
            }
        }

        static void RemoveZeroStock()
        {
            if (IsEmpty()) return;

            int removed = products.RemoveAll(p => p.Quantity == 0);

            if (removed == 0)
            {
                Console.WriteLine("Товаров с нулевым остатком нет, удалять нечего.");
            }
            else
            {
                Console.WriteLine($"Удалено товаров: {removed}");
            }
        }

        static int FindIndexById(int id)
        {
            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                    return i;
            }
            return -1;
        }

        static void PrintHeader()
        {
            Console.WriteLine($"{"ID",-5} {"Название",-25} {"Цена",12} {"Кол-во",10}");
            Console.WriteLine(new string('-', 55));
        }

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
                    return value;
                Console.WriteLine("Ошибка: введите целое неотрицательное число.");
            }
        }

        static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = (Console.ReadLine() ?? "").Replace('.', ',');
                if (decimal.TryParse(input, NumberStyles.Number, new CultureInfo("ru-RU"), out decimal value) && value >= 0)
                    return value;
                Console.WriteLine("Ошибка: введите корректное неотрицательное число.");
            }
        }
    }
}
