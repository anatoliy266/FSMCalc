using FSMCalc.Parser.Tokens;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace FSMCalc.Parser
{
    static class ExpressionParser
    {
        public static List<IToken> Parse(string expression)
        {
            var tokens = new List<IToken>();
            expression = expression.Trim().Replace(" ", "").Replace(",", ".");

            var pattern = @"(?<num>\d+(\.\d+)?)|(?<op>[\+\-\*\/])|(?<group>[\(\)])";
            var matches = Regex.Matches(expression, pattern);

            foreach (Match m in matches)
            {
                if (m.Groups["num"].Success)
                    tokens.Add(new NumberToken(m.Value));

                else if (m.Groups["op"].Success)
                    tokens.Add(new SignToken(m.Value)); // +, -, *, /

                else if (m.Groups["group"].Success)
                    tokens.Add(new GroupToken(m.Value)); // ()
            }
            return tokens;
        }
    }
}
