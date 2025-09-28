using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeWithDecorator
{
    internal class SugarDecorator : BeverageDecorator
    {
        public SugarDecorator(Beverage beverage) : base(beverage) 
        {
            _beverage = beverage;
        }
        public override double GetPrice() => _beverage.GetPrice() + 0;
        public override string GetDescription() => _beverage.GetDescription() + " + sugar";
    }
}
