using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaBuilderDemo
{
    public class Pizza
    {
        public string Dough { get; private set; } = "unspecified";
        public List<string> Meats { get; } = new List<string>();
        public List<string> Cheeses { get; } = new List<string>();
        public List<string> Vegetables { get; } = new List<string>();
        public List<string> Spices { get; } = new List<string>();

        public void AddDough(string dough)
        {
            if (!string.IsNullOrWhiteSpace(dough)) Dough = dough;
        }

        public void AddMeat(string meat)
        {
            if (!string.IsNullOrWhiteSpace(meat)) Meats.Add(meat);
        }

        public void AddCheese(string cheese)
        {
            if (!string.IsNullOrWhiteSpace(cheese)) Cheeses.Add(cheese);
        }

        public void AddVegetable(string veg)
        {
            if (!string.IsNullOrWhiteSpace(veg)) Vegetables.Add(veg);
        }

        public void AddSpice(string spice)
        {
            if (!string.IsNullOrWhiteSpace(spice)) Spices.Add(spice);
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Dough: {Dough}");
            if (Meats.Count > 0) sb.AppendLine($"Meats: {string.Join(", ", Meats)}");
            if (Cheeses.Count > 0) sb.AppendLine($"Cheeses: {string.Join(", ", Cheeses)}");
            if (Vegetables.Count > 0) sb.AppendLine($"Vegetables: {string.Join(", ", Vegetables)}");
            if (Spices.Count > 0) sb.AppendLine($"Spices: {string.Join(", ", Spices)}");
            return sb.ToString().TrimEnd();
        }
    }
}
