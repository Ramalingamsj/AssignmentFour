namespace MatricesEqual
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A10
            int[,] a = { { 1, 2 }, { 1, 2 } };      //Declaration 2D array
            int[,] b = { { 1, 2 }, { 1, 2 } };
            int rows = 2;
            int col = 2;                            //lenght of array
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if (a[i, j] != b[i, j])         //check a and  b is equal or not
                    {
                        Console.WriteLine("Matrices are not equal");//print not equal
                        Console.ReadKey();
                        return;                 //exit
                    }
                }
            }
            Console.WriteLine("Matrices are equal");        //print Equal
            Console.ReadKey();
            #endregion

        }
    }
}
