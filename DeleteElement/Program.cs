namespace DeleteElement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A6
            int[] n = [1, 2, 3, 4, 5];      // Array Declaration
            int[] temp = new int[n.Length - 1]; // Temporary Array Declaration
            foreach (int num in n)
            {
                Console.Write(num);         // Display Original Array
            }
            Console.WriteLine();
            Console.Write("Enter a index to detete: ");
            int del = int.Parse(Console.ReadLine());        // Read index to delete
            int tempindex = 0;                              // Temporary Index Initialization
            for (int i = 0; i < n.Length; i++)              // Loop through each element
            {
                if (i != del)                               // Skip the element at the delete index
                {
                    temp[tempindex] = n[i];                 // Copy element to temporary array
                    tempindex += 1;                         // Increment temporary index
                }
            }
            foreach (int n1 in temp)
            {
                Console.Write(n1);                          // Display New Array
            }
            Console.ReadKey();
            #endregion
        }
    }
}
