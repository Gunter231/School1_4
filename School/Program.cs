using System;

namespace School1_4
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            Student studA = new Student();
            Student studB = new Student();
            Student studBagaev = new Student("Багаев Аслан", 4, 4);
            Student studAbaev = new Student("Абаев Георгий", 7, 3.4);
            Student studAtaev = new Student("Атаев Сослан", 5, 3);

            School school = new School("ФизМат");
            school.Add(studB);
            school.Add(studBagaev);
            school.Add(studAbaev);
            school.Add(studA);
            school.Add(studAtaev);

            Console.WriteLine("Исходный список");
            Console.WriteLine(school);

            school.Sort();
            Console.WriteLine("Сортировка по алфавиту");
            Console.WriteLine(school);

            school.Sort(s => s.Grade >= 1);
            Console.WriteLine("Сортировка с фильтром");
            Console.WriteLine(school);
        }
    }
}
