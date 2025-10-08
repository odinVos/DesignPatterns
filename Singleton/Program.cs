namespace Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ChocolateBoiler boiler = ChocolateBoiler.GetInstance();
            boiler.fill();
            boiler.drain();
            boiler.fill();
            boiler.boil();
            boiler.drain();
            boiler.fill();
            ChocolateBoiler boiler2 = ChocolateBoiler.GetInstance();
            boiler2.fill();
            boiler.boil();
        }
    }
}