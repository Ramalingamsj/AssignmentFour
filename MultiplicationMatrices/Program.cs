namespace MultiplicationMatrices
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A9
            int[,] a = { { 1, 2 }, { 1, 2 } };      //Declaration 2D Array
            int[,] b = { { 2, 1 }, { 2, 1 } };
            int rows = 2;
            int col = 2;                            //length of array
            int[,] multi = new int[rows, col];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    for (int k = 0; k < col; k++)
                    {
                        multi[i, j] += a[i, k] * b[i, k];       //multi 2D array
                    }
                }
            }
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    Console.Write(multi[i, j] + " ");       //diplay result
                }
                Console.WriteLine();
            }

            Console.ReadKey();
            #endregion
        }
    }
}
