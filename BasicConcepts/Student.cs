namespace BasicConcepts;

internal class Student
{
    public string? Name;
    public decimal[] Marks = new decimal[5];
    public static decimal AverageMarks;

    /// <summary>
    /// Purpose: Calculates and returns the average marks of the student.
    /// Return Type: decimal
    /// </summary>
    public decimal CalculateAverageMarks()
    {
        decimal sum = 0;
        foreach (var mark in Marks)
        {
            sum += mark;
        }
        AverageMarks = sum / Marks.Length;

        return AverageMarks;
    }

    /// <summary>
    /// Purpose: Determines and returns grade based on marks.
    /// Return Type: string
    /// </summary>
    public string CalculateGrade(decimal marks)
    {
        string grade =  marks switch
                        {
                            > 90 => "A",
                            > 80 => "B",
                            > 70 => "C",
                            _ => "D"
                        };

        return grade;
    }
}
