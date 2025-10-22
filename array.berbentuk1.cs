using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Numerics;
using System.Threading;
using System.IO;
using System.Runtime.CompilerServices;

using System;

class Program
{
    static void Main()
    {
        int[][] pattern = new int[][]
        {
            new int[] {2},                 
            new int[] {1, 2, 3},           
            new int[] {0, 1, 2, 3, 4},     
            new int[] {2},                
            new int[] {2}                
        }; 

        int rowLength = 5; 

        foreach (var row in pattern)
        {
            for (int i = 0; i < rowLength; i++)
            {
                if (Array.IndexOf(row, i) >= 0)
                    Console.Write("*");
                else
                    Console.Write(" ");
            }
            Console.WriteLine();
        }
        Console.ReadKey();
    }
}
