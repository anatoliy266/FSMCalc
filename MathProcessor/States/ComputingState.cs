using FSMCalc.Enums;
using FSMCalc.Parser.Tokens;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace FSMCalc.Processor.States
{
    internal class ComputingState : IMathState
    {
        void IMathState.Execute(MathProcessor machine)
        {
            var token = machine.Tokens[machine.CurrentOperation.Index];

            bool hasRightNumber = machine.CurrentOperation.Index + 1 < machine.Tokens.Count && machine.Tokens[machine.CurrentOperation.Index + 1] is NumberToken;
            // Проверяем соседа слева (для бинарных операций)
            bool hasLeftNumber = machine.CurrentOperation.Index - 1 >= 0 && machine.Tokens[machine.CurrentOperation.Index - 1] is NumberToken;
            bool hasPrefix = machine.CurrentOperation.Index == 0 || machine.Tokens[machine.CurrentOperation.Index - 1] is SignToken or GroupToken { direction: GroupDirection.OPEN };

            if (hasRightNumber)
            {
                var right = (NumberToken)machine.Tokens[machine.CurrentOperation.Index + 1];

                (double res, int offset, int range) calculation = token switch
                {
                    // БИНАРНЫЕ (нужны оба числа)
                    SignToken { sign: Sign.MULTIPLIER } when hasLeftNumber => (((NumberToken)machine.Tokens[machine.CurrentOperation.Index - 1]).val * right.val, -1, 3),
                    SignToken { sign: Sign.DIVIDER } when hasLeftNumber => (((NumberToken)machine.Tokens[machine.CurrentOperation.Index - 1]).val / right.val, -1, 3),
                    SignToken { sign: Sign.PLUS } when hasLeftNumber => (((NumberToken)machine.Tokens[machine.CurrentOperation.Index - 1]).val + right.val, -1, 3),
                    // БИНАРНЫЙ МИНУС (есть число слева)
                    SignToken { sign: Sign.MINUS } when hasLeftNumber => (((NumberToken)machine.Tokens[machine.CurrentOperation.Index - 1]).val - right.val, -1, 3),
                    // УНАРНЫЙ МИНУС (нет числа слева: начало строки или после скобки)
                    SignToken { sign: Sign.MINUS } when !hasLeftNumber && hasPrefix => (-right.val, 0, 2),
                    GroupToken { direction: GroupDirection.OPEN } => (right.val, 0, 3),
                    _ => (double.NaN, 0, 0) // Если условие не подошло, результат - "не число"
                };

                // Сохраняем только валидные вычисления
                if (!double.IsNaN(calculation.res))
                {
                    machine.CurrentOperation.Offset = calculation.offset;
                    machine.CurrentOperation.Range = calculation.range;
                    machine.CurrentOperation.Result = calculation.res;
                    machine.CurrentOperation.isReady = true;
                }
            }
            machine.TransitionTo(MathProcessor.Simplyfying);
        }
    }
}
