using System;

namespace SimpleClassLibrary
{
    public class Product
    {
        private string name;
        private double price;
        private Currency cost;
        private int quantity;
        private string producer;
        private double weight;
        private double shelfLifeDays;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Price
        {
            get { return price; }
            set { price = value; }
        }

        public Currency Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }

        public string Producer
        {
            get { return producer; }
            set { producer = value; }
        }

        public double Weight
        {
            get { return weight; }
            set { weight = value; }
        }

        public double ShelfLifeDays
        {
            get { return shelfLifeDays; }
            set { shelfLifeDays = value; }
        }

        public double ShelfLifeMonths
        {
            get { return shelfLifeDays / 30.0; }
            set { shelfLifeDays = value * 30.0; }
        }

        public double ShelfLifeYears
        {
            get { return shelfLifeDays / 365.0; }
            set { shelfLifeDays = value * 365.0; }
        }

        public Product()
        {
            name = "Невідомо";
            price = 0;
            cost = new Currency();
            quantity = 0;
            producer = "Невідомо";
            weight = 0;
            shelfLifeDays = 0;
        }

        public Product(string name, double price, Currency cost, int quantity, string producer, double weight, double shelfLifeDays)
        {
            this.name = name;
            this.price = price;
            this.cost = new Currency(cost);
            this.quantity = quantity;
            this.producer = producer;
            this.weight = weight;
            this.shelfLifeDays = shelfLifeDays;
        }

        public Product(string name, double price, Currency cost, int quantity, string producer, double weight)
        {
            this.name = name;
            this.price = price;
            this.cost = new Currency(cost);
            this.quantity = quantity;
            this.producer = producer;
            this.weight = weight;
            this.shelfLifeDays = 0;
        }

        public Product(string name, double price, Currency cost)
        {
            this.name = name;
            this.price = price;
            this.cost = new Currency(cost);
            this.quantity = 1;
            this.producer = "Невідомо";
            this.weight = 0;
            this.shelfLifeDays = 0;
        }

        public Product(Product other)
        {
            this.name = other.name;
            this.price = other.price;
            this.cost = new Currency(other.cost);
            this.quantity = other.quantity;
            this.producer = other.producer;
            this.weight = other.weight;
            this.shelfLifeDays = other.shelfLifeDays;
        }

        public double GetPriceInUAH()
        {
            return price * cost.ExRate;
        }

        public double GetWeightInPounds()
        {
            return weight * 2.20462;
        }

        public override string ToString()
        {
            return $"Товар: {name} | Ціна: {price} {cost} | Кількість: {quantity} | Виробник: {producer} | Вага: {weight} кг | Термін придатності: {shelfLifeDays:F2} діб";
        }
    }
}