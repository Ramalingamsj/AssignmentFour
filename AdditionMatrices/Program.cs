namespace AdditionMatrices
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A8
            int[,] a = { { 1, 2 }, { 3, 4 } };      //Declaration 2d array
            int[,] b = { { 5, 6 }, { 7, 8 } };

            int rows = 2;                       //Declaration length of arrays
            int cols = 2;

            int[,] sum = new int[rows, cols];   //Declaration new array

            // add matrices
            for (int i = 0; i < rows; i++)      //loop to get data by (0 0,0 1)(1 0,1,1)
            {
                for (int j = 0; j < cols; j++)
                {
                    sum[i, j] = a[i, j] + b[i, j];  //sum of arrys
                }
            }

            // print result
            Console.WriteLine("Sum of matrices:");
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(sum[i, j] + " ");     //display sum
                }
                Console.WriteLine();
            }

            Console.ReadKey();

            #endregion
        }
    }
}
