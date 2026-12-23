using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public class CalculatorService
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Subtract(int a, int b)
        {
            return a - b;
        }

        public int Divide(int a, int b)
        {
            return a / b; // namerno bez provere nule
        }

        public int Multiplay(int a, int b)
        {
            return a * b; 
        }

        public int Max(int a, int b)
        {
            return a > b ? a : b; 
        }


    }
}
