namespace CoffeeDecorator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-----Coffee-XYZ-----\n");

            ICoffee coffee1 = new SimpleCoffee();

            Console.WriteLine("Order 1");
            Console.WriteLine($"Descriptio: {coffee1.GetDescription()}");
            Console.WriteLine($"Cost: {coffee1.GetCost()}\n");
            ICoffee coffee2 = new MilkDecorator(new SugarDecorator(new SimpleCoffee()));

            Console.WriteLine("Order 2");
            Console.WriteLine($"Descriptio: {coffee2.GetDescription()}");
            Console.WriteLine($"Cost: {coffee2.GetCost()}\n");
            ICoffee coffee3 = new CreamDecorator(new MilkDecorator( new SugarDecorator(new SimpleCoffee())));

            Console.WriteLine("Order 3");
            Console.WriteLine($"Descriptio: {coffee3.GetDescription()}");
            Console.WriteLine($"Cost: {coffee3.GetCost()}");

            Console.WriteLine("\n-----Coffee-XYZ-----\n");
        }
    }
}