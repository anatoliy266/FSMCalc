// See https://aka.ms/new-console-template for more information
using FSMCalc;
using System.Xml.Serialization;

// var input = "(1236-17+625)/376*15237-(8651)";
var input = "((15+8)*(24-12) / 2 + (-45 * (10 + 5) - (100 / (4 + 1)))) - (-(-30 * 2 + (14 - 7) * 3) / (5 + 5)) + (-120 / (10 + (2 * 5))) * (50 - (10 * 3)) + ((88 / 11 + 2) * (15 - 5)) - (10 + (5 * (2 + 3)))";
//var input = "2*2+2";

//var input = "(23*12 / 2 + (-45 * 15 - (100 / 5))) - (-(60 + 7 * 3) / (5 + 5)) + (-120 / (10 + (2 * 5))) * (50 - (10 * 3)) + ((88 / 11 + 2) * (15 - 5)) - (10 + (5 * (2 + 3)))";
if (args.Length > 0)
{
    input = args[0];
}

var calc = new Calculator();
Console.WriteLine(calc.CalculateExpression(input));
// int? a = 10;
// if (a is not null && a ==10)
// {
//     Console.Write($".!.");
// }

