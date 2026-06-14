using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Student_Registry_Generic
{
    internal class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double GradeAverage { get; set; }

        public Student (string name, int age, double gradeAverage) 
        { Name = name; Age = age; GradeAverage = gradeAverage; }

        // default ToString() returns something like "Student_Registry_Generic.Student"
        // override makes it return whatever you want
        public override string ToString()
        {
            return $"{Name} | Age: {Age} | GPA: {GradeAverage}";
        }
    }
}
