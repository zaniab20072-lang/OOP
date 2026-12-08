using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_10
{
    public class AbsoluteGradedCourse
    {
        private string coursename;
        private int marks;
        private string grade;
        public AbsoluteGradedCourse()
        {

        }
        public AbsoluteGradedCourse(string coursename, int marks, string grade)
        {
            this.coursename = coursename;
            this.marks = marks;
            this.grade = grade;
        }
        public string getcoursename()
        {
            return coursename;
        }
        public int getmarks()
        {
            return marks;
        }
        public string getgrade()
        {
            return grade;
        }
        public void setcoursename(string course)
        {
            this.coursename = course;
        }
        public void setmarks(int marks)
        {
            this.marks = marks;
        }
        public void setgrade(string grade)
        {
            this.grade = grade;
        }
    }
}
