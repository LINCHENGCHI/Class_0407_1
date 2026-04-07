using System;

namespace Class_0407_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 測試 Person
            Person p = new Person(1, "老張");
            Console.WriteLine(p.Info());

            // 測試 Student
            Student s1 = new Student(143, "學生小明", 100);
            Console.WriteLine(s1.studentInfo());
            Console.WriteLine(s1.Info());        // 這會呼叫學生版的 Info
            Console.WriteLine($"成績是: {s1.Grade}");
        }
    }


}
