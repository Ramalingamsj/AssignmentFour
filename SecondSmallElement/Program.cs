namespace SecondSmallElement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A7
            int[] n = [1, 3, 5, 4];         //Array Declaration
            int max = 0;                    //Declaration max
            for (int i = 0; i < n.Length; i++)  //loop upto n length
            {
                if (n[i] < max)             //check max lessthen n[i]
                {
                    int temp = n[i];        //swap
                    n[i] = max;
                    max = temp;
                }
            }
            int second = n[1];          //print second small by sorting array 
            Console.Write("Second Small Number " + second); //print Second small
            Console.ReadKey(); 
            #endregion

        }
    }
}
