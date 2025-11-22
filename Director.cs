namespace PizzaBuilderDemo
{
    public class Director
    {
        private IPizzaBuilder _builder;

        public Director(IPizzaBuilder builder)
        {
            _builder = builder;
        }

        public void ConstructMargherita()
        {
            _builder.Reset();
            _builder.SetDough("thin");
            _builder.AddCheese("Mozzarella");
            _builder.AddSpice("Basil");
        }

        public void ConstructMeatLovers()
        {
            _builder.Reset();
            _builder.SetDough("classic");
            _builder.AddMeat("Pepperoni");
            _builder.AddMeat("Ham");
            _builder.AddCheese("Mozzarella");
            _builder.AddSpice("Oregano");
        }

        public void ConstructVeggie()
        {
            _builder.Reset();
            _builder.SetDough("thin");
            _builder.AddCheese("Mozzarella");
            _builder.AddVegetable("Bell Pepper");
            _builder.AddVegetable("Onion");
            _builder.AddVegetable("Mushroom");
            _builder.AddSpice("Oregano");
        }
    }
}
