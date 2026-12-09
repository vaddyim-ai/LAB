using System;
using System.Text;

namespace Lab6
{
    class Currency
    {
        private string name;
        private double exRate;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double ExRate
        {
            get { return exRate; }
            set { exRate = value; }
        }

        public Currency()
        {
            name = "UAH";
            exRate = 1.0;
        }

        public Currency(string name, double exRate)
        {
            this.name = name;
            this.exRate = exRate;
        }

        public Currency(string name)
        {
            this.name = name;
            this.exRate = 1.0;
        }

        public Currency(Currency other)
        {
            this.name = other.name;
            this.exRate = other.exRate;
        }

        public override string ToString()
        {
            return $"{name} (курс: {exRate} грн)";
        }
    }

    class Product
    {
        private string name;
        private double price;
        private Currency cost;
        private int quantity;
        private string producer;
        private double weight;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        public Currency Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public string Producer
        {
            get { return producer; }
            set { producer = value; }
        }

        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        public Product()
        {
            name = "Невідомо";
            price = 0;
            cost = new Currency();
            quantity = 0;
            producer = "Невідомо";
            weight = 0;
        }

        public Product(string name, double price, Currency cost, int quantity, string producer, double weight)
        {
            this.name = name;
            this.price = price;
            this.cost = new Currency(cost);
            this.quantity = quantity;
            this.producer = producer;
            this.weight = weight;
        }

        public Product(string name, double price, Currency cost)
        {
            this.name = name;
            this.price = price;
            this.cost = new Currency(cost);
            this.quantity = 1;
            this.producer = "Невідомо";
            this.weight = 0;
        }

        public Product(Product other)
        {
            this.name = other.name;
            this.price = other.price;
            this.cost = new Currency(other.cost);
            this.quantity = other.quantity;
            this.producer = other.producer;
            this.weight = other.weight;
        }

        public double GetPriceInUAH()
        {
            return price * cost.ExRate;
        }

        public double GetWeightInPounds()
        {
            return weight * 2.20462;
        }

        public override string ToString()
        {
            return $"Товар: {name} | Ціна: {price} {cost} | Кількість: {quantity} | Виробник: {producer} | Вага: {weight} кг";
        }
    }

    class Program
    {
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