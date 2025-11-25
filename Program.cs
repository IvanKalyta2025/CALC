using System;

namespace calc
{
    public class Calc
    {
        static void Main(string[] args)
        {
            while (true)
            {

                Console.Clear();
                double firstvalue, secondvalue;
                string action;

                try
                {
                    Console.WriteLine("введи первое число");
                    firstvalue = double.Parse(Console.ReadLine());

                    Console.WriteLine("введи второе число");
                    secondvalue = double.Parse(Console.ReadLine());

                }
                catch (Exception)
                {
                    Console.WriteLine("мы чет не смогли поделить числа");
                    Console.ReadLine();
                    continue;
                }

                Console.WriteLine("введи + или /");
                action = Console.ReadLine();

                if (action == "+")
                {
                    Console.WriteLine(firstvalue + secondvalue);
                }
                else if (action == "/")
                {
                    Console.WriteLine(firstvalue / secondvalue);
                    if (secondvalue == 0)
                    {
                        Console.WriteLine("не дели на ноль");
                    }
                    else
                    {
                        Console.WriteLine(firstvalue / secondvalue);
                    }
                }
                else
                {
                    Console.WriteLine("error ты ввел непонятный символ множителя");
                }
            }
        }
    }
}