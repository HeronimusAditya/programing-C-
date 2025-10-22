using System;
using System.Linq;

int[] numbers = ParseNumbersFromArgs(args) ?? new[] { 5, 2, 9, 1, 7, 3 };

Console.WriteLine("Original   : " + string.Join(", ", numbers));

var asc = numbers.ToArray();
Array.Sort(asc);
Console.WriteLine("Ascending  : " + string.Join(", ", asc));

var desc = asc.Reverse().ToArray();
Console.WriteLine("Descending : " + string.Join(", ", desc));

int[]? ParseNumbersFromArgs(string[] a)
{
    if (a == null || a.Length == 0) return null;
    var combined = string.Join(" ", a);
    var tokens = combined.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
    var list = tokens
        .Select(t => int.TryParse(t, out var v) ? (int?)v : null)
        .Where(x => x.HasValue)
        .Select(x => x!.Value)
        .ToArray();
    return list.Length > 0 ? list : null;
}Console.ReadLine();
