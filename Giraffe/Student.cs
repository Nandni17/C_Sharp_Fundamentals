using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Giraffe
{
    class Student
    {
        string stdName;
        int stdId;
        double Gpa;

        public Student(string name, int Id, double gpa)
        {
            stdName = name;
            stdId = Id;
            Gpa = gpa;
        }

        public bool isHonours()
        {
            if(Gpa >= 3.5)
            {
                return true;
            }
            return false;
        }
    }
}
