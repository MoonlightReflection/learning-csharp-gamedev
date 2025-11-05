using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _6Lesson_Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Вычисление среднего арифметического двух чисел. Введите первое число");
            
            string str = Console.ReadLine();

            int a;

            bool firstnumber = int.TryParse(str, out a);

            if (firstnumber)
            {
                Console.WriteLine("Введите второе число");

                string str2 = Console.ReadLine();

                int b;

                bool secondnumber = int.TryParse(str2, out b);

                if (secondnumber)
                {
                    int add = a + b;

                    double result = add / 2;

                    Console.WriteLine("Среднее арифметическое ваших чисел: " + result);
                }
                else
                {
                    Console.WriteLine("Ошибка ввода. Попробуйте еще раз");
                }
            }
            else
            {
                Console.WriteLine("Ошибка ввода. Попробуйте еще раз");
            };
        }
    }
}
