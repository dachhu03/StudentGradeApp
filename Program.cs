using System;
using System.Collections.Generic;
using System.Linq;

// 1️⃣ Interface — defines methods for grade calculation
public interface IGradeCalculator
{
    int GetTotal(List<int> marks);
    double GetAverage(List<int> marks);
    string GetGrade(double average);
}

//  Class — implements the interface
public class GradeCalculator : IGradeCalculator
{
    public int GetTotal(List<int> marks)
    {
        return marks.Sum();
    }

    public double GetAverage(List<int> marks)
    {
        if (marks.Count == 0) return 0;
        return (double)GetTotal(marks) / marks.Count;
    }

    public string GetGrade(double average)
    {
        if (average >= 90) return "A+";
        else if (average >= 80) return "A";
        else if (average >= 70) return "B";
        else if (average >= 60) return "C";
        else if (average >= 50) return "D";
        else return "F";
    }
}

//  Class — represents one student
public class Student
{
    public string Name { get; set; }
    public List<int> Marks { get; set; }
    private IGradeCalculator calculator;

    public Student(string name, IGradeCalculator calc)
    {
        Name = name;
        Marks = new List<int>();
        calculator = calc;
    }

    public void ShowResult()
    {
        int total = calculator.GetTotal(Marks);
        double average = calculator.GetAverage(Marks);
        string grade = calculator.GetGrade(average);

        Console.WriteLine("----------------------------");
        Console.WriteLine($"Name   : {Name}");
        Console.WriteLine($"Marks  : {string.Join(", ", Marks)}");
        Console.WriteLine($"Total  : {total}");
        Console.WriteLine($"Average: {average:F2}");
        Console.WriteLine($"Grade  : {grade}");
        Console.WriteLine("----------------------------\n");
    }
}

//  Main Program — runs the whole app
public class Program
{
    public static void Main()
    {
        Console.WriteLine(" Simple Student Grade Calculator \n");

        IGradeCalculator calculator = new GradeCalculator();
        List<Student> students = new List<Student>();

        while (true)
        {
            Console.Write("Enter student name (or type 'exit' to stop): ");
            string name = Console.ReadLine();

            if (name.ToLower() == "exit")
                break;

            Student student = new Student(name, calculator);

            Console.WriteLine($"Enter marks for {name} (type 'done' to finish):");
            while (true)
            {
                Console.Write("Enter mark: ");
                string input = Console.ReadLine();

                if (input.ToLower() == "done")
                    break;

                if (int.TryParse(input, out int mark) && mark >= 0 && mark <= 100)
                {
                    student.Marks.Add(mark);
                }
                else
                {
                    Console.WriteLine("❌ Invalid mark! Enter a number between 0 and 100.");
                }
            }

            students.Add(student);
            Console.WriteLine($" {name}'s data added successfully!\n");
        }

        Console.WriteLine("\n===== STUDENT RESULTS =====\n");

        if (students.Count == 0)
        {
            Console.WriteLine("No students entered.");
        }
        else
        {
            foreach (var s in students)
            {
                s.ShowResult();
            }
        }

        Console.WriteLine(" Program complete. Press any key to exit...");
        Console.ReadKey();
    }
}
