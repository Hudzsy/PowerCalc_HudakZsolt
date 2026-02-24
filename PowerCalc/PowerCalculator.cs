using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace PowerCalc
{
    public class PowerCalculator
    {
        static public double CalculatePower(int alap, int hatvany)
        {
            double szam = alap;
            double eredmeny = 0;
            if (hatvany == 0 && alap == 0)
            {
                return 1;
            }
            else if (hatvany == 0)
            {
                return 1;
            }
            else if (hatvany < 0)
            {
                for (int i = 0; i > hatvany + 1; hatvany++)
                {
                    eredmeny = szam * alap;
                    szam = eredmeny;
                }
                return 1.0 / eredmeny;
            }
            else
            {
                for (int i = hatvany - 1; i > 0; i--)
                {
                    eredmeny = szam * alap;
                    szam = eredmeny;
                }
                return eredmeny;
            }
             
        }
        static void Main(string[] args)
        {
            Console.Write("Add meg az alapot (egész számot adj meg): ");
            int alapteszt = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();
            Console.Write("Add meg a hatványt (egész számot adj meg): ");
            int hatványteszt = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine();

            Console.WriteLine($"A hatványozott számod: {CalculatePower(alapteszt, hatványteszt)}");

            Console.ReadKey();
        }
    }
}
