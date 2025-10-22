using System;

class Program
{
    static void Main()
    {
        int[] original = { 6965, 1488, 8958, 6937, 1973, 3665, 9550, 9208, 5446, 4548, 5435, 9645, 6333, 6455, 7230, 1578, 8340, 6385, 9364, 7104, 9686, 4426, 6504 };

        Console.WriteLine("Angka Acak:");
        PrintArray(original);
        Console.WriteLine();

        int[] bubbleArr = (int[])original.Clone();
        BubbleSort(bubbleArr);
        Console.WriteLine("Sorting dengan Bubble Sort:");
        PrintArray(bubbleArr);
        Console.WriteLine();

        int[] selectionArr = (int[])original.Clone();
        SelectionSort(selectionArr);
        Console.WriteLine("Sorting dengan Selection Sort:");
        PrintArray(selectionArr);
        Console.WriteLine();

        int[] insertionArr = (int[])original.Clone();
        InsertionSort(insertionArr);
        Console.WriteLine("Sorting dengan Insertion Sort:");
        PrintArray(insertionArr);
        Console.WriteLine();

        Console.WriteLine("Tekan Enter untuk keluar...");
        Console.ReadLine();
    }

    static void PrintArray(int[] arr)
    {
        Console.WriteLine("{" + string.Join(", ", arr) + "}");
    }


    // Bubble Sort implementation

    static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int tmp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = tmp;
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
    }


    // Selection Sort implementation

    static void SelectionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i;
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIndex])
                    minIndex = j;
            }
            if (minIndex != i)
            {
                int tmp = arr[i];
                arr[i] = arr[minIndex];
                arr[minIndex] = tmp;
            }
        }
    }
    // Insertion Sort implementation
    static void InsertionSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 1; i < n; i++)
        {
            int key = arr[i];
            int j = i - 1;
            while (j >= 0 && arr[j] > key)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = key;
        }
    }
}