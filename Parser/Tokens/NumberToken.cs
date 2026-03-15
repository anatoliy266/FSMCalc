using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FSMCalc.Parser.Tokens
{
    internal class NumberToken : IToken
    {
        public double val;
        public NumberToken(string i)
        {
            val = double.Parse(i, CultureInfo.InvariantCulture);
        }

        public NumberToken(double i)
        {
            val = i;
        }
        public override string ToString()
        {
            return $"{val}";
        }
    }
}
