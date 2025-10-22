using System;

Console.WriteLine("Pengurutan Nama : ");

string[] names = new[]
{
    "Tasya",
    "Bayu",
    "Fadila",
    "Ana"
};

// Sort case-insensitively and then print with an index starting at 1
Array.Sort(names, StringComparer.OrdinalIgnoreCase);

for (int i = 0; i < names.Length; i++)
{
    Console.WriteLine($"{i + 1}. {names[i]}");
}
Console.ReadLine();
