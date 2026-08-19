using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Third_Program.Classes
{
    public class Statistics
    {
        public void AnalyzeNumbers(int number1, ref int number2, out int number3)
        {
            // محاسبه مجموع دو عدد اول و دوم
            number3 = number1 + number2;

            // به توان دو رساندن عدد دوم
            number2 = number2 * number2;

            // چاپ عدد اول بدون تغییر
            Console.WriteLine("عدد اول داخل متد: " + number1);
        }
    }
}
