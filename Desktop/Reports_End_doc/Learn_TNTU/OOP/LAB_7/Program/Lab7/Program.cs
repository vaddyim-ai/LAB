using System;
using System.Text;
using SimpleClassLibrary;

namespace Lab7
{
    class Program
    {
        static void ReadShelfLife(Product product)
        {
            while (true)
            {
                Console.WriteLine("Оберіть одиниці для терміну придатності:");
                Console.WriteLine("1. Доби");
                Console.WriteLine("2. Місяці");
                Console.WriteLine("3. Роки");
                Console.Write("Ваш вибір: ");
                string unitChoice = Console.ReadLine() ?? "";

                switch (unitChoice)
                {
                    case "1":
                        Console.Write("Введіть термін придатності (у добах): ");
                        product.ShelfLifeDays = Convert.ToDouble(Console.ReadLine());
                        return;

                    case "2":
                        Console.Write("Введіть термін придатності (у місяцях): ");
                        product.ShelfLifeMonths = Convert.ToDouble(Console.ReadLine());
                        return;

                    case "3":
                        Console.Write("Введіть термін придатності (у роках): ");
                        product.ShelfLifeYears = Convert.ToDouble(Console.ReadLine());
                        return;

                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        static Product[] ReadProductsArray()
        {
            Console.Write("Введіть кількість товарів: ");
            int n = Convert.ToInt32(Console.ReadLine());
            Product[] products = new Product[n];

            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Товар #{i + 1} ---");

                Console.Write("Назва товару: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Ціна за одиницю: ");
                double price = Convert.ToDouble(Console.ReadLine());

                Console.Write("Назва валюти (наприклад, USD): ");
                string currencyName = Console.ReadLine() ?? "";

                Console.Write("Курс валюти до гривні: ");
                double exRate = Convert.ToDouble(Console.ReadLine());

                Console.Write("Кількість на складі: ");
                int quantity = Convert.ToInt32(Console.ReadLine());

                Console.Write("Виробник: ");
                string producer = Console.ReadLine() ?? "";

                Console.Write("Вага одиниці (кг): ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Currency currency = new Currency(currencyName, exRate);
                products[i] = new Product(name, price, currency, quantity, producer, weight);
                ReadShelfLife(products[i]);
            }

            return products;
        }

        static void PrintProduct(Product product)
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine($"Назва: {product.Name}");
            Console.WriteLine($"Ціна: {product.Price} {product.Cost.Name} (курс: {product.Cost.ExRate})");
            Console.WriteLine($"Ціна в грн: {product.GetPriceInUAH():F2} грн");
            Console.WriteLine($"Кількість: {product.Quantity}");
            Console.WriteLine($"Виробник: {product.Producer}");
            Console.WriteLine($"Вага: {product.Weight} кг ({product.GetWeightInPounds():F2} фунтів)");
            Console.WriteLine($"Термін придатності: {product.ShelfLifeDays:F2} діб / {product.ShelfLifeMonths:F2} міс. / {product.ShelfLifeYears:F2} р.");
            Console.WriteLine("---------------------------------");
        }

        static void PrintProducts(Product[] products)
        {
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"\nТовар #{i + 1}:");
                PrintProduct(products[i]);
            }
        }

        static void PrintShelfLife(Product[] products)
        {
            Console.WriteLine("\n--- Термін придатності товарів ---");
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {products[i].Name}: {products[i].ShelfLifeDays:F2} діб | {products[i].ShelfLifeMonths:F2} місяців | {products[i].ShelfLifeYears:F2} років");
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Product[] products = new Product[0];
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Ввести масив товарів");
                Console.WriteLine("2. Вивести всі товари");
                Console.WriteLine("3. Вивести один товар за номером");
                Console.WriteLine("4. Показати ціну в грн та вагу в фунтах");
                Console.WriteLine("5. Показати термін придатності в усіх одиницях");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        products = ReadProductsArray();
                        break;

                    case "2":
                        if (products.Length == 0)
                        {
                            Console.WriteLine("Масив порожній. Спочатку введіть товари.");
                        }
                        else
                        {
                            PrintProducts(products);
                        }
                        break;

                    case "3":
                        if (products.Length == 0)
                        {
                            Console.WriteLine("Масив порожній. Спочатку введіть товари.");
                        }
                        else
                        {
                            Console.Write($"Введіть номер товару (від 1 до {products.Length}): ");
                            int index = Convert.ToInt32(Console.ReadLine()) - 1;
                            if (index >= 0 && index < products.Length)
                            {
                                PrintProduct(products[index]);
                            }
                            else
                            {
                                Console.WriteLine("Невірний номер.");
                            }
                        }
                        break;

                    case "4":
                        if (products.Length == 0)
                        {
                            Console.WriteLine("Масив порожній. Спочатку введіть товари.");
                        }
                        else
                        {
                            for (int i = 0; i < products.Length; i++)
                            {
                                Console.WriteLine($"{i + 1}. {products[i].Name}: {products[i].GetPriceInUAH():F2} грн, {products[i].GetWeightInPounds():F2} фунтів");
                            }
                        }
                        break;

                    case "5":
                        if (products.Length == 0)
                        {
                            Console.WriteLine("Масив порожній. Спочатку введіть товари.");
                        }
                        else
                        {
                            PrintShelfLife(products);
                        }
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Невірний пункт меню.");
                        break;
                }
            }
        }
    }
}