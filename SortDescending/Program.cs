namespace SortDescending
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A4
            int[] n = [2, 1, 3, 4, 9, 3, 5];        // Array Declaration
            for (int j = 0; j < n.Length; j++)      // Outer Loop for each element
            {       
                for (int i = 0; i < n.Length; i++)  // Inner Loop for comparison
                {
                    if (n[j] > n[i])                // Compare Elements
                    {
                        int temp = n[j];            // Swap Elements
                        n[j] = n[i];                
                        n[i] = temp;
                    }
                }
            }
            Console.Write("Descending Order: ");
            foreach (int num in n)
            {
                Console.Write(num);                 // Display Sorted Array
            }
            Console.ReadKey();
            #endregion

        }
    }
}
