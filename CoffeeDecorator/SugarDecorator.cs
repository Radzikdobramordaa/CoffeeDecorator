namespace CoffeeDecorator
{
    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee)
            : base(coffee)
        {
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()}, sugar";
        }

        public override decimal GetCost()
        {
            return base.GetCost() + 1.0m;
        }
    }
}