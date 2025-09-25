using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecoratorPattern.Beverages
{
    class HalfMilk : Beverage
    {
        public HalfMilk(Beverage beverage = null)
        {
            description = "HalfMilk";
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
                        return 0.49 + baseBeverage.cost();
                    case Size.GRANDE:
                        return 0.99 + baseBeverage.cost();
                    case Size.VENDI:
                        return 1.49 + baseBeverage.cost();

                }
                return 0.25 + baseBeverage.cost();
            }

            switch (this.Size)
            {
                case Size.TALL:
                    return 0.49;
                case Size.GRANDE:
                    return 0.99;
                case Size.VENDI:
                    return 1.49;

            }
            return 0.25;
        }
    }
}
