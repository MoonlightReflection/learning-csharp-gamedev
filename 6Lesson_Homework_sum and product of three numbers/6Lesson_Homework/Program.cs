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
            Console.WriteLine("Сумма и произведение трех чисел. Введите первое число.");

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
                    Console.WriteLine("Введите третье число");

                    string str3 = Console.ReadLine();

                    int c;

                    bool thirdnumber = int.TryParse(str3, out c);

                    if(thirdnumber)
                    {
                        double add = a + b + c;

                        double multi = a * b * c;

                        Console.WriteLine("Сумма ваших чисел: " + add + ". Произведение ваших чисел равно: " + multi);
                    }
                    else
                    {
                        Console.WriteLine("Ошибка ввода, попробуйте еще раз");
                    }
                }
            }
            else
            {
                Console.WriteLine("Ошибка ввода, попробуйте еще раз");
            }
        }
    }
}
