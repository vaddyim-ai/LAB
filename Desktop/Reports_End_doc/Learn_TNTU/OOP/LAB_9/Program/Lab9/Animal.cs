using System;
using System.Collections;

namespace Lab9
{
    public class Animal : IComparable
    {
        public string Name { get; set; }
        public double Weight { get; set; } // вага в кг
        public double Height { get; set; } // зріст у см

        public Animal(string name, double weight, double height)
        {
            Name = name;
            Weight = weight;
            Height = height;
        }

        // Завдання 2.1: порівняння за вагою (IComparable)
        public int CompareTo(object? obj)
        {
            if (obj == null) return 1;

            if (obj is Animal other)
                return Weight.CompareTo(other.Weight);

            throw new ArgumentException("Об'єкт не є типом Animal");
        }

        public override string ToString()
        {
            return $"{Name,-12} | Вага: {Weight,6:F1} кг | Зріст: {Height,5:F1} см";
        }
    }

    // Завдання 2.2: компаратор за вагою (IComparer)
    public class AnimalWeightComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (x is Animal a1 && y is Animal a2)
                return a1.Weight.CompareTo(a2.Weight);

            throw new ArgumentException("Обидва об'єкти повинні бути типу Animal");
        }
    }

    // Завдання 2.2: компаратор за зростом (IComparer)
    public class AnimalHeightComparer : IComparer
    {
        public int Compare(object? x, object? y)
        {
            if (x is Animal a1 && y is Animal a2)
                return a1.Height.CompareTo(a2.Height);

            throw new ArgumentException("Обидва об'єкти повинні бути типу Animal");
        }
    }
}