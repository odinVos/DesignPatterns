using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Beverages
{
    class Whiskey : Beverage
    {
        public Whiskey(Beverage beverage = null)
        {
            description = "Whiskey";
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
                        return 3.99 + baseBeverage.cost();
                    case Size.GRANDE:
                        return 4.99 + baseBeverage.cost();
                    case Size.VENDI:
                        return 5.99 + baseBeverage.cost();

                }
                return 2.99 + baseBeverage.cost();
            }

            switch (this.Size)
            {
                case Size.TALL:
                    return 3.99;
                case Size.GRANDE:
                    return 4.99;
                case Size.VENDI:
                    return 5.99;

            }
            return 2.99;
        }
    }
}
