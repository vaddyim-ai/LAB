using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Lab10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Лабораторна робота №10 (Варіант 1) ===");
                Console.WriteLine("1. Завдання 1: Клас Stack (string, double, int)");
                Console.WriteLine("2. Завдання 2: Клас Dictionary<int, Product>");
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
            Console.WriteLine("--- Завдання 1: Демонстрація роботи Stack ---");

            // 1. Створення колекції
            Stack stack = new Stack();

            // 2. Додавання елементів різних типів (string, double, int)
            stack.Push("Ноутбук");     // string
            stack.Push(3.14);          // double
            stack.Push(42);            // int
            stack.Push("Програмування"); // string
            stack.Push(99.5);          // double

            Console.WriteLine("Елементи стеку після додавання (зверху вниз, принцип LIFO):");
            PrintStack(stack);

            // 4. Кількість елементів
            Console.WriteLine($"Кількість елементів у стеку: {stack.Count}");

            // 3. Пошук елементів
            Console.WriteLine("\nПошук елементів:");
            Console.WriteLine($"Містить \"Ноутбук\" (string)? -> {stack.Contains("Ноутбук")}");
            Console.WriteLine($"Містить 3.14 (double)?      -> {stack.Contains(3.14)}");
            Console.WriteLine($"Містить 42 (int)?           -> {stack.Contains(42)}");
            Console.WriteLine($"Містить 100 (int)?          -> {stack.Contains(100)}");

            // 2. Перегляд і вилучення елементів
            Console.WriteLine($"\nВерхній елемент без вилучення (Peek): {stack.Peek()}");
            object? popped1 = stack.Pop();
            object? popped2 = stack.Pop();
            Console.WriteLine($"Вилучено елементи (Pop): {popped1}, {popped2}");

            Console.WriteLine("\nСтек після вилучення двох елементів:");
            PrintStack(stack);
            Console.WriteLine($"Кількість елементів зараз: {stack.Count}");

            // 5. Очищення колекції
            stack.Clear();
            Console.WriteLine($"\nПісля очищення (Clear) кількість елементів: {stack.Count}");
        }

        static void RunTask2()
        {
            Console.WriteLine("--- Завдання 2: Демонстрація роботи Dictionary<int, Product> ---");

            // 1. Створення словника (ключ - артикул int, значення - об'єкт Product)
            Dictionary<int, Product> products = new Dictionary<int, Product>();

            Product p1 = new Product("Ноутбук", 32000, 5, "Lenovo", 1.8);
            Product p2 = new Product("Мишка", 1200, 15, "Logitech", 0.12);
            Product p3 = new Product("Клавіатура", 2500, 8, "Keychron", 0.75);
            Product p4 = new Product("Монітор", 11500, 4, "Samsung", 4.2);

            // 2. Додавання елементів
            products.Add(101, p1);
            products.Add(102, p2);
            products.TryAdd(103, p3);
            products[104] = p4; // додавання через індексатор

            Console.WriteLine("Товари у словнику після додавання:");
            PrintDictionary(products);

            // 4. Кількість елементів
            Console.WriteLine($"Кількість товарів у словнику: {products.Count}");

            // 3. Пошук елементів
            Console.WriteLine("\nПошук елементів:");
            Console.WriteLine($"Чи є товар з ключем 102? -> {products.ContainsKey(102)}");
            Console.WriteLine($"Чи є товар з ключем 999? -> {products.ContainsKey(999)}");
            Console.WriteLine($"Чи є в словнику об'єкт \"Мишка\"? -> {products.ContainsValue(p2)}");

            if (products.TryGetValue(103, out Product? found))
            {
                Console.WriteLine($"Знайдено за ключем 103 (TryGetValue): {found}");
            }

            // 2. Вилучення елемента за ключем
            bool removed = products.Remove(102);
            Console.WriteLine($"\nВилучення товару з ключем 102: {(removed ? "успішно" : "не знайдено")}");

            Console.WriteLine("\nСловник після вилучення:");
            PrintDictionary(products);
            Console.WriteLine($"Кількість товарів зараз: {products.Count}");

            // 5. Очищення колекції
            products.Clear();
            Console.WriteLine($"\nПісля очищення (Clear) кількість товарів: {products.Count}");
        }

        static void PrintStack(Stack stack)
        {
            foreach (object item in stack)
            {
                Console.WriteLine($"  [{item.GetType().Name}] {item}");
            }
        }

        static void PrintDictionary(Dictionary<int, Product> products)
        {
            foreach (var pair in products)
            {
                Console.WriteLine($"  Ключ {pair.Key}: {pair.Value}");
            }
        }
    }
}