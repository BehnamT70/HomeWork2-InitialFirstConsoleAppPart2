using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fourth_Program.Classes
{
    public class ArrayAnalyzer
    {
        public void AnalyzeArray(int[] numbers, ref int max, out double average)
        {
            // بررسی آرایه خالی
            if (numbers.Length == 0)
            {
                max = 0;
                average = 0.0;
                return;
            }

            // پیدا کردن بیشترین عدد
            max = numbers[0];

            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
                sum += numbers[i];
            }
            // محاسبه میانگین
            average = (double)sum / numbers.Length;
        }
    }
}
