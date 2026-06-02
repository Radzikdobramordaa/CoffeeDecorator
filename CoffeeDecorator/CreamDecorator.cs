namespace CoffeeDecorator
{
    public class CreamDecorator : CoffeeDecorator
    {
        public CreamDecorator(ICoffee coffee)
            : base(coffee)
        {
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()}, cream";
        }

        public override decimal GetCost()
        {
            return base.GetCost() + 3.0m;
        }
    }
}