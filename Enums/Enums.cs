using System;
using System.Collections.Generic;
using System.Text;

namespace FSMCalc.Enums
{
    public enum Sign
    {
        PLUS,
        MINUS,
        DIVIDER,
        MULTIPLIER,
    }
    public enum GroupDirection
    {
        OPEN,
        CLOSED,
    }
    enum FState
    {
        ALLOW_CALCULATIONS,
        DENY_CALCULATION
    }

    enum Priority
    {
        HI,
        MEDIUM,
        LOW,
    }

    public enum Precedence
    {
        Lowest = 0,
        Sum = 10,       // + -
        Product = 20,   // * /
        Prefix = 40,    // - (унарный)
        Call = 30       // ( )
    }

}
