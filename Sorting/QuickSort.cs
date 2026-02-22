namespace csharp_sorting_algorithms.Sorting
{
    public class QuickSort
    {
        public static void Sort(int[] arr)
        {
            if (arr.Length == 0)
            {
                return;
            }

            Sort(arr, 0, arr.Length - 1);
        }

        private static void Sort(int[] arr, int lowIndex, int highIndex)
        {
            if(lowIndex < highIndex)
            {
                int partitionIndex = Partition(arr, lowIndex, highIndex);
                Sort(arr, lowIndex, partitionIndex - 1);
                Sort(arr, partitionIndex + 1, highIndex);
            }
        }

        private static int Partition(int[] arr, int lowIndex, int highIndex)
        {
            int pivotValue = arr[highIndex];
            int lowestIndex = lowIndex;
            int temp;

            for(int index = lowIndex; index <= highIndex - 1; index++)
            {
                if (arr[index] <= pivotValue)
                {
                    temp = arr[lowestIndex];
                    arr[lowestIndex] = arr[index];
                    arr[index] = temp;

                    lowestIndex++;
                }
            }

            temp = arr[lowestIndex];
            arr[lowestIndex] = arr[highIndex];
            arr[highIndex] = temp;

            return lowestIndex;
        }
    }
}
