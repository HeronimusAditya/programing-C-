using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters;

namespace arry_2d
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nilai");
            int[,] num = { { 65, 95, 50, 75, 80 } };
            int i, j;

            for (i = 0; i < num.GetLength(0); i++)
            {
                for (j = 0; j < num.GetLength(1); j++)
                {
                    Console.Write(num[i, j] + " ");
                }
                Console.WriteLine();
                Console.ReadKey();
            }
        }
    }
}