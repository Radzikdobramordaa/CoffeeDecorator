namespace CoffeeDecorator
{
    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee)
            : base(coffee)
        {
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()}, milk";
        }

        public override decimal GetCost()
        {
            return base.GetCost() + 2.0m;
        }
    }
}