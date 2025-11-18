using System;
using System.Collections.Generic;
namespace School1_4
{
    internal partial class Program
    {
        public class School
        {
            public string Name { get; set; }
            private List<Student> students;

            public School(string name)
            {
                Name = name;
                students = new List<Student>();
            }
            public void Add(Student student)
            {
                students.Add(student);
            }

            public void Sort()
            {
                students.Sort((a, b) => string.Compare(a.Name, b.Name));
            }
            public void Sort(Func<Student, bool> filter)
            {
                students.Sort(delegate (Student a, Student b)
                {
                    int gradeCompare = a.Grade.CompareTo(b.Grade);
                    if (gradeCompare != 0)
                        return gradeCompare;
                    return string.Compare(a.Name, b.Name);
                });

                List<Student> filtered = students.FindAll(student => filter(student));
                List<Student> notFiltered = students.FindAll(student => !filter(student));
                students.Clear();
                students.AddRange(filtered);
                students.AddRange(notFiltered);
            }

            public override string ToString()
            {
                int index = 1;
                var result = "";
                foreach (var student in students)
                {
                    result += $"{index}. {student}\n";
                    index++;
                }
                return result;
            }
        }
    }
}
