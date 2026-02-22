using System;
using csharp_sorting_algorithms.Sorting;
using csharp_sorting_algorithms.Searching;

class SortingMenu
{
    static void Main(string[] args)
    {
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("       SORTING ALGORITHM MENU");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("1. Bubble Sort");
            Console.WriteLine("2. Insertion Sort");
            Console.WriteLine("3. Merge Sort");
            Console.WriteLine("4. Quick Sort");
            Console.WriteLine("5. Selection Sort");
            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("       Searching ALGORITHM MENU");
            Console.WriteLine("========================================");
            Console.WriteLine();
            Console.WriteLine("6. Binary Search");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
            Console.Write("Select a sorting algorithm (0-6): ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("\n--- Bubble Sort Selected ---");
                    RunBubbleSort();
                    break;
                case "2":
                    Console.WriteLine("\n--- Insertion Sort Selected ---");
                    RunInsertionSort();
                    break;
                case "3":
                    Console.WriteLine("\n--- Merge Sort Selected ---");
                    RunMergeSort();
                    break;
                case "4":
                    Console.WriteLine("\n--- Quick Sort Selected ---");
                    RunQuickSort();
                    break;
                case "5":
                    Console.WriteLine("\n--- Selection Sort Selected ---");
                    RunSelectionSort();
                    break;
                case "6":
                    Console.WriteLine("\n--- Binary Search Selected ---");
                    RunBinarySearch();
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine("\nExiting program. Goodbye!");
                    break;
                default:
                    Console.WriteLine("\nInvalid choice! Please select 0-5.");
                    break;
            }

            if (!exit)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }

    static void RunBubbleSort()
    {
        int[] array = { 64, 34, 25, 12, 22, 11, 90, 88, 45, 50 };
        Console.WriteLine("Original array: " + string.Join(", ", array));

         BubbleSort.Sort(array);

        Console.WriteLine("Sorted array: " + string.Join(", ", array));
    }

    static void RunInsertionSort()
    {
        int[] array = { 12, 11, 13, 5, 6, 7, 88, 34, 23, 56 };
        Console.WriteLine("Original array: " + string.Join(", ", array));

         InsertionSort.Sort(array);

        Console.WriteLine("Sorted array: " + string.Join(", ", array));
    }

    static void RunMergeSort()
    {
        int[] array = { 38, 27, 43, 3, 9, 82, 10, 1, 15, 6 };
        Console.WriteLine("Original array: " + string.Join(", ", array));

         MergeSort.Sort(array);

        Console.WriteLine("Sorted array: " + string.Join(", ", array));
    }

    static void RunQuickSort()
    {
        int[] array = { 10, 7, 8, 9, 1, 5, 23, 45, 12, 33 };
        Console.WriteLine("Original array: " + string.Join(", ", array));

         QuickSort.Sort(array);

        Console.WriteLine("Sorted array: " + string.Join(", ", array));
    }

    static void RunSelectionSort()
    {
        int[] array = { 64, 25, 12, 22, 11, 99, 45, 67, 34, 56 };
        Console.WriteLine("Original array: " + string.Join(", ", array));

         SelectionSort.Sort(array);

        Console.WriteLine("Sorted array: " + string.Join(", ", array));
    }

    static void RunBinarySearch()
    {
        int[] array = { 64, 25, 12, 22, 11, 1, 5, 23, 99, 45, 67, 34, 56 };
        Console.WriteLine("Original array: " + string.Join(", ", array));

        Console.WriteLine("EEnter the value to search: ");
        int searchValue = Convert.ToInt32(Console.ReadLine());

        int index = BinarySearch.Search(array, searchValue);

        if(index == -1)
        {
            Console.WriteLine($"{searchValue} was not found in the array");
        }
        else
        {
            Console.WriteLine($"{searchValue} was found at index: {index}");
        }
    }
}