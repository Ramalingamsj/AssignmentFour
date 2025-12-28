namespace CountDuplicate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A1
            int[] num = [1, 1, 2, 2, 2, 3, 3, 4, 4, 4];     // Array Declaration
            int count = 0;                                  // Counter Initialization
            int n = 0;                                      // Variable Declaration
            for (int i = 0; i < num.Length; i++)            // Outer Loop for each element
            {
                for (int j = 0; j < num.Length; j++)        // Inner Loop for comparison
                {
                    if (num[i] == num[j])                   // Compare Elements
                    {
                        count += 1;                         // Increment Counter
                    }

                }
                Console.WriteLine(num[i] + " Count is " + count);   // Display Count
                count = 0;                                          // Reset Counter
            }
            Console.ReadKey();
            #endregion
        }
    }
}
