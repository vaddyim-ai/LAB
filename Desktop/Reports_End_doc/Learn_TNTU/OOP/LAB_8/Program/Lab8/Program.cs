using System;
using System.Text;
using Lab8ClassLibrary;

namespace Lab8
{
    class Program
    {
        static void DemoVehicles()
        {
            Console.WriteLine("\n=== ДЕМОНСТРАЦІЯ ПОЛІМОРФІЗМУ ТА УСПАДКУВАННЯ ===");

            Vehicle[] vehicles = new Vehicle[]
            {
                new Car(),
                new Car("Toyota Camry", 45000, 5),
                new Car("BMW M5", 12000, 600, 8, 5),
                new Lorry("MAN TGX", 210000, 20.5),
                new Lorry("Volvo FH16", 150000, 750, 6, 25.0)
            };

            Console.WriteLine("\n1. Виведення масиву об'єктів через віртуальний метод ShowInfo():");
            for (int i = 0; i < vehicles.Length; i++)
            {
                Console.Write($"{i + 1}. ");
                vehicles[i].ShowInfo();
            }

            Console.WriteLine("\n2. Зміна параметрів об'єктів:");
            Car myCar = (Car)vehicles[2];
            myCar.ChangePower(650);
            myCar.ChangeMileage(15000);
            myCar.ChangePassengersCount(4);
            myCar.ShowInfo();

            Lorry myLorry = (Lorry)vehicles[4];
            myLorry.ChangePower(800);
            myLorry.ChangeMileage(160000);
            myLorry.ChangeLoadCapacity(28.5);
            myLorry.ShowInfo();

            Console.WriteLine("\n3. Конструктор копіювання та порівняння об'єктів:");
            Car copiedCar = new Car(myCar);
            Console.WriteLine($"myCar.Equals(copiedCar): {myCar.Equals(copiedCar)}");
            Console.WriteLine($"myCar.Equals(vehicles[1]): {myCar.Equals(vehicles[1])}");

            int cmp = myLorry.CompareTo(myCar);
            if (cmp > 0)
                Console.WriteLine($"{myLorry.Brand} потужніший за {myCar.Brand}");
            else if (cmp < 0)
                Console.WriteLine($"{myLorry.Brand} слабший за {myCar.Brand}");
            else
                Console.WriteLine("Потужність однакова");
        }

        static void DemoFractions()
        {
            Console.WriteLine("\n=== ДЕМОНСТРАЦІЯ КЛАСУ FRACTION ===");

            Fraction fDefault = new Fraction();
            Fraction fOneParam = new Fraction(5);
            Fraction f1 = new Fraction(12, 55);
            Fraction f2 = new Fraction(6, 15);
            Fraction fCopy = new Fraction(f1);

            Console.WriteLine($"Конструктор за замовчуванням: {fDefault}");
            Console.WriteLine($"Конструктор з 1 параметром (5): {fOneParam}");
            Console.WriteLine($"Дріб f1 (12/55): {f1}");
            Console.WriteLine($"Дріб f2 (6/15 після скорочення): {f2}");
            Console.WriteLine($"Копія f1: {fCopy}");

            Console.WriteLine("\n--- Арифметичні операції ---");
            Console.WriteLine($"+f1 = {+f1}");
            Console.WriteLine($"-f1 = {-f1}");
            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

            Console.WriteLine("\n--- Операції порівняння ---");
            Console.WriteLine($"{f1} == {fCopy} : {f1 == fCopy}");
            Console.WriteLine($"{f1} != {f2} : {f1 != f2}");
            Console.WriteLine($"{f1} > {f2} : {f1 > f2}");
            Console.WriteLine($"{f1} < {f2} : {f1 < f2}");
            Console.WriteLine($"{f1} >= {fCopy} : {f1 >= fCopy}");
            Console.WriteLine($"{f1} <= {f2} : {f1 <= f2}");

            Console.WriteLine("\n--- Приведення до типу double ---");
            double dec = (double)f1;
            Console.WriteLine($"(double){f1} = {dec:F4}");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n=== МЕНЮ ЛАБОРАТОРНОЇ РОБОТИ №8 ===");
                Console.WriteLine("1. Демонстрація ієрархії Vehicle -> Lorry, Car");
                Console.WriteLine("2. Демонстрація класу Fraction (дроби)");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        DemoVehicles();
                        break;
                    case "2":
                        DemoFractions();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
        }
    }
}