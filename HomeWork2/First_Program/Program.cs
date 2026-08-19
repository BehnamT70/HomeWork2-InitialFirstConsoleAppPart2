using First_Program.Classes;

namespace First_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student("Ali", 20);
            student.Introduce();
        }
    }
}
