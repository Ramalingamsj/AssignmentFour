namespace SortBubble
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 4A11
            int[] a = [5, 6, 1, 3];     //Declaration 2d Array
            int i = 0;
            for (int k = 0; k < a.Length; k++)  //outer loop
            {
                for (int j = 1; j < a.Length; j++)//inner loop
                {
                    if (a[i] > a[j])              //check a > b
                    {
                        int temp = a[i];          //swap
                        a[i] = a[j];
                        a[j] = temp;
                    }
                    i += 1;                     //move position to next index
                    Console.WriteLine("Iteration " + k + " " + i);      //print each iteration process
                    foreach (int num in a)
                    {
                        Console.Write(num);         //print all element in num
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("--------------");
                i = 0;                          //reset i 
            }
            Console.WriteLine("Sorted Array: ");
            foreach (int num in a)
            {
                Console.Write(num);         //print sorted array
            }
            Console.ReadKey();
            #endregion

        }
    }
}
