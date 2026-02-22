using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace csharp_sorting_algorithms.Sorting
{
    public class InsertionSort
    {
        public static void Sort(int[] array)
        {
            if (array.Length == 0)
                return;

            // Start at second element. Single element is considered sorted.
            for (int unsortedIndex = 1; unsortedIndex < array.Length; unsortedIndex++)
            {
                int sortedIndex = unsortedIndex - 1;

                // Copy current unsorted value
                int value = array[unsortedIndex];

                while (sortedIndex >= 0 && array[sortedIndex] > value)
                {
                    
                    array[sortedIndex + 1] = array[sortedIndex];
                    sortedIndex--;
                }

                array[sortedIndex + 1] = value;
            }
        }
        }
}
