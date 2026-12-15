using Tyuiu.SprintAP.Sprint3.Task7.V30.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task7.V30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            Console.Title = "Спринт #3 | Выполнил: Alceu. P. R | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы                                                *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #30                                                             *");
            Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИБКСб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая выводит таблицу значений функции            *");
            Console.WriteLine("* F(x) = (5x + 2.5) / (sin(x) + 2) + 2x + 2 на отрезке [-5; 5]            *");
            Console.WriteLine("* с шагом 1. При делении на ноль вернуть значение 0.                      *");
            Console.WriteLine("* Значения округлить до двух знаков после запятой.                        *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Начало отрезка: " + startValue);
            Console.WriteLine("Конец отрезка: " + stopValue);
            Console.WriteLine("Шаг: 1");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double[] values = ds.GetMassFunction(startValue, stopValue);

            Console.WriteLine("   x   |   F(x)");
            Console.WriteLine("-------+---------");

            for (int i = 0; i < values.Length; i++)
            {
                Console.WriteLine($"{startValue + i,4}   | {values[i],7:F2}");
            }

            Console.ReadLine();
        }
    }
}
