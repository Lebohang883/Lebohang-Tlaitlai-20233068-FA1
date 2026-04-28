using System;
using System.Security.Cryptography.X509Certificates;

namespace StdentResults
{
    class Program

    {
        static void Main(string[] args)
        {
            //Ask for student name
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();

            //Asking for three student marks
            double mark1 = GetMark("Subject 1");
            double mark2 = GetMark("Subject 2");
            double mark3 = GetMark("Subject 3");

            //Calculate total and average
            double total = mark1 + mark2 + mark3;
            double average = total / 3;

            //Determine grade
            string result = average >= 50 ? "Pass" : "Fail";

            //Display results
            Console.WriteLine("\nStudent Grades");
            Console.WriteLine("Student Name: " + studentName);
            Console.WriteLine("Total Marks: " + total);
            Console.WriteLine("Average Marks: " + Math.Round(average, 1));
            Console.WriteLine("Result: " + result);
            Console.WriteLine("Results Issued At: " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"));

            Console.WriteLine("\nPress any key to exit");
            Console.ReadKey();
          }

        //Method to get and validate marks
        static double GetMark(string subject)
        {
            double mark;
            while(true)
            {
                Console.Write("Enter mark for " + subject + ": ");
                string input = Console.ReadLine();

                //Validate input is a number
                if(double.TryParse(input, out mark))
                {
                    return mark;
                }
                else
                {
                    Console.WriteLine("Invaild input. Please enter a numeric value.");

                }
                    
                    
                    
            }
        }
    }
}

