using System;

namespace Lab8ClassLibrary
{
    public class Car : Vehicle
    {
        private int passengersCount;

        public int PassengersCount
        {
            get { return passengersCount; }
            set { passengersCount = value; }
        }

        public Car() : base()
        {
            passengersCount = 4;
        }

        public Car(string brand, double mileage, int passengersCount) : base(brand, mileage)
        {
            this.passengersCount = passengersCount;
        }

        public Car(string brand, double mileage, double power, int cylinders, int passengersCount)
            : base(brand, mileage, power, cylinders)
        {
            this.passengersCount = passengersCount;
        }

        public Car(Car other) : base(other)
        {
            this.passengersCount = other.passengersCount;
        }

        public void ChangePassengersCount(int newPassengersCount)
        {
            passengersCount = newPassengersCount;
        }

        public override void ShowInfo()
        {
            Console.Write("[Легковий автомобіль] ");
            base.ShowInfo();
            Console.WriteLine($"   Кількість пасажирів: {passengersCount}");
        }

        public override bool Equals(object? obj)
        {
            if (obj is Car other)
            {
                return base.Equals(other) && passengersCount == other.passengersCount;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), passengersCount);
        }
    }
}