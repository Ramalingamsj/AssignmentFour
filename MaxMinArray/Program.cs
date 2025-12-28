namespace MaxMinArray
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A2
            int[] num = [1, 1, 2, 2, 2, 3, 3, 4, 4, 4];     // Array Declaration
            int max = 0;                                    // Max Variable Initialization
            int min = num.Length;                           // Min Variable Initialization
            //Console.WriteLine("Max Value is "+num.Max());     //using buildin functions
            //Console.WriteLine("Min Value is" + num.Min());
            for (int i = 0; i < num.Length; i++)            // Loop through each element
            {
                if (num[i] > max)                           // Compare for Max
                {
                    max = num[i];                           /// Update Max
                }
                if (num[i] < min)                           // Compare for Min
                {   
                    min = num[i];                           /// Update Min
                }
            }
            Console.WriteLine("Max Value is " + max);       // Display Max
            Console.WriteLine("Min Value is " + min);       // Display Min
            Console.ReadKey();

            #endregion

        }
    }
}
