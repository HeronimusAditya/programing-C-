using System;

class Program
{
    static void Main()
    {
        string[] nama = { "tasya", "bayu", "fadila", "ana" };

        Array.Sort(nama);

        Console.WriteLine("Nama Setelah diurutkan:");
        foreach (string n in nama)
        {
            Console.WriteLine(n);
        }
        Console.ReadKey();
    }
}