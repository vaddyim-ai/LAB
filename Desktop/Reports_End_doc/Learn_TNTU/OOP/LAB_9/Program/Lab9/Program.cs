using System;
using System.Text;

namespace Lab9
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Лабораторна робота №9 (Варіант 1) ===");
                Console.WriteLine("1. Завдання 1: IShape та абстрактний клас AbstractShape");
                Console.WriteLine("2. Завдання 2: Тварини (IComparable, IComparer, IEnumerable)");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть пункт: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RunTask1();
                        break;
                    case "2":
                        RunTask2();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір, спробуйте ще раз.");
                        break;
                }
            }
        }

        static void RunTask1()
        {
            Console.WriteLine("--- Реалізація через інтерфейс IShape ---");
            IShape[] interfaceShapes =
            {
                new Circle(5),
                new Triangle(6, 4),
                new Square(4)
            };

            foreach (IShape shape in interfaceShapes)
            {
                Console.WriteLine(shape);
            }

            Console.WriteLine("\n--- Реалізація через абстрактний клас AbstractShape ---");
            AbstractShape[] abstractShapes =
            {
                new AbstractCircle(5),
                new AbstractTriangle(6, 4),
                new AbstractSquare(4)
            };

            foreach (AbstractShape shape in abstractShapes)
            {
                shape.ShowInfo();
            }
        }

        static void RunTask2()
        {
            Animal[] animals =
            {
                new Animal("Лев", 190, 120),
                new Animal("Кіт", 4.5, 25),
                new Animal("Жираф", 800, 520),
                new Animal("Вовк", 45, 80),
                new Animal("Пінгвін", 30, 110)
            };

            Console.WriteLine("--- Початковий масив тварин ---");
            PrintArray(animals);

            // 2.1 IComparable (сортування за вагою)
            Array.Sort(animals);
            Console.WriteLine("\n--- 2.1 Сортування за вагою (IComparable) ---");
            PrintArray(animals);

            // 2.2 IComparer (сортування за зростом)
            Array.Sort(animals, new AnimalHeightComparer());
            Console.WriteLine("\n--- 2.2 Сортування за зростом (IComparer) ---");
            PrintArray(animals);

            // 2.2 IComparer (сортування за вагою через компаратор)
            Array.Sort(animals, new AnimalWeightComparer());
            Console.WriteLine("\n--- 2.2 Сортування за вагою (IComparer) ---");
            PrintArray(animals);

            // 2.3 IEnumerable (вивід через foreach по власній колекції)
            AnimalCollection collection = new AnimalCollection(animals);
            collection.SortByWeight();

            Console.WriteLine("\n--- 2.3 Список тварин через IEnumerable (впорядковано за вагою) ---");
            foreach (Animal animal in collection)
            {
                Console.WriteLine(animal);
            }
        }

        static void PrintArray(Animal[] animals)
        {
            foreach (Animal animal in animals)
            {
                Console.WriteLine(animal);
            }
        }
    }
}