using FSMCalc.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSMCalc.Parser.Tokens
{
    internal class GroupToken : IToken
    {
        public GroupDirection direction;
        public GroupToken(string i)
        {
            direction = i switch
            {
                "(" => GroupDirection.OPEN,
                ")" => GroupDirection.CLOSED,

                _ => throw new Exception(),
            };
        }

        public override string ToString()
        {
            return direction switch
            {
                GroupDirection.OPEN => "(",
                GroupDirection.CLOSED => ")",

                _ => throw new Exception(),
            };
        }

    }
}
