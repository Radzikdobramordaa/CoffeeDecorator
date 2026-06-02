namespace CoffeeDecorator
{
    public class SimpleCoffee : ICoffee
    {
        public string GetDescription()
        {
            return "Coffee";
        }

        public decimal GetCost()
        {
            return 10.0m;
        }
    }
}