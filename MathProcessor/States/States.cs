using System;
using System.Collections.Generic;
using System.Text;
using FSMCalc.Processor;

namespace FSMCalc.Processor.States
{
    internal interface IMathState
    {
        void Execute(MathProcessor machine);
    }
}
