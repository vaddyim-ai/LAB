using System;

namespace Lab8ClassLibrary
{
    public class Vehicle : IComparable<Vehicle>
    {
        private string brand;
        private double mileage;
        private double power;
        private int cylinders;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public double Mileage
        {
            get { return mileage; }
            set { mileage = value; }
        }

        public double Power
        {
            get { return power; }
            set { power = value; }
        }

        public int Cylinders
        {
            get { return cylinders; }
            set { cylinders = value; }
        }

        public Vehicle()
        {
            brand = "Невідомо";
            mileage = 0;
            power = 0;
            cylinders = 4;
        }

        public Vehicle(string brand, double mileage)
        {
            this.brand = brand;
            this.mileage = mileage;
            this.power = 100;
            this.cylinders = 4;
        }

        public Vehicle(string brand, double mileage, double power, int cylinders)
        {
            this.brand = brand;
            this.mileage = mileage;
            this.power = power;
            this.cylinders = cylinders;
        }

        public Vehicle(Vehicle other)
        {
            this.brand = other.brand;
            this.mileage = other.mileage;
            this.power = other.power;
            this.cylinders = other.cylinders;
        }

        public void ChangePower(double newPower)
        {
            power = newPower;
        }

        public void ChangeMileage(double newMileage)
        {
            mileage = newMileage;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Марка: {brand} | Пробіг: {mileage} км | Потужність: {power} к.с. | Циліндрів: {cylinders}");
        }

        public int CompareTo(Vehicle? other)
        {
            if (other == null) return 1;
            return power.CompareTo(other.power);
        }

        public override bool Equals(object? obj)
        {
            if (obj is Vehicle other)
            {
                return brand == other.brand &&
                       mileage == other.mileage &&
                       power == other.power &&
                       cylinders == other.cylinders;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(brand, mileage, power, cylinders);
        }
    }
}