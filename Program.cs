using System;

namespace IEEE_Backend
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Task 1:
            //Write a C# program that asks the user to enter two numbers and prints their sum.
            Console.WriteLine("Enter first number: ");
            string input1 = Console.ReadLine();
            Console.WriteLine("Enter second number: ");
            string input2 = Console.ReadLine();
            int sum = Convert.ToInt32(input1) + Convert.ToInt32(input2);
            Console.WriteLine($"Sum = {sum}");

            //Task 2:
            //Write a C# program that asks the user to enter 5 numbers, stores them in an array, and prints the largest number
            int[] nums = new int[5];
            for (int i = 0; i < nums.Length; i++)
            {
                Console.Write($"Enter number {i}:");
                nums[i] = Convert.ToInt32(Console.ReadLine());
            }
            int largest = nums[0];
            for (int i = 1; i < nums.Length; i++)
                if (nums[i] > largest)
                    largest = nums[i];

            Console.WriteLine($"The largest number is: {largest}");

            //Task 3:
            //Write a C# program that takes the names and grades of 3 students,calculates the average grade, and prints which students have grades above the average
            string[] names = new string[3];
            int[] grades = new int[3];
            int average = 0;
            for (int i = 0; i < 3; i++)
            {
                Console.Write($"Enter name of student {i + 1}: ");
                string name = Console.ReadLine();
                names[i] = name;
                Console.Write($"Enter grade of  {name}: ");
                grades[i] = Convert.ToInt32(Console.ReadLine());
                average += grades[i];
            }
            average /= 3;
            Console.WriteLine($"Average grade = {average}");
            Console.Write("Students above average: ");
            for (int i = 0; i < 3; i++)
                if (grades[i] > average)
                    Console.Write($"{names[i]}");

        }
    }
}
