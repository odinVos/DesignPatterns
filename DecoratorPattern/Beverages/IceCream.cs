using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Beverages
{
    class IceCream : Beverage
    {
        public IceCream(Beverage beverage = null)
        {
            description = "IceCream";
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
                        return 1.39 + baseBeverage.cost();
                    case Size.GRANDE:
                        return 3.09 + baseBeverage.cost();
                    case Size.VENDI:
                        return 3.89 + baseBeverage.cost();

                }
                return 0.69 + baseBeverage.cost();
            }

            switch (this.Size)
            {
                case Size.TALL:
                    return 1.59;
                case Size.GRANDE:
                    return 3.19;
                case Size.VENDI:
                    return 3.99;

            }
            return 0.79;
        }
    }
}
