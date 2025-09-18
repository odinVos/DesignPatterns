using StrategyPattern.Ducks;
using StrategyPattern.Interfaces.FlyBehavior;
using StrategyPattern.Interfaces.QuackBehavior;
using StrategyPattern.Interfaces.SwimBehavior;

namespace StrategyPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Duck mallardDuck = new MallardDuck();
            mallardDuck.Display();
            mallardDuck.PerformQuack();
            mallardDuck.PerformFly();
            mallardDuck.PerformSwim();

            Duck redheadDuck = new RedheadDuck();
            redheadDuck.Display();
            redheadDuck.PerformQuack();
            redheadDuck.PerformFly();
            redheadDuck.PerformSwim();

            Duck decoyDuck = new DecoyDuck();
            decoyDuck.Display();
            decoyDuck.PerformQuack();
            decoyDuck.PerformFly();
            decoyDuck.PerformSwim();

            Duck rubberDuck = new RubberDuck();
            rubberDuck.Display() ;
            rubberDuck.PerformQuack();
            rubberDuck.PerformFly();
            rubberDuck.PerformSwim();

            Duck robotDuck = new RobotDuck();
            robotDuck.Display() ;
            robotDuck.PerformQuack();
            robotDuck.PerformFly();
            robotDuck.PerformSwim();

            //met setters
            mallardDuck.Display();
            mallardDuck.SetQuackBehavior(new MuteQuack());
            mallardDuck.SetFlyBehavior(new FlyNoWay());
            mallardDuck.SetSwimBehavior(new Sink());
            mallardDuck.PerformQuack();
            mallardDuck.PerformFly();
            mallardDuck.PerformSwim();

            redheadDuck.Display();
            redheadDuck.SetQuackBehavior(new MuteQuack());
            redheadDuck.SetFlyBehavior(new FlyNoWay());
            redheadDuck.SetSwimBehavior(new Sink());
            redheadDuck.PerformQuack();
            redheadDuck.PerformFly();
            redheadDuck.PerformSwim();

            decoyDuck.Display();
            decoyDuck.SetQuackBehavior(new MuteQuack());
            decoyDuck.SetFlyBehavior(new FlyNoWay());
            decoyDuck.SetSwimBehavior(new Sink());
            decoyDuck.PerformQuack();
            decoyDuck.PerformFly();
            decoyDuck.PerformSwim();

            rubberDuck.Display();
            rubberDuck.SetQuackBehavior(new MuteQuack());
            rubberDuck.SetFlyBehavior(new FlyNoWay());
            rubberDuck.SetSwimBehavior(new Sink());
            rubberDuck.PerformQuack();
            rubberDuck.PerformFly();
            rubberDuck.PerformSwim();

            robotDuck.Display();
            robotDuck.SetQuackBehavior(new MuteQuack());
            robotDuck.SetFlyBehavior(new FlyNoWay());
            robotDuck.SetSwimBehavior(new Sink());
            robotDuck.PerformQuack();
            robotDuck.PerformFly();
            robotDuck.PerformSwim();
        }   
    }
}