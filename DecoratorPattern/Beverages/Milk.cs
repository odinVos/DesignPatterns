using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Beverages
{
    class Milk : Beverage
    {
        public Milk(Beverage beverage = null)
        {
            description = "Milk";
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
                        return 0.99 + baseBeverage.cost();
                    case Size.GRANDE:
                        return 1.49 + baseBeverage.cost();
                    case Size.VENDI:
                        return 1.99 + baseBeverage.cost();

                }
                return 0.49 + baseBeverage.cost();
            }

            switch (this.Size)
            {
                case Size.TALL:
                    return 1.39;
                case Size.GRANDE:
                    return 1.49;
                case Size.VENDI:
                    return 2.39;

            }
            return 0.69;
        }
    }
}
