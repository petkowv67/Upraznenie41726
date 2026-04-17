using System.Runtime.CompilerServices;

namespace Upraznenie
{
    internal class Program
    {
        static int Max(int[] array)
        {
            int max = int.MinValue; //int max = array[]0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > max)
                    max = array(i);
            }
            return max;
        }

        static int CountVar(int[]array, int x)
        {
            int count = 0;
            for(int i = 0; i < array.Length; i++)
            {
                if(array[i] == x)
                    count++;
            }
            return count;
        }

        static int Sum(int[] array)
        {
            int sum = 0;
            for(int i = 0; i array.Length ; i++)
            {
                sum += array[i];    
            }
            return sum;
        }

        static double Average(int[] array)
        {
            return Sum(array) / array.Length;
        }

        static int CountBiggerThanAverage(int[] array)
        {
            int count = 0;
            double average = Average(array);
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > average)
                    count++;
            }
            return count;
        }

        static bool EqualCountPositivesNegatives(int[] array)
        {
            int countPositives = 0;
            int countNegatives = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0)
                {
                    countPositives++;
                }
                if (array[i] < 0)
                {
                    countNegatives++;
                }

            }
            if (countPositives == countNegatives)
            {
                return true;
            }
            return false;
        }

        static bool IsSorted(int[] array)
        {
            for (int i = 0; i < array.Length -1 ; i++)
            {
                if (array[i] > array[i + 1])
                    return false;
            }
            return true;

        }

        static bool EqualRowElements(int[] array)
        {
            for (int i = 0; i < array.Length-1 ; i++)
            {
                if(array[i] == array[i + 1])
                {
                    return true;
                }
                
            }
            return false;
        }

        static void ArrayRandomData(int[] array)
        {
            Random r = new Random();
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = r.Next(-20, 20);
            }
        }

        static void Main(string[] args)
        {
            Random r = new Random();
            int n = r.Next(3, 20);
            int[] A = new int[n];
            Console.WriteLine("Enter variable x =");
            int x = int.Parse(Console.ReadLine());
            ArrayRandomData(A);
            Console.WriteLine(String.Join(' ', A));
            Console.WriteLine(EqualRowElements(A));
            Console.WriteLine(CountVar(A, x));
            Console.WriteLine(CountBiggerThenAverage(A));
            Console.WriteLine(CountVar(A, Max(A));

            int[] B = {-33, -15, -12, 0, 7, 7, 16, 16};
            Console.WriteLine(EqualRowElements(B));
            Console.WriteLine(EqualRowElements(B));
            Console.WriteLine(IsSorted(B));
            Console.WriteLine(CountVar(B, x));
            Console.WriteLine(CountBiggerThenAverage(B));
            Console.WriteLine(CountVar(B, Max(B));
        }
       
    }
}
