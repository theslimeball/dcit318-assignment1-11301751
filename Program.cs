using System;

class GradeCalculator
{
    static void Main()
    {
        Console.WriteLine("Grade Calculator");
        Console.Write("Enter a numerical grade (0 - 100): ");

        // Read input from user
        string input = Console.ReadLine();
        int grade;

        // Validate input
        if (int.TryParse(input, out grade) && grade >= 0 && grade <= 100)
        {
            string letterGrade;

            // Determine the letter grade
            if (grade >= 90)
                letterGrade = "A";
            else if (grade >= 80)
                letterGrade = "B";
            else if (grade >= 70)
                letterGrade = "C";
            else if (grade >= 60)
                letterGrade = "D";
            else
                letterGrade = "F";

            Console.WriteLine($"The letter grade is: {letterGrade}");
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number between 0 and 100.");
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
