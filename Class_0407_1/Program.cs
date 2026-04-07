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

    class Person
    {
        public string name;
        public int Id; // 慣例上屬性或公用欄位首字母大寫

        public Person() { name = "預設名字"; }

        // 為了配合 Student 的 :base(id, name)，這裡要提供對應的建構函式
        public Person(int id, string name)
        {
            this.Id = id;
            this.name = name;
        }

        public string Info()
        {
            return "Person 的 info";
        }
    }

    class Student : Person
    {
        private int _score; // 私有欄位通常加底線

        // 這裡正確對接父類別的 (int, string) 建構函式
        public Student(int id, string name, int score) : base(id, name)
        {
            this._score = score;
        }

        // 唯讀屬性
        public int Grade
        {
            get { return _score; }
        }

        public string studentInfo()
        {
            return "學生的新方法";
        }

        // 加上 new 關鍵字，消除編譯器的警告
        public new string Info()
        {
            return "學生類別自己的 info";
        }
    }
}