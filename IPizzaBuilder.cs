namespace PizzaBuilderDemo
{
    public interface IPizzaBuilder
    {
        void Reset();
        void SetDough(string type);
        void AddMeat(string meat);
        void AddCheese(string cheese);
        void AddVegetable(string veg);
        void AddSpice(string spice);
        Pizza GetPizza();
    }
}
