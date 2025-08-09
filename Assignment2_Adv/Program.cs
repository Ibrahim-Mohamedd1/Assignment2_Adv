using System.Collections;
using System.Threading.Channels;

namespace Assignment2_Adv
{
    internal class Program
    {
        #region Problem 1 Reverse func
        //public static void ArrayList_Reverse(ArrayList arr)
        //{
        //    for (int i = arr.Count - 1; i >= 0; i--)
        //        Console.WriteLine(arr[i]);

        //} 
        #endregion
        #region Problem 7 Remove_Odd Func
        //public static void Remove_Odd(int[] arr)
        //{
        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        if (arr[i] % 2 == 0)
        //            Console.WriteLine(arr[i]);
        //    }
        //} 
        #endregion

        static void Main(string[] args)
        {
            #region Problem 1
            //ArrayList arraylist = new ArrayList();
            //arraylist.AddRange(new int[] { 1, 2, 3, 4, 5 });
            //arraylist.Add("nada");

            //ArrayList_Reverse(arraylist);
            //arraylist.TrimToSize();
            #endregion
            #region Problem 2
            //List<int> list = new List<int>();
            //list.AddRange(new int[] { 1, 2, 3, 4, 5, 6, 7, 8 });

            //List<int> evenList = list.FindAll(n => n % 2 == 0);

            //foreach (int n in evenList)
            //    Console.WriteLine(n);
            #endregion
            #region Problem 3
            //FixedSizeList<int> list = new FixedSizeList<int>(5);

            //list.Add(1);
            //list.Add(2);
            //list.Add(3);

            //for (int i = 0; i < list.Count; i++)
            //{
            //    Console.WriteLine(list.Get(i));
            //}
            #endregion
            #region Problem 4
            //Console.Write("Enter size of the array  ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] numbers = new int[n];
            //Console.WriteLine($"Enter array numbers of size {n}");
            //numbers = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //Console.WriteLine("Enter number number of Query");
            //int q = Convert.ToInt32(Console.ReadLine());


            //for (int i = 0; i < q; i++)
            //{
            //    Console.Write("Enter The Number X that you want to compare with");
            //    int x = int.Parse(Console.ReadLine());
            //    int count = 0;

            //    foreach (int num in numbers)
            //    {
            //        if (num > x)
            //        {
            //            count++;
            //        }
            //    }

            //    Console.WriteLine($"NUmbers greater than X = {x} is {count} ");
            //} 
            #endregion
            #region Problem 5
            //Console.Write("Enter size of the array  ");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int[] numbers = new int[n];
            //Console.WriteLine($"Enter array numbers of size {n}");
            //numbers = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //bool isPalindrome = true;

            //for (int i = 0; i < numbers.Length / 2; i++)
            //{
            //    if (numbers[i] != numbers[numbers.Length - 1 - i])
            //    {
            //        isPalindrome = false;
            //        break;
            //    }
            //}

            //if (isPalindrome)
            //    Console.WriteLine("Yes, it's a palindrome!");
            //else
            //    Console.WriteLine("No, it's not a palindrome."); 
            #endregion
            #region Problem 6
            //int[] arr = { 1, 2, 3, 4, 4, 5, 1, 6, 3 };

            //int[] uniqueArr = arr.Distinct().ToArray();

            //foreach (int n in uniqueArr)
            //{
            //    Console.WriteLine(n);
            //} 
            #endregion
            #region Problem 7
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //Remove_Odd(arr); 
            #endregion


        }
    }
}
