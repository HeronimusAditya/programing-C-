using System;

namespace ArrayNamaMahasiswa
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] namaMahasiswa = { "Ni Made", "Putri", "Widiastuti" };

            Console.WriteLine("Daftar Nama Mahasiswa:");
            for (int i = 0; i < namaMahasiswa.Length; i++)
            {
                Console.WriteLine($"Mahasiswa {i + 1} nama: {namaMahasiswa[i]}");
            }
            Console.ReadLine();
        }
    }       
}