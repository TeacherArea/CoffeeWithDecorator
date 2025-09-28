using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoffeeWithDecorator
{
    internal abstract class Beverage
    {
        public abstract double GetPrice();
        public abstract string GetDescription();
    }
}
