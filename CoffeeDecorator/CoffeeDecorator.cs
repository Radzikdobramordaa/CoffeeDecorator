namespace CoffeeDecorator
{
    public abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee coffee;

        protected CoffeeDecorator(ICoffee coffee)
        {
            this.coffee = coffee;
        }

        public virtual string GetDescription()
        {
            return coffee.GetDescription();
        }

        public virtual decimal GetCost()
        {
            return coffee.GetCost();
        }
    }
}