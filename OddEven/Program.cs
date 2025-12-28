namespace OddEven
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A3
            int[] num = [1, 2, 4, 6, 3, 7];        // Array Declaration
            int[] odd = new int[num.Length];       // Odd Array Declaration
            int oddindex = 0;                      // Odd Index Initialization
            int evenindex = 0;                     // Even Index Initialization
            int[] even = new int[num.Length];      // Even Array Declaration
            for (int i = 0; i < num.Length; i++)   // Loop through each element
            {
                if (num[i] % 2 == 0)                // Check for Even   
                {
                    even[evenindex] = num[i];       // Store in Even Array
                    evenindex += 1;                 // Increment Even Index
                }
                else
                {
                    odd[oddindex] = num[i];         // Store in Odd Array
                    oddindex += 1;                  // Increment Odd Index
                }
            }
            Console.Write("Odd Numbers: ");
            for (int i = 0; i < oddindex; i++)
            {
                Console.Write(odd[i]);              // Display Odd Numbers
            }
            Console.WriteLine();
            Console.Write("Even Numbers: ");
            for (int i = 0; i < evenindex; i++)
            {
                Console.Write(even[i]);             // Display Even Numbers
            }
            Console.WriteLine();
            Console.ReadKey();
            #endregion

        }
    }
}
