using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lessson_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Конвертер валют. Доллары в рубли. Введите количество долларов");

            string str = Console.ReadLine();

            NumberFormatInfo numberFormatInfo = new NumberFormatInfo()
            {
                NumberDecimalSeparator = ".",
            };

            double a;

            bool dollars = double.TryParse(str, out a);

            if (dollars)
            {
                double b = 81.33;

                double result = a * b;

                Console.WriteLine("Количество долларов " + a + " равно следующему количеству рублей: " + result);
            }

            else
            {
                {
                    Console.WriteLine("Ошибка ввода. Попробуйте еще раз");
                }
            }
        }
    }
}
