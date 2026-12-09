using System;

namespace Lab10
{
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string Producer { get; set; }
        public double Weight { get; set; }

        public Product(string name, double price, int quantity, string producer, double weight)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
            Producer = producer;
            Weight = weight;
        }

        public override string ToString()
        {
            return $"{Name} ({Producer}) | Ціна: {Price} грн | К-сть: {Quantity} шт | Вага: {Weight} кг";
        }
    }
}