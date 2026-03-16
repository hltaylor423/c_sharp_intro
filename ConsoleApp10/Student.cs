using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    public class Student : Person, ICourseActions
    {
        private double _gpa;
        public Student() {}

        public Student (string firstName, string lastName, int age, double gpa) : base(firstName, lastName, age)
        {
           _gpa = gpa;
        }
        public void StartCourse()
        {
            Console.WriteLine("Student comes to class, gets out notebook and pen, and takes notes.");
        }
        public void StopCourse()
        {
            Console.WriteLine("Student leaves and does homework.");
        }

        public override string ToString()
        {
            return $"{_firstName} {_lastName} is {_age} years old with a GPA of {_gpa}";
        }
    }
}