using BasicConcepts.Exceptions;

namespace BasicConcepts;

enum Options
{
    Aggregate = 1,
    MinMark = 2,
    MaximumMark = 3,
    Grade = 4
}

internal class Program
{
    static void Main()
    {
        try {
            Student s = new Student();

            Console.Write("Enter Student Name : ");
            string? name = Console.ReadLine();
            if(name == "") {
                throw new InvalidInput("Name cannot be null");
            }
            s.Name = name;

            Console.WriteLine();

            Console.WriteLine("Enter 5 Subject Marks (Value Should be positive & less than 100) : ");
            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter {i + 1} Mark : ");
                s.Marks[i] = Convert.ToDecimal(Console.ReadLine());
                if (s.Marks[i] < 0 || s.Marks[i] > 100)
                {
                    throw new InvalidMarks("Marks Should be positive and less than 100");
                }
            }

            decimal avg = s.CalculateAverageMarks();

            Console.WriteLine("\nSelect Option:");
            Console.WriteLine("1 - Aggregate");
            Console.WriteLine("2 - MinMark");
            Console.WriteLine("3 - MaximumMark");
            Console.WriteLine("4 - Grade");

            Console.WriteLine();

            int option = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            switch ((Options)option)
            {
                case Options.Aggregate:
                    Console.WriteLine($"Name : {s.Name} \nAverage Marks : {avg}");
                    break;

                case Options.MinMark:
                    Console.WriteLine($"Name : {s.Name} \nMinimum Marks : {s.Marks.Min()}");
                    break;

                case Options.MaximumMark:
                    Console.WriteLine($"Name : {s.Name} \nMaximum Marks : {s.Marks.Max()}");
                    break;

                case Options.Grade:
                    Console.WriteLine($"Name : {s.Name} \nGrade : {s.CalculateGrade(avg)}");
                    break;

                default:
                    Console.WriteLine("Wrong option chosen");
                    break;
            }
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }

    }
}