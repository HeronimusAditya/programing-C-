using System;

namespace kalkulator
{
    class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("==Program Kalkulator==");
                Console.WriteLine("1. Penjumlahan");
                Console.WriteLine("2. Pengurangan"); 
                Console.WriteLine("3. Perkalian");
                Console.WriteLine("4. Pembagian");
                Console.WriteLine("0. Keluar");
                Console.Write("Masukkan Pilihan Anda (1-4) : ");
                int choice = Convert.ToInt32(Console.ReadLine());
                Console.Clear();    

                if (choice == 0)
                {
                    running = false;
                    Console.WriteLine("Terima Kasih");
                    break;
                }

                double num1, num2, result = 0;
                bool valid = true;

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Program Penjumlahan");
                        Console.Write("Masukkan angka pertama : ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Masukkan angka kedua   : ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        result = num1 + num2;
                        break; 
                    case 2:
                        Console.WriteLine("Program Pengurangan");
                        Console.Write("Masukkan angka pertama : ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Masukkan angka kedua   : ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        result = num1 - num2;
                        break;
                    case 3:
                        Console.WriteLine("Program Perkalian");
                        Console.Write("Masukkan angka pertama : ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Masukkan angka kedua   : ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        result = num1 * num2;
                        break;
                    case 4:
                        Console.WriteLine("Program Pembagian");
                        Console.Write("Masukkan angka pertama : ");
                        num1 = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Masukkan angka kedua   : ");
                        num2 = Convert.ToDouble(Console.ReadLine());
                        if (num2 != 0)
                            result = num1 / num2;
                        else
                        {
                            Console.WriteLine("Error: tidak terdefinisi");
                            valid = false;
                        }
                        break;
                    default:
                        Console.WriteLine("Pilihan tidak valid.");
                        valid = false;
                        break;
                }

                if (valid)
                    Console.WriteLine($"Hasil: {result}");

                Console.WriteLine("Tekan tombol apa saja untuk kembali ke menu");
                Console.ReadKey();
            }
        }
    }
}
