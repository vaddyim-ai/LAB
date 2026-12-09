
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

enum ProductType
{
    Food = 1,
    Electronics,
    Clothing,
    Furniture,
    Other
}

struct Product
{
    public int WarehouseNumber { get; set; }
    public ProductType Type { get; set; }
    public int Code { get; set; }
    public string Name { get; set; }
    public DateTime ArrivalDate { get; set; }
    public int StorageDays { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }

    public Product(int warehouseNumber, ProductType type, int code, string name,
        DateTime arrivalDate, int storageDays, int quantity, double price)
    {
        WarehouseNumber = warehouseNumber;
        Type = type;
        Code = code;
        Name = name;
        ArrivalDate = arrivalDate;
        StorageDays = storageDays;
        Quantity = quantity;
        Price = price;
    }

    public override string ToString()
    {
        return $"Склад: {WarehouseNumber}, Вид: {Type}, Код: {Code}, Назва: {Name}, " +
               $"Дата: {ArrivalDate:dd.MM.yyyy}, Термін: {StorageDays} дн., " +
               $"Кількість: {Quantity}, Ціна: {Price:F2}";
    }
}

class Program
{
    const string FileName = "products.dat";

    static void Main()
    {
        List<Product> products = new List<Product>();

        while (true)
        {
            Console.WriteLine("\n===== ОБЛІК ТОВАРІВ НА СКЛАДІ =====");
            Console.WriteLine("1. Додати товар до колекції");
            Console.WriteLine("2. Записати колекцію у файл");
            Console.WriteLine("3. Дозаписати товар у файл");
            Console.WriteLine("4. Зчитати дані з файлу");
            Console.WriteLine("5. Показати всі товари");
            Console.WriteLine("6. Пошук за номером складу");
            Console.WriteLine("7. Пошук за видом товару");
            Console.WriteLine("8. Пошук за назвою товару");
            Console.WriteLine("0. Вихід");

            int choice = ReadInt("Ваш вибір: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        products.Add(ReadProduct());
                        Console.WriteLine("Товар додано до колекції.");
                        break;

                    case 2:
                        SaveProducts(products);
                        Console.WriteLine("Дані записано у файл.");
                        break;

                    case 3:
                        Product product = ReadProduct();
                        AppendProduct(product);
                        products.Add(product);
                        Console.WriteLine("Товар дозаписано у файл.");
                        break;

                    case 4:
                        products = ReadProducts();
                        PrintProducts(products);
                        break;

                    case 5:
                        PrintProducts(products);
                        break;

                    case 6:
                        int number = ReadPositiveInt("Номер складу: ");
                        PrintProducts(products.FindAll(p => p.WarehouseNumber == number));
                        break;

                    case 7:
                        ProductType type = ReadProductType();
                        PrintProducts(products.FindAll(p => p.Type == type));
                        break;

                    case 8:
                        string name = ReadText("Назва товару: ");
                        PrintProducts(products.FindAll(p =>
                            p.Name.Contains(name, StringComparison.OrdinalIgnoreCase)));
                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Невірний пункт меню.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }
    }

    static Product ReadProduct()
    {
        Console.WriteLine("\nВведення товару:");

        int warehouse = ReadPositiveInt("Номер складу: ");
        ProductType type = ReadProductType();
        int code = ReadPositiveInt("Код товару: ");
        string name = ReadText("Найменування: ");
        DateTime date = ReadDate("Дата надходження (дд.мм.рррр): ");
        int days = ReadPositiveInt("Термін зберігання в днях: ");
        int quantity = ReadPositiveInt("Кількість одиниць: ");
        double price = ReadPositiveDouble("Ціна за одиницю: ");

        return new Product(warehouse, type, code, name, date, days, quantity, price);
    }

    static ProductType ReadProductType()
    {
        Console.WriteLine("Вид товару: 1 - продукти, 2 - електроніка, 3 - одяг, 4 - меблі, 5 - інше");

        while (true)
        {
            int value = ReadInt("Оберіть вид: ");

            if (Enum.IsDefined(typeof(ProductType), value))
                return (ProductType)value;

            Console.WriteLine("Невірний вид товару.");
        }
    }

    static void SaveProducts(List<Product> products)
    {
        using (BinaryWriter writer = new BinaryWriter(File.Open(FileName, FileMode.Create)))
            foreach (Product product in products)
                WriteProduct(writer, product);
    }

    static void AppendProduct(Product product)
    {
        using (BinaryWriter writer = new BinaryWriter(File.Open(FileName, FileMode.Append)))
            WriteProduct(writer, product);
    }

    static void WriteProduct(BinaryWriter writer, Product p)
    {
        writer.Write(p.WarehouseNumber);
        writer.Write((int)p.Type);
        writer.Write(p.Code);
        writer.Write(p.Name);
        writer.Write(p.ArrivalDate.Ticks);
        writer.Write(p.StorageDays);
        writer.Write(p.Quantity);
        writer.Write(p.Price);
    }

    static List<Product> ReadProducts()
    {
        List<Product> result = new List<Product>();

        if (!File.Exists(FileName))
        {
            Console.WriteLine("Файл ще не створено.");
            return result;
        }

        using (FileStream stream = File.OpenRead(FileName))
        using (BinaryReader reader = new BinaryReader(stream))
        {
            while (stream.Position < stream.Length)
            {
                int warehouse = reader.ReadInt32();
                ProductType type = (ProductType)reader.ReadInt32();
                int code = reader.ReadInt32();
                string name = reader.ReadString();
                DateTime date = new DateTime(reader.ReadInt64());
                int days = reader.ReadInt32();
                int quantity = reader.ReadInt32();
                double price = reader.ReadDouble();

                result.Add(new Product(warehouse, type, code, name, date, days, quantity, price));
            }
        }

        Console.WriteLine("Зчитано записів: " + result.Count);
        return result;
    }

    static void PrintProducts(List<Product> products)
    {
        if (products.Count == 0)
        {
            Console.WriteLine("Товарів не знайдено.");
            return;
        }

        foreach (Product product in products)
            Console.WriteLine(product);
    }

    static int ReadInt(string message)
    {
        int value;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out value))
                return value;

            Console.WriteLine("Введіть ціле число.");
        }
    }

    static int ReadPositiveInt(string message)
    {
        while (true)
        {
            int value = ReadInt(message);

            if (value > 0)
                return value;

            Console.WriteLine("Значення повинно бути більшим за нуль.");
        }
    }

    static double ReadPositiveDouble(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

            if (double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture,
                out double value) && double.IsFinite(value) && value > 0)
                return value;

            Console.WriteLine("Введіть коректне додатне число.");
        }
    }

    static string ReadText(string message)
    {
        while (true)
        {
            Console.Write(message);
            string value = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            Console.WriteLine("Поле не може бути порожнім.");
        }
    }

    static DateTime ReadDate(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? "";

            if (DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
                return date;

            Console.WriteLine("Введіть дату у форматі дд.мм.рррр.");
        }
    }
}
