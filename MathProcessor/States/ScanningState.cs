using FSMCalc.MathProcessor.States.Rules;
using System;
using System.Collections.Generic;
using System.Text;

namespace FSMCalc.Processor.States
{
    internal class ScanningState : IMathState
    {
        void IMathState.Execute(MathProcessor machine)
        {
            //Поиск: Ищем все приоритетные операторы(*, /, потом +, -).
            for (var i = 0; i < machine.Tokens.Count; i++)
            {
                //какаято жесткая проверка по приоритетам токену и считать или не считать
                if (PriorityRules.IsMatch(machine.Tokens, i, machine.CurrentPriority))
                {
                    //machine.CurrentOperation.Index = i;
                    //machine.SentenceBuffer.Add(i);
                    machine.CurrentOperation.Index = i;
                    machine.TransitionTo(MathProcessor.Computing);
                    break;
                }
            }
            machine.ChangePriority();
        }
    }
}



//Вычисление: Берем числа слева и справа от него, считаем.
//Упрощение: Вырезаем 2+2 из строки и вставляем 4.

//поиск выражений = [([x,y,sign] int start int end), ...]

//вычисление = res = x + sign + y int start int end, 

//упрощение = токенс.реплейс(start, end-start), tokens.Insert(start, res)