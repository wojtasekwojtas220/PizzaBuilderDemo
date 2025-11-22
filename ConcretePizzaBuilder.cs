namespace PizzaBuilderDemo
{
    public class ConcretePizzaBuilder : IPizzaBuilder
    {
        private Pizza _pizza;

        public ConcretePizzaBuilder()
        {
            _pizza = new Pizza();
        }

        public void Reset()
        {
            _pizza = new Pizza();
        }

        public void SetDough(string type)
        {
            _pizza.AddDough(type);
        }

        public void AddMeat(string meat)
        {
            _pizza.AddMeat(meat);
        }

        public void AddCheese(string cheese)
        {
            _pizza.AddCheese(cheese);
        }

        public void AddVegetable(string veg)
        {
            _pizza.AddVegetable(veg);
        }

        public void AddSpice(string spice)
        {
            _pizza.AddSpice(spice);
        }

        public Pizza GetPizza()
        {
            var result = _pizza;
            Reset(); // przygotuj builder do kolejnej konstrukcji
            return result;
        }
    }
}
