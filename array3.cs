using System;

namespace Array2DimensiHargaBarang
{
    class Program
    {
        static void Main(string[] args)
        {
            string[,] barang = {
                { "Barang 1", "20000" },
                { "Barang 2", "3000" },
                { "Barang 3", "900" }
            };


            int totalHarga = 0;
            Console.WriteLine("Daftar Harga Barang");
            for (int i = 0; i < barang.GetLength(0); i++)
            {
                string nama = barang[i, 0];
                int harga = Convert.ToInt32(barang[i, 1]);
                Console.WriteLine($"{nama} : Rp{harga}");
                totalHarga += harga;
            }
            Console.WriteLine("-------------------------");
            Console.WriteLine($"Total    : Rp{totalHarga}");
            Console.ReadKey();
        }
    }
}