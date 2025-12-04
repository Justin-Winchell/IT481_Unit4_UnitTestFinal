namespace IT481_Unit4_UnitTest.Code
{
    public class Program
    {
       
            //Example 1: given an array of integers, and a number of times to look, return the minimum value

            public static int Example1(int[] arrayOfInts, int n)
            {
                int currMin = 100;

                for (int i = 0; i < n; i++)
                {
                    if (arrayOfInts[i] < currMin)
                        currMin = arrayOfInts[i];
                }
                Console.WriteLine(currMin);
                return currMin;
            }


            // Example 2: given an array of integers, print each value to the console
            public static void Example2(int[] arrayOfInts)
            {
                for (int i = 0; i < arrayOfInts.Length; i++)
                {
                    Console.WriteLine(arrayOfInts[i]);
                }
            }


            // Example 3: Given two integer search values if they are equal to the values in the array
            public static bool Example3(int[] arrayOfInts)
            {

                int a = 10;
                int b = 5;
                bool found = false;

                foreach (int value in arrayOfInts)
                {
                    if (value == a)
                    {
                        Console.WriteLine("The value of a was found in int array.");
                        found = true;
                    }
                    else if (value == b)
                    {
                        Console.WriteLine("The value of b was found in int array.");
                        found = true;
                    }
                }

                if (!found)
                    Console.WriteLine("None of the search values were found.");

                return found;
            }
    }
}


