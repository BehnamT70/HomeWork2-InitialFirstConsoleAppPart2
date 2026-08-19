using Third_Program.Classes;

namespace Third_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please Enter a Number One : ");
            int number1 = int.Parse(Console.ReadLine());

            Console.Write("Please Enter a Number Two : ");
            int number2 = int.Parse(Console.ReadLine());

            Console.Write("Please Enter a Number Three");
            int number3 = int.Parse(Console.ReadLine());

            // نمایش مقادیر اولیه
            Console.WriteLine("\n--- Display Initial Values ---");
            Console.WriteLine("Number One :" + number1);
            Console.WriteLine("Number Two :" + number2);
            Console.WriteLine("Number Three :" + number3);

            Statistics statistics = new Statistics();
            statistics.AnalyzeNumbers(number1, ref number2, out number3);

            // نمایش مقادیر پس از اجرای متد
            Console.WriteLine("\n--- Displaying Values ​​After Method Execution ---");
            Console.WriteLine("Number One :" + number1);
            Console.WriteLine("Number Two :" + number2);
            Console.WriteLine("Number Three (Sum Of The Number One And Number Two) :" + number3);
            Console.ReadKey();
        }
    }
}
