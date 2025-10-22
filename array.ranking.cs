using System;

class Program
{
    static void Main()
    {
        int[] nilaiSiswa = { 80, 75, 60, 100, 65, 70 };

        Array.Sort(nilaiSiswa);
        Array.Reverse(nilaiSiswa);

        Console.WriteLine("Hasil Peringkat Siswa:");
        for (int i = 0; i < nilaiSiswa.Length; i++)
        {
            Console.WriteLine($"Siswa rangking ke-{i + 1} nilai {nilaiSiswa[i]}");
        }

        Console.WriteLine("\nTekan Enter untuk keluar...");
        Console.ReadLine();
    }
}