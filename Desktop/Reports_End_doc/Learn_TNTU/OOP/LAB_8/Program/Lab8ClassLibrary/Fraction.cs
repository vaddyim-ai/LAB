using System;

namespace Lab8ClassLibrary
{
    public class Fraction
    {
        private int numerator;
        private int denominator;

        public int Numerator
        {
            get { return numerator; }
            set
            {
                numerator = value;
                Simplify();
            }
        }

        public int Denominator
        {
            get { return denominator; }
            set
            {
                if (value == 0)
                    throw new DivideByZeroException("Знаменник не може дорівнювати нулю.");
                denominator = value;
                Simplify();
            }
        }

        public Fraction()
        {
            numerator = 0;
            denominator = 1;
        }

        public Fraction(int numerator)
        {
            this.numerator = numerator;
            this.denominator = 1;
        }

        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("Знаменник не може дорівнювати нулю.");

            this.numerator = numerator;
            this.denominator = denominator;
            Simplify();
        }

        public Fraction(Fraction other)
        {
            this.numerator = other.numerator;
            this.denominator = other.denominator;
        }

        private static int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        public void Simplify()
        {
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            if (numerator == 0)
            {
                denominator = 1;
                return;
            }

            int gcd = GCD(Math.Abs(numerator), Math.Abs(denominator));
            numerator /= gcd;
            denominator /= gcd;
        }

        public static Fraction operator +(Fraction a)
        {
            return new Fraction(a.numerator, a.denominator);
        }

        public static Fraction operator -(Fraction a)
        {
            return new Fraction(-a.numerator, a.denominator);
        }

        public static Fraction operator +(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.denominator + b.numerator * a.denominator,
                a.denominator * b.denominator
            );
        }

        public static Fraction operator -(Fraction a, Fraction b)
        {
            return new Fraction(
                a.numerator * b.denominator - b.numerator * a.denominator,
                a.denominator * b.denominator
            );
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            return new Fraction(a.numerator * b.numerator, a.denominator * b.denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.numerator == 0)
                throw new DivideByZeroException("Ділення на нульовий дріб.");

            return new Fraction(a.numerator * b.denominator, a.denominator * b.numerator);
        }

        public static bool operator ==(Fraction? a, Fraction? b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.numerator == b.numerator && a.denominator == b.denominator;
        }

        public static bool operator !=(Fraction? a, Fraction? b)
        {
            return !(a == b);
        }

        public static bool operator >(Fraction a, Fraction b)
        {
            return (long)a.numerator * b.denominator > (long)b.numerator * a.denominator;
        }

        public static bool operator <(Fraction a, Fraction b)
        {
            return (long)a.numerator * b.denominator < (long)b.numerator * a.denominator;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return (long)a.numerator * b.denominator >= (long)b.numerator * a.denominator;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return (long)a.numerator * b.denominator <= (long)b.numerator * a.denominator;
        }

        public static implicit operator double(Fraction a)
        {
            return (double)a.numerator / a.denominator;
        }

        public override bool Equals(object? obj)
        {
            if (obj is Fraction other)
            {
                return this == other;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(numerator, denominator);
        }

        public override string ToString()
        {
            return $"{numerator}/{denominator}";
        }
    }
}