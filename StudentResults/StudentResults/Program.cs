using System;
using System.Dynamic;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Student Name: ");
        string name = Console.ReadLine();

        double mark1 = GetValidMark("Enter mark for subject 1: ");
        double mark2 = GetValidMark("Enter mark for subject 2: ");
        double mark3 = GetValidMark("Enter mark for subject 3: ");

        double total = mark1 + mark2 + mark3;
        double average = total / 3;

        string result = average >= 50 ? "Pass" : "Fail";

        Console.WriteLine("\n--- Student Results ---");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Total Marks: {total}");
        Console.WriteLine($"Average Marks: {average}");
        Console.WriteLine($"Results: :{result}");
        Console.ReadLine();
    }
    static double GetValidMark(string message)
    {
        double mark;
        while (true)
        {
            Console.Write(message);
            if (double.TryParse(Console.ReadLine(), out mark))
            {
                return mark;
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a number");
            }
        }
    }
}
