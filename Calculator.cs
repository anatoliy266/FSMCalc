using FSMCalc.Processor;
using FSMCalc.Parser;
using System;
using System.Collections.Generic;
using System.Text;

//((15+8)*(24-12)/2+(-45*(10+5)-(100/(4+1))))-(-(-30*2+(14-7)*3)/(5+5))+(-120/(10+(2*5)))*(50-(10*3))+((88/11+2)*(15-5))-(10+(5*(2+3)))


namespace FSMCalc
{
    public class Calculator
    {
        public double CalculateExpression(string expression)
        {
            var mashine = new Processor.MathProcessor(expression);
            mashine.Start();
            while (mashine.IsRunning)
            {
                mashine.Update();
            }
            return mashine.GetResult();
        }
    }
}
