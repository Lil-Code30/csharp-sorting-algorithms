namespace csharp_sorting_algorithms.Sorting
{
    public class BubbleSort
    {
        public static void Sort(int[] arr)
        {
            if (arr.Length == 0)
            {
                return;
            }

            bool continueChecking = true;

            while (continueChecking)
            {
                int swapCount = 0;

                for(int i = 0; i < arr.Length - 1; i++)
                {
                    if (arr[i] > arr[i + 1])
                    {
                        int temp = arr[i + 1];
                        arr[i + 1] = arr[i];
                        arr[i] = temp;

                        swapCount += 1;
                    }
                }

                continueChecking = (swapCount > 0);
            }
        }
    }
}
