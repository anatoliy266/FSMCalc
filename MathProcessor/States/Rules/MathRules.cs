using FSMCalc.Enums;
using FSMCalc.Parser.Tokens;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSMCalc.MathProcessor.States.Rules
{
    public static class PriorityRules
    {
        // Словарь: Приоритет -> Список типов токенов, которые к нему относятся
        public static bool IsMatch(List<IToken> tokens, int i, Precedence priority)
        {
            bool hasRightNum = i + 1 < tokens.Count && tokens[i + 1] is NumberToken;
            bool hasLeftNum = i > 0 && tokens[i - 1] is NumberToken;
            bool hasClosedGroup = i + 2 < tokens.Count && tokens[i + 2] is GroupToken { direction: GroupDirection.CLOSED };
            bool hasOpenGroup = i - 2 > 0 && tokens[i - 2] is GroupToken { direction: GroupDirection.OPEN };

            bool hasAnyHiPrioritySignAttached = (i > 1 && tokens[i - 2] is SignToken { sign: Sign.MULTIPLIER or Sign.DIVIDER })
                            || (i + 2 < tokens.Count && tokens[i + 2] is SignToken { sign: Sign.MULTIPLIER or Sign.DIVIDER });

            bool hasPrefix = i == 0 || tokens[i - 1] is SignToken or GroupToken { direction: GroupDirection.OPEN };


            var token = tokens[i];

            return priority switch
            {

                // Если ищем сложение/вычитание
                Precedence.Sum => token is SignToken { sign: Sign.PLUS or Sign.MINUS } &&
                                    hasLeftNum && hasRightNum && !hasAnyHiPrioritySignAttached,


                // Для скобок нам нужно заглянуть на ТРИ позиции: i, i+1, i+2
                Precedence.Call => token is GroupToken { direction: GroupDirection.OPEN } &&
                                   hasRightNum && hasClosedGroup,


                // Для бинарных: i-1, i, i+1
                Precedence.Product => token is SignToken { sign: Sign.MULTIPLIER or Sign.DIVIDER } &&
                                    hasLeftNum && hasRightNum,

                // Для префикса (унарный минус): i, i+1
                Precedence.Prefix => token is SignToken { sign: Sign.MINUS } &&
                                    hasPrefix && hasRightNum,
                //типа все остальное
                Precedence.Lowest => token is IToken,

                _ => false
            };
        }

    }
}
