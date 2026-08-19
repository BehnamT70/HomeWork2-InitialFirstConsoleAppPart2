using Fourth_Program.Classes;

namespace Fourth_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // دریافت اندازه آرایه
            Console.Write("Enter The Array Size : ");
            int n = int.Parse(Console.ReadLine());

            int[] numbers = new int[n];

            // دریافت عناصر آرایه
            for (int i = 0; i < n; i++)
            {
                Console.Write("Please Enter " + (i + 1) + " Elements : ");
                numbers[i] = int.Parse(Console.ReadLine());
            }

            int max = 0;
            double average;

            // ایجاد شیء از کلاس
            ArrayAnalyzer analyzer = new ArrayAnalyzer();

            // فراخوانی متد
            analyzer.AnalyzeArray(numbers, ref max, out average);

            // چاپ نتایج
            Console.WriteLine("\n--- Result ---");
            Console.WriteLine("The Largest Number :" + max);
            Console.WriteLine("Average :" + average);
        }
    }
}
