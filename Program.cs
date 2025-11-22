using System;

namespace PizzaBuilderDemo
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== Pizza Builder Demo ===\n");

            var builder = new ConcretePizzaBuilder();
            var director = new Director(builder);

            // 1) Director buduje Margheritę
            director.ConstructMargherita();
            var margherita = builder.GetPizza();
            Console.WriteLine("Margherita built by Director:");
            Console.WriteLine(margherita);
            Console.WriteLine(new string('-', 40));

            // 2) Director buduje Meat Lovers
            director.ConstructMeatLovers();
            var meatLovers = builder.GetPizza();
            Console.WriteLine("Meat Lovers built by Director:");
            Console.WriteLine(meatLovers);
            Console.WriteLine(new string('-', 40));

            // 3) Client używa buildera bez Director (krok po kroku)
            builder.SetDough("stuffed");
            builder.AddCheese("Cheddar");
            builder.AddMeat("Bacon");
            builder.AddVegetable("Spinach");
            builder.AddSpice("Chili Flakes");
            var customPizza = builder.GetPizza();
            Console.WriteLine("Custom pizza assembled by Client:");
            Console.WriteLine(customPizza);
            Console.WriteLine(new string('-', 40));

            // 4) Pokaż, że builder został zresetowany po GetPizza()
            Console.WriteLine("Builder after GetPizza(), building a quick Veggie via Director:");
            director.ConstructVeggie();
            var veggie = builder.GetPizza();
            Console.WriteLine(veggie);
            Console.WriteLine(new string('-', 40));

            Console.WriteLine("Demo finished. Naciśnij dowolny klawisz aby zakończyć...");
            Console.ReadKey();
        }
    }
}
