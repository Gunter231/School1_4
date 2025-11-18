using System;
using System.Collections.Generic;
namespace School1_4
{
    internal partial class Program
    {
        public class Student
        {
            public string Name { get; set; }
            public int Grade { get; set; }
            public double Score { get; set; }
            public string SchoolLevel
            {
                get
                {
                    if (Grade <= 4)
                        return "младшая школа";
                    else if (Grade <= 9)
                        return "средняя школа";
                    else
                        return "старшая школа";
                }
            }

            public Student()
            {
                Name = "A";
                Grade = 6;
                Score = 3.5;
            }
            public Student(string name, int grade, double score)
            {
                Name = name;
                Grade = grade;
                Score = score;
            }

            public override string ToString()
            {
                return $"{Name}, {SchoolLevel}, {Grade} класс, {Score} балла";
            }
        }
    }
}
