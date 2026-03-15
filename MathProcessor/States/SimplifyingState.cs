using FSMCalc.Enums;
using FSMCalc.Parser.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSMCalc.Processor.States
{
    internal class SimplifyingState : IMathState
    {
        void IMathState.Execute(MathProcessor machine)
        {
            if (machine.CurrentOperation.isReady)
            {
                //var (index, result, offset, range) = machine.CurrentOperation;

                //int startIdx = (range == 3) ? idx - 1 : idx;
                machine.Tokens.RemoveRange(machine.CurrentOperation.Index + machine.CurrentOperation.Offset, machine.CurrentOperation.Range);
                machine.Tokens.Insert(machine.CurrentOperation.Index + machine.CurrentOperation.Offset, new NumberToken(machine.CurrentOperation.Result));
                machine.ChangePriority(Precedence.Prefix);
            }

            machine.CurrentExpression = string.Join("", machine.Tokens.Select(x => x.ToString()));
            machine.CurrentOperation = new MathOp();
            

            // Возвращаемся в поиск
            machine.TransitionTo(MathProcessor.Scanning);
        }
    }
}
