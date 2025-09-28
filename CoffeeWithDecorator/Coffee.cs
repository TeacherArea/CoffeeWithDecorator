using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeWithDecorator
{
    internal class Coffee : Beverage
    {
        public override double GetPrice() => 38.50;
        public override string GetDescription()
        {
            return "Coffee";
        }
    }
}
