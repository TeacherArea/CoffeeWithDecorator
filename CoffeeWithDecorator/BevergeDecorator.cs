using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeWithDecorator
{
    internal abstract class BeverageDecorator : Beverage
    {
        protected Beverage _beverage;

        public BeverageDecorator(Beverage beverage)
        {
            _beverage = beverage;
        }

        public override double GetPrice() => _beverage.GetPrice();
        public override string GetDescription() => _beverage.GetDescription();
    }
}
