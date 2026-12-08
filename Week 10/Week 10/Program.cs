using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_10
{
    internal class Program
    {
        // week 10
        static void Main(string[] args)
        {
            AbsoluteGradedCourse course1 = new AbsoluteGradedCourse("Math", 85, "A");
            Console.WriteLine("Course Name: " + course1.getcoursename());
            Console.WriteLine("Marks: " + course1.getmarks());
            Console.WriteLine("Grade: " + course1.getgrade());

        }
    }
}
