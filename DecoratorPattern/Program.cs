using DecoratorPattern.Beverages;
using DecoratorPattern.Condiments;

namespace DecoratorPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Beverage espresso = new Espresso();
            espresso.Size = Size.TALL;
            PrintBeverage(espresso);

            Beverage doppio = new Espresso();
            doppio.Size = Size.VENDI;
            doppio = new Espresso(espresso);
            PrintBeverage(doppio);

            Beverage lungo = new Espresso();
            lungo.Size = Size.GRANDE;
            lungo = new Water(lungo);
            PrintBeverage(lungo);

            Beverage macchiato = new Espresso();
            macchiato.Size = Size.TALL;
            macchiato = new MilkFoam(macchiato);
            PrintBeverage(macchiato);

            Beverage corette = new Espresso();
            corette.Size = Size.TALL;
            corette = new Liqour(corette);
            PrintBeverage (corette);

            Beverage conPanna = new Espresso();
            conPanna .Size = Size.TALL;
            conPanna = new Whip(conPanna);
            PrintBeverage(conPanna);

            Beverage cappucinno = new Espresso();
            cappucinno .Size = Size.TALL;
            cappucinno = new SteamedMilk(cappucinno);
            cappucinno = new MilkFoam (cappucinno);
            PrintBeverage(cappucinno);

            Beverage americano = new Espresso();
            americano .Size = Size.TALL;
            americano = new Water(americano);
            americano = new Water(americano);
            PrintBeverage(americano);

            Beverage CaffeLatte = new Espresso();
            CaffeLatte .Size = Size.TALL;
            CaffeLatte = new SteamedMilk(CaffeLatte);
            CaffeLatte = new SteamedMilk(CaffeLatte);
            CaffeLatte = new MilkFoam(CaffeLatte);
            PrintBeverage (CaffeLatte);

            Beverage FlatWhite = new Espresso();
            FlatWhite .Size = Size.TALL;
            FlatWhite = new SteamedMilk(FlatWhite);
            FlatWhite = new SteamedMilk(FlatWhite);
            PrintBeverage(CaffeLatte);

            Beverage Romana = new Espresso();
            Romana .Size = Size.TALL;
            Romana = new Lemon(Romana);
            PrintBeverage(Romana);

            Beverage Morocchino = new Espresso();
            Morocchino .Size = Size.TALL;
            Morocchino = new Chocolate(Morocchino);
            Morocchino = new MilkFoam(Morocchino);
            PrintBeverage(Morocchino);

            Beverage Mocha = new Espresso();
            Mocha .Size = Size.TALL;
            Mocha = new Chocolate(Mocha);
            Mocha = new SteamedMilk(Mocha);
            Mocha = new Whip(Mocha);
            PrintBeverage(Mocha);

            Beverage Bicerin = new Espresso();
            Bicerin .Size = Size.TALL;
            Bicerin = new BlackChocolate(Bicerin);
            Bicerin = new WhiteChocolate(Bicerin);
            Bicerin = new Whip(Bicerin);
            PrintBeverage(Bicerin);

            Beverage Breve = new Espresso();
            Breve .Size = Size.TALL;
            Breve = new MilkFoam(Breve);
            Breve = new HalfMilk(Breve);
            PrintBeverage(Breve);

            Beverage RafCoffee = new Espresso();
            RafCoffee .Size = Size.TALL;
            RafCoffee = new VanillaSugar(RafCoffee);
            RafCoffee = new Cream(RafCoffee);
            PrintBeverage(RafCoffee);

            Beverage MeadRaf = new Espresso();
            MeadRaf .Size = Size.TALL;
            MeadRaf = new Honey(MeadRaf);
            MeadRaf = new Cream(MeadRaf);
            PrintBeverage(MeadRaf);

            Beverage Galao = new Espresso();
            Galao .Size = Size.TALL;
            Galao = new MilkFoam(Galao);
            Galao = new MilkFoam(Galao);
            PrintBeverage(Galao);

            Beverage CaffeAffogato = new Espresso();
            CaffeAffogato.Size = Size.TALL;
            CaffeAffogato = new Espresso(CaffeAffogato);
            CaffeAffogato = new IceCream(CaffeAffogato);
            PrintBeverage(CaffeAffogato);

            Beverage ViennaCoffe = new Espresso();
            ViennaCoffe .Size = Size.TALL;
            ViennaCoffe = new Espresso(ViennaCoffe);
            ViennaCoffe = new Whip(ViennaCoffe);
            ViennaCoffe = new Whip(ViennaCoffe);
            PrintBeverage (ViennaCoffe);

            Beverage glace = new Espresso();
            glace .Size = Size.TALL;
            glace = new IceCream (glace);
            PrintBeverage (glace);

            Beverage ChocolateMilk = new Chocolate();
            ChocolateMilk .Size = Size.TALL;
            ChocolateMilk = new Milk(ChocolateMilk);
            ChocolateMilk = new Milk (ChocolateMilk);
            PrintBeverage(ChocolateMilk);

            Beverage DemiCreme = new Espresso();
            DemiCreme .Size = Size.TALL;
            DemiCreme = new Espresso(DemiCreme);
            DemiCreme = new Cream(DemiCreme);
            DemiCreme = new Cream (DemiCreme);
            PrintBeverage (DemiCreme);

            Beverage LatteMacchiato = new Espresso();
            LatteMacchiato .Size = Size.TALL;
            LatteMacchiato = new SteamedMilk (LatteMacchiato);
            LatteMacchiato = new SteamedMilk (LatteMacchiato);
            LatteMacchiato = new MilkFoam (LatteMacchiato);
            PrintBeverage(LatteMacchiato);

            Beverage Freddo = new Espresso ();
            Freddo .Size = Size.TALL;
            Freddo = new Liqour(Freddo);
            Freddo = new Ice(Freddo);
            PrintBeverage (Freddo);
            
            Beverage Frappuccino = new Espresso ();
            Frappuccino .Size = Size.TALL;
            Frappuccino = new Ice (Frappuccino);
            Frappuccino = new SteamedMilk (Frappuccino);
            Frappuccino = new Whip(Frappuccino);
            PrintBeverage (Frappuccino);

            Beverage CaramelFrappuccino = new Espresso ();
            CaramelFrappuccino.Size = Size.TALL;
            CaramelFrappuccino = new Ice (CaramelFrappuccino);
            CaramelFrappuccino = new SteamedMilk (CaramelFrappuccino);
            CaramelFrappuccino = new Cream(CaramelFrappuccino);
            CaramelFrappuccino = new Syrup(CaramelFrappuccino);
            PrintBeverage(CaramelFrappuccino);

            Beverage Frappe = new Espresso ();
            Frappe .Size = Size.TALL;
            Frappe = new SteamedMilk (Frappe);
            Frappe = new SteamedMilk (Frappe);
            Frappe = new IceCream (Frappe);
            PrintBeverage (Frappe);

            Beverage IrishCoffe = new Espresso ();
            IrishCoffe .Size = Size.TALL;
            IrishCoffe = new Espresso (IrishCoffe);
            IrishCoffe = new Whiskey(IrishCoffe);
            IrishCoffe = new Whip (IrishCoffe);
            PrintBeverage (IrishCoffe);

        }

        static void PrintBeverage(Beverage beverage)
        {
            Console.WriteLine(beverage.GetDescription() + " $" +  beverage.cost().ToString("#.##"));
        }
    }
}