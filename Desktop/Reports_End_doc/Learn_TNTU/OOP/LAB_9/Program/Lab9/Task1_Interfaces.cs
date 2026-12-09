using System;

namespace Lab9
{
    public interface IShape
    {
        double GetArea();
    }

    public class Circle : IShape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public double GetArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override string ToString()
        {
            return $"Коло (радіус = {Radius}) -> Площа: {GetArea():F2}";
        }
    }

    public class Triangle : IShape
    {
        public double BaseLength { get; set; }
        public double Height { get; set; }

        public Triangle(double baseLength, double height)
        {
            BaseLength = baseLength;
            Height = height;
        }

        public double GetArea()
        {
            return 0.5 * BaseLength * Height;
        }

        public override string ToString()
        {
            return $"Трикутник (основа = {BaseLength}, висота = {Height}) -> Площа: {GetArea():F2}";
        }
    }

    public class Square : IShape
    {
        public double Side { get; set; }

        public Square(double side)
        {
            Side = side;
        }

        public double GetArea()
        {
            return Side * Side;
        }

        public override string ToString()
        {
            return $"Квадрат (сторона = {Side}) -> Площа: {GetArea():F2}";
        }
    }
}