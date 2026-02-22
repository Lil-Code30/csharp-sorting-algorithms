using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace csharp_sorting_algorithms.Sorting
{
    public class SelectionSort
    {
        public static void Sort(int[] arr)
        {
            if(arr.Length == 0)
            {
                return;
            }

            for (int unsortedIndex = 0; unsortedIndex < arr.Length; unsortedIndex++)
            {
                int smallestValueIndex = unsortedIndex;
                int index = unsortedIndex;

                // Find smallest value within unsorted section (RHS)
                while (index < arr.Length)
                {
                    if (arr[index] <= arr[smallestValueIndex])
                    {
                        // Found smaller value
                        smallestValueIndex = index;
                    }
                    index++;
                }

                // Swap smallest value with last known unsorted index
                int temp = arr[unsortedIndex];
                arr[unsortedIndex] = arr[smallestValueIndex];
                arr[smallestValueIndex] = temp;
            }

        }
    }
}
