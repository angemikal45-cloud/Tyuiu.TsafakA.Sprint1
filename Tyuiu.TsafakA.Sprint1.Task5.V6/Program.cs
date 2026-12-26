using System;
using Tyuiu.TsafakA.Sprint1.Task5.V6.Lib;

namespace Tyuiu.TsafakA.Sprint1.Task5.V6
{
    internal class Program
    {
        private static void Main()
        {
            Console.Write("Введите номер дня года k (1..366): ");
            if (!int.TryParse(Console.ReadLine(), out int k))
            {
                Console.WriteLine("Ошибка: введите целое число.");
                return;
            }

            try
            {
                int n = new DataService().Calculate(k);
                string[] days = { "понедельник", "вторник", "среда", "четверг", "пятница", "суббота", "воскресенье" };
                Console.WriteLine("Номер дня недели: " + n);
                Console.WriteLine("День недели: " + days[n - 1]);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
