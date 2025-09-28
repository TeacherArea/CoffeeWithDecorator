using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeWithDecorator
{
    internal class MilkDecorator : BeverageDecorator
    {
        public MilkDecorator(Beverage beverage) : base(beverage)
        {
            _beverage = beverage;
        }
        public override double GetPrice() => _beverage.GetPrice() + 2.5;
        public override string GetDescription() => _beverage.GetDescription() + " + milk";

    }
}
