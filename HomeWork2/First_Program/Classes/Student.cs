using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace First_Program.Classes
{
    public class Student
    {
        // فیلدهای خصوصی
        private string name;
        private int age;

        // Property مربوط به name
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Property مربوط به age
        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        // سازنده
        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        // متد معرفی دانشجو
        public void Introduce()
        {
            Console.WriteLine($"Hello, my name is {Name} and I am {Age} years old.");
        }
    }
}
