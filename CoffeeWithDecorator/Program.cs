namespace CoffeeWithDecorator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Beverage aCoffee = new Coffee();

            Console.WriteLine($"Order: {aCoffee.GetDescription()}. Price: {aCoffee.GetPrice()}");

            aCoffee = new MilkDecorator(aCoffee);

            Console.WriteLine($"Order: {aCoffee.GetDescription()}. Price: {aCoffee.GetPrice()}");
        }
    }
}
