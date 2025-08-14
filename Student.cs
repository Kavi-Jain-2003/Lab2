using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Student
    {
        public string Name;
        public int RollNumber;
        public double Marks;

        // Default constructor
        public Student()
        {
            Name = "Unknown";
            RollNumber = 0;
            Marks = 0;
        }

        // Constructor with name and roll number
        public Student(string name, int rollNumber)
        {
            Name = name;
            RollNumber = rollNumber;
            Marks = 0;
        }

        // Constructor with name, roll number, and marks
        public Student(string name, int rollNumber, double marks)
        {
            Name = name;
            RollNumber = rollNumber;
            Marks = marks;
        }

        // Method to display student data
        public void Display()
        {
            Console.WriteLine($"Name: {Name}, Roll Number: {RollNumber}, Marks: {Marks}");
        }
    }

    // Example runner
    internal class StudentExample
    {
        internal static void Run()
        {
            Student s1 = new Student();
            Student s2 = new Student("John", 101);
            Student s3 = new Student("Alice", 102, 88.5);

            s1.Display();
            s2.Display();
            s3.Display();
        }
    }
}
