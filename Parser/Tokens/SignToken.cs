using FSMCalc.Enums;
using System;
using System.Collections.Generic;
using System.Text;



namespace FSMCalc.Parser.Tokens
{
    internal class SignToken : IToken
    {
        public Sign sign;
        public SignToken(string i)
        {
            sign = i switch
            {
                "+" => Sign.PLUS,
                "-" => Sign.MINUS,
                "/" => Sign.DIVIDER,
                "*" => Sign.MULTIPLIER,
                _ => throw new Exception(),
            };
        }


        public override string ToString()
        {
            return sign switch
            {
                Sign.PLUS => "+",
                Sign.MINUS => "-",
                Sign.DIVIDER => "/",
                Sign.MULTIPLIER => "*",
                _ => throw new Exception(),
            };
        }
    }
}
