using System;
namespace MyApplication
{
    class Program
    {
        // method called CalculateAverage that takes three integers as parameters and returns the average as an integer
        static int CalculateAverage( int x, int y, int z)
        {
            return ( x+y+z)/3;
        }
    // method called GetGrade that takes an integer as a parameter and returns a string representing the grade
    static string GetGrade( double average)
        {
            if (average >= 90)
            {
                return "A";
            }
            else if (average >= 80)
            {
                return "B";
            }
            else if (average >= 70)
            {
                return "C";
            }
            else if (average >= 60)
            {
                return "D";
            }
            else
            {
                return "F";
            }
        }
        // method called DisplayResult that takes an integer and a string as parameters and displays the average and grade
        static void DisplayResult(double average, string grade)
        {
            Console.WriteLine("Average: " + average);
            Console.WriteLine("Grade: " + grade);
        }
           
        static void Main (string[] args)
        {
            Console.WriteLine(CalculateAverage(85, 90, 78));
                string grade = GetGrade(CalculateAverage(85, 90, 78));
                DisplayResult(CalculateAverage(85, 90, 78), grade);
        }
    }
}
