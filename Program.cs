using System;
namespace App
{
    class Program
    {

        static void Main()

        {

            Console.Write("Enter the number of students: ");
            int numStudents = Convert.ToInt32(Console.ReadLine());
            double[] grades = new double[numStudents];
            for (int i = 0; i < numStudents; i++)
            {
                Console.Write($"Enter grade of student  {i + 1} : ");
                grades[i] = Convert.ToDouble(Console.ReadLine());
            }
            Console.WriteLine("");
            int choice = 0;
            do
            {
                Console.WriteLine("===== Student Grades Analyzer =====\n");
                Console.WriteLine("1. Display All Grades");
                Console.WriteLine("2. Calculate Average Grade");
                Console.WriteLine("3. Display Highest Grade");
                Console.WriteLine("4. Display Pass/Fail Statistics");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter your choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n>>All Grades:");
                        DisplayAllGrades(grades);
                        Console.WriteLine("");
                        break;
                    case 2:

                        Console.Write("\n>>Average Grade: ");
                        Console.WriteLine($"{CalculateAverageGrade(grades)}\n");
                        break;
                    case 3:

                        Console.Write("\n>>Highest Grade: ");
                        DisplayHighestGrade(grades);
                        Console.WriteLine("");
                        break;


                    case 4:

                        Console.WriteLine("\n>>Pass/Fail Statistics:\n ");
                        DisplayPassFailStatistics(grades);
                        break;
                    case 0:
                        Console.WriteLine("\n>>Exiting...");
                        break;
                    default:
                        Console.WriteLine("\n>>Invalid choice. Please try again.\n");
                        break;
                }
            }
            while (choice != 0);
        }

            static void DisplayAllGrades(double[] grades1)
            {
                for (int k=0; k<grades1.Length; k++)
                {
                    Console.WriteLine($"Grade {k + 1}: {grades1[k]}");
                }

            }
             
            static double CalculateAverageGrade(double[] grades2)
            {
                double sum = 0; 
                for(int x=0; x<grades2.Length; x++)
                {
                    sum += grades2[x];
                }
                  
                return sum / grades2.Length;
            }

            static void DisplayHighestGrade(double[] grades3)
            {
              double highest = grades3[0];
              foreach(double gradeHighest in grades3)
              {
                    if(gradeHighest > highest)
                    {
                        highest = gradeHighest;
                    }
              }
               Console.WriteLine($"{highest}");
            } 

            static void DisplayPassFailStatistics(double[] grades4)
            {
                int passCount = 0;
                int failCount = 0;

                for (int i = 0; i < grades4.Length; i++)
                {
                    if (grades4[i] >= 50)
                    {
                        passCount++;
                    }
                    else
                    {
                        failCount++;
                    }
                }
                Console.WriteLine($"Pass Count: {passCount}\nFail Count: {failCount}\n");
            }

        
    }
}
