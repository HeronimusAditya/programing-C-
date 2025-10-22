using System;

namespace Latihan_tipe_operasi
{
    class Program
    {
        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("PROGRAM INPUT NILAI MAHASISWA");
                Console.WriteLine("=====Silahkan Pilih Menu=====");
                Console.WriteLine("=====Silahkan Pilih Menu=====");
                Console.WriteLine("1. Input Nilai Mahasiswa");
                Console.WriteLine("2. Keluar");
                Console.Write("Silahkan Pilih Menu: ");
                int menu = Convert.ToInt32(Console.ReadLine());
                Console.Clear();

                if (menu == 2)
                {
                    Console.WriteLine("Terima Kasih");
                    break;
                }
                else if (menu == 1)
                {
                    Console.Write("Berapa jumlah mahasiswa yang ingin diinputkan? ");
                    int jumlahMahasiswa = Convert.ToInt32(Console.ReadLine());
                    Console.Clear();

                    for (int i = 1; i <= jumlahMahasiswa; i++)
                    {
                        Console.WriteLine($"Data Mahasiswa ke-{i}");
                        Console.Write("Masukkan Nama Mahasiswa : ");
                        string nama = Console.ReadLine();
                        Console.Write("Masukkan NIM Mahasiswa  : ");
                        int nim = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Masukkan Nilai Mahasiswa: ");
                        int nilai = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Nilai Mahasiswa         : ");
                        if (nilai >= 85)
                            Console.WriteLine("A");
                        else if (nilai >= 76)
                            Console.WriteLine("B");
                        else if (nilai >= 56)
                            Console.WriteLine("C");
                        else if (nilai >= 0)
                            Console.WriteLine("D");
                        else
                            Console.WriteLine("Nilai tidak valid");

                        Console.WriteLine("=======================");
                    }
                }
                else
                {
                    Console.WriteLine("Menu tidak valid, silakan pilih 1 atau 2.");
                }
            }
        }
    }
}