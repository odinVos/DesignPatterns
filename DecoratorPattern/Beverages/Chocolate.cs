using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Beverages
{
    class Chocolate : Beverage
    {
        public Chocolate(Beverage beverage = null)
        {
            description = "Chocolate";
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
                        return 1.99 + baseBeverage.cost();
                    case Size.GRANDE:
                        return 2.99 + baseBeverage.cost();
                    case Size.VENDI:
                        return 3.99 + baseBeverage.cost();

                }
                return 0.99 + baseBeverage.cost();
            }

            switch (this.Size)
            {
                case Size.TALL:
                    return 1.99;
                case Size.GRANDE:
                    return 2.99;
                case Size.VENDI:
                    return 3.99;

            }
            return 0.99;
        }
    }
}
