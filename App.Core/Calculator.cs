using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Core
{
    public class Calculator
    {
        public int Sum(int a, int b) => a + b;
        public int Sub(int a, int b) => a - b;
        public int Mul(int a, int b) => a * b;
        public int Div(int a, int b)
        {
            if (b == 0) throw new DivideByZeroException("Divisor não pode ser zero."); return a / b;
        }

    }
}
