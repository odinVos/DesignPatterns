using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Beverages
{
    internal class Espresso : Beverage
    {
        public Espresso(Beverage beverage = null)
        {
            description = "Espresso";
            this.baseBeverage = beverage;
        
        }
        public override string GetDescription()
        {
            if (baseBeverage != null)
            {
                return baseBeverage.GetDescription() + ", " + description;
            }
            return description;
        }
        public override double cost()
        {
            if (baseBeverage != null)
            {
                switch (this.Size)
                {
                    case Size.TALL:
                        return 2.99 + baseBeverage.cost();
                    case Size.GRANDE:
                        return 3.99 + baseBeverage.cost();
                    case Size.VENDI:
                        return 4.99 + baseBeverage.cost();

                }
                return 1.99 + baseBeverage.cost();
            }

            switch (this.Size)
            {
                case Size.TALL:
                    return 2.99;
                case Size.GRANDE:
                    return 3.99;
                case Size.VENDI:
                    return 4.99;

            }
            return 1.99;
        }
    }
}
