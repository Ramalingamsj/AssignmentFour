namespace InsertInArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A5
            int[] n = [1, 2, 3, 4, 5];          // Array Declaration
            int[] n2 = new int[n.Length + 1];   // New Array Declaration
            for (int i = 0; i < n.Length; i++)  // Loop through each element
            {
                n2[i] = n[i];                   // Copy elements to new array
            }
            n2[n.Length] = 6;                   // Insert new element at the end
            foreach (int num in n2)
            {
                Console.Write(num);             // Display New Array
            }
            Console.ReadKey();
            #endregion

        }
    }
}
