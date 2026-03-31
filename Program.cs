using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<StudentData> Students = new List<StudentData>()
        {
            new StudentData("alice", new List<int> { 90, 80, 70 }),
            new StudentData("bob", new List<int> { 60, 75, 85 }),
            new StudentData("charlie", new List<int> { 100, 90, 95 }),
            new StudentData("daisy", new List<int> { 50, 40, 30 })
        };

        PrintStats(Students);
    }

    static void PrintStats(List<StudentData> students)
    {
        Console.WriteLine($"avg: {FindAverage(students):N2}");
        Console.WriteLine($"top: {GetTopStudent(students).Name}");
        Console.WriteLine($"pass: {AmountOfPassingStudents(students)}");

        Console.WriteLine("\ninfo:");
        foreach (var student in students)
        {
            Console.WriteLine($"{student.Name} -> {student.avg():N2} ({GiveLetterGrade(student.avg())})");
        }
    }

    static double FindAverage(List<StudentData> students)
    {
        double total = 0;
        //made total a double instead of an int for more precise caluclations
        foreach (var student in students)
        {
            total += (double)student.avg();
            //made total a double instead of an int for more precise caluclations

        }

        return total / students.Count;
    }

    static StudentData GetTopStudent(List<StudentData> students)
    {
        StudentData topStudent = students[0];

        foreach (var student in students)
        {
            if (student.avg() > topStudent.avg()) 
            //There was a semicolon after the if statement befor the body so it wasn't setting it equal and just returned list[0]
            {
                topStudent = student;
            }
        }

        return topStudent;
    }

    static int AmountOfPassingStudents(List<StudentData> students)
    {
        int count = 0;

        foreach (var student in students)
        {
            if (IsPassing(student.avg()))
            {
                count++;
            }
        }

        return count;
    }

    static bool IsPassing(double grade)
    {
        if (grade >= 60)
        //I made it greater than or equal to because it wouldve said a score of 60 isn't passing
        {
            return true;
        }

        return false;
    }

    static string GiveLetterGrade(double grade)
    {
        if (grade >= 90) return "A";
        if (grade >= 80) return "B";
        if (grade >= 70) return "C";
        if (grade >= 60) return "D";
        return "F";
    }
}

class StudentData
{
    public string Name;
    public List<int> Scores;

    public StudentData(string name, List<int> scores)
    {
        Name = name;
        Scores = scores;
    }

    public double avg()
    {
        double total = 0;
        //made total a double instead of an int for more precise caluclations

        for (int i = 0; i < Scores.Count; i++)
        //I changed it so instead of saying less than s.Count-1, it just uses s.count because when it was using -1 it wasn't adding on the last number so it was getting the averages incorrect
        {
            total += Scores[i];
        }

        return total / Scores.Count;
    }
}