using System;

namespace Lab8ClassLibrary
{
    public class Lorry : Vehicle
    {
        private double loadCapacity;

        public double LoadCapacity
        {
            get { return loadCapacity; }
            set { loadCapacity = value; }
        }

        public Lorry() : base()
        {
            loadCapacity = 0;
        }

        public Lorry(string brand, double mileage, double loadCapacity) : base(brand, mileage)
        {
            this.loadCapacity = loadCapacity;
        }

        public Lorry(string brand, double mileage, double power, int cylinders, double loadCapacity)
            : base(brand, mileage, power, cylinders)
        {
            this.loadCapacity = loadCapacity;
        }

        public Lorry(Lorry other) : base(other)
        {
            this.loadCapacity = other.loadCapacity;
        }

        public void ChangeLoadCapacity(double newLoadCapacity)
        {
            loadCapacity = newLoadCapacity;
        }

        public override void ShowInfo()
        {
            Console.Write("[Вантажівка] ");
            base.ShowInfo();
            Console.WriteLine($"   Вантажопідйомність: {loadCapacity} т");
        }

        public override bool Equals(object? obj)
        {
            if (obj is Lorry other)
            {
                return base.Equals(other) && loadCapacity == other.loadCapacity;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), loadCapacity);
        }
    }
}