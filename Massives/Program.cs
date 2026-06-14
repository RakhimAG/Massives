using Microsoft.VisualBasic;
using System.Collections.Immutable;
using System.Linq;


namespace Massives
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // FOR TASK 1
            #region TASK 1

            Console.WriteLine("======== TASK 1 =========");
            int[] nums1 = { 1, 2, 30, -4, 0, -6, 7, 90, 80, -10 };

            PrintIntegers(nums1);

            Console.WriteLine($"VAR-A Sum of all integers in array is : {CalcSumOfNums(nums1)}");
            Console.WriteLine($"VAR-B Sum of all integers in array is : {nums1.Sum()}\n");

            Console.WriteLine($"VAR-A Arithmetic mean of array is : {CalcArithmeticMean(nums1)}");
            Console.WriteLine($"VAR-B Arithmetic mean of array is : {nums1.Average()}\n");

            Console.WriteLine($"VAR-A Minimal element in array is : {FindMinInt(nums1)}");
            Console.WriteLine($"VAR-B Minimal element in array is : {nums1.Min()}\n");

            Console.WriteLine($"VAR-A Maximum element in array is : {FindMaxInt(nums1)}");
            Console.WriteLine($"VAR-B Maximum element in array is : {nums1.Max()} \n");

            Console.WriteLine($"VAR-A Even integers count : {CountEvenInts(nums1)}");
            Console.WriteLine($"VAR-B Even integers count : {nums1.Count(n => n % 2 == 0)} \n");

            Console.WriteLine($"VAR-A Odd integers count : {CountOddInts(nums1)}");
            Console.WriteLine($"VAR-B Odd integers count  : {nums1.Count(n => n % 2 == 1)} \n");

            #endregion

            // FOR TASK 2
            #region TASK 2

            #region VARIANT A
            Console.WriteLine("\n======== TASK 2 =========\n");
            Console.WriteLine("\n-------- VARIANT A ---------\n");
            int[] nums2 = { 1, 2, 30, -4, 0, -6, 7, 90, 80, -10, 11, 0, -12, 14, 15 };

            PrintIntegers(nums2);

            Console.WriteLine("After replacing negative integers with zeros : ");
            ReplaceAllNegativesWithZero(nums2);
            PrintIntegers(nums2);

            Console.WriteLine($"Count of POSITIVE integers in array : {CountPositiveInts(nums2)}");
            Console.WriteLine($"Count of NEGATIVE integers in array : {CountNegativeInts(nums2)}");
            Console.WriteLine($"Count of ZEROS in array : {CountZeros(nums2)}");

            int max_int_index = FindMaxElementIndex(nums2);
            Console.WriteLine($"Index of MAX integer is {max_int_index}, by that index integer is -> {nums2[max_int_index]}");
            #endregion

            #region VARIANT B
            Console.WriteLine("\n-------- VARIANT B ---------\n");

            int[] nums3 = { 1, 2, 30, -4, 0, -6, 7, 90, 80, -10, 11, 0, -12, 14, 15 };

            PrintIntegers(nums3);

            nums3 = Array.ConvertAll(nums3, n => n < 0 ? 0 : n);
            Console.WriteLine("After replacing negative integers with zeros : ");
            PrintIntegers(nums3);

            Console.WriteLine($"Count of POSITIVE integers in array : {nums3.Count(n => n > 0)}");
            Console.WriteLine($"Count of NEGATIVE integers in array : {nums3.Count(n => n < 0)}");
            Console.WriteLine($"Count of ZEROS in array : {nums3.Count(n => n == 0)}");

            Console.WriteLine($"Index of MAX integer is {Array.IndexOf(nums3, nums3.Max())}");
            #endregion

            #endregion

            // FOR TASK 3
            #region TASK 3

            // VARIANTS A and B are together
            Console.WriteLine("\n========== TASK 3 =========\n\n");

            int[] nums4 = { 1, 2, 30, 4, 0, -6, -7, -1, 9, 0 };

            PrintIntegers(nums4);

            MyReverse(nums4);
            Console.WriteLine("VAR-A After using MyReverse() : ");
            PrintIntegers(nums4 );

            Array.Reverse(nums4);
            Console.WriteLine("VAR-B After using Array.Reverse() : ");
            PrintIntegers(nums4);

            #endregion
        }

        #region TASK 1 VAR-A METHODS
        static void PrintIntegers(int[] nums)
        {
            Console.Write("Current array : ");
            for (int i = 0; i < nums.Length; i++)
            {
                Console.Write($"[{nums[i]}] ");
            }
            Console.WriteLine("\n");
        }

        static double CalcSumOfNums(int[] nums)
        {
            double sum = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                sum += nums[i];
            }

            return sum;
        }

        static double CalcArithmeticMean(int[] nums)
        {
            if (nums.Length == 0) return 0;

            return CalcSumOfNums(nums) / nums.Length;
        }

        static int FindMinInt(int[] nums)
        {
            int min = nums[0];
            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] < min) min = nums[i];
            }
            return min;
        }

        static int FindMaxInt(int[] nums)
        {
            int max = nums[0];
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > max) max = nums[i];
            }
            return max;
        }

        static int CountEvenInts(int[] nums)
        {
            int count = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] % 2 == 0) count++;
            }
            return count;
        }

        static int CountOddInts(int[] nums)
        {
            int count = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] % 2 == 1) count++;
            }
            return count;
        }
        #endregion

        #region TASK 2 VAR-A METHODS

        static void ReplaceAllNegativesWithZero(int[] nums)
        {
            for (int i = 0;i < nums.Length;i++)
            {
                if (nums[i] < 0)    nums[i] = 0;
            }
        }

        static int CountPositiveInts(int[] nums)
        {
            int count = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > 0)   count++;
            }
            return count;
        }

        static int CountNegativeInts(int[] nums)
        {
            int count = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] < 0) count++;
            }
            return count;
        }

        static int CountZeros(int[] nums)
        {
            int count = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] == 0) count++;
            }
            return count;
        }

        static int FindMaxElementIndex(int[] nums)
        {
            int max_index = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] > nums[max_index])  max_index = i; 
            }
            return max_index;
        }

        #endregion

        #region TASK 3 VAR-A METHODS

        static void MyReverse(int[] nums)
        {
            int temp = 0;
            for (int i = 0, j = nums.Length - 1; i < j; i++, j--)
            {
                temp = nums[i];
                nums[i] = nums[j];
                nums[j] = temp;
            }
        }

        #endregion
    }
}