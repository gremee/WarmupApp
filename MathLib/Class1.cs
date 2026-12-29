using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MathLib
{
    public class Calculator
    {
        public double Divide(double a, double b)
        {
            if (b == 0) throw new DivideByZeroException("На ноль делить нельзя!");
            return a / b;
        }
    }
}
