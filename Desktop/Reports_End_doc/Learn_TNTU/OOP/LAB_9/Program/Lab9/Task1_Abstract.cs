using System;

namespace Lab9
{
    public abstract class AbstractShape
    {
        public string Name { get; set; }

        protected AbstractShape(string name)
        {
            Name = name;
        }

        public abstract double GetArea();

        public virtual void ShowInfo()
        {
            Console.WriteLine($"{Name} -> Площа: {GetArea():F2}");
        }
    }

    public class AbstractCircle : AbstractShape
    {
        public double Radius { get; set; }

        public AbstractCircle(double radius) : base("Коло (абстрактний клас)")
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    public class AbstractTriangle : AbstractShape
    {
        public double BaseLength { get; set; }
        public double Height { get; set; }

        public AbstractTriangle(double baseLength, double height) : base("Трикутник (абстрактний клас)")
        {
            BaseLength = baseLength;
            Height = height;
        }

        public override double GetArea()
        {
            return 0.5 * BaseLength * Height;
        }
    }

    public class AbstractSquare : AbstractShape
    {
        public double Side { get; set; }

        public AbstractSquare(double side) : base("Квадрат (абстрактний клас)")
        {
            Side = side;
        }

        public override double GetArea()
        {
            return Side * Side;
        }
    }
}