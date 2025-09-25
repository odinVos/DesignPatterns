
using DecoratorPattern.Beverages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Condiments
{
    class MilkFoam : CondimentDecorator
    {
        public MilkFoam(Beverage beverage)
        {
            this.baseBeverage = beverage;
        }
        public override double cost()
        {
            switch (this.Size)
            {
                case Size.TALL:
                    return 0.25 + baseBeverage.cost();
                case Size.GRANDE:
                    return 0.50 + baseBeverage.cost();
                case Size.VENDI:
                    return 0.75 + baseBeverage.cost();

            }
            return 0.25 + baseBeverage.cost();
        }

        public override string GetDescription()
        {
            return baseBeverage.GetDescription() + ", MilkFoam";
        }
    }
}
