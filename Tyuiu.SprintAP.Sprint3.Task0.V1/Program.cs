using Tyuiu.SprintAP.Sprint3.Task0.V1.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task0.V1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int x = 4;

            Console.Title = "Спринт #3 | Выполнил: Alceu. P. R | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Операторы цикла                                                   *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #1                                                              *");
            Console.WriteLine("* Выполнил: Alceu Paulo Rodrigues| ИБКСб-26-1                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, используя цикл for, которая вычисляет сумму         *");
            Console.WriteLine("* ряда по формуле S = (x^2 * i + 1) при x = 4.                            *");
            Console.WriteLine("* Ответ округлить до 3 знаков после запятой.                              *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("x = " + x);

            Console.Write("Введите начало ряда (startValue): ");
            int startValue = Convert.ToInt32(Console.ReadLine());

            Console.Write("Введите конец ряда (stopValue): ");
            int stopValue = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine(ds.GetSumSeries(x, startValue, stopValue));

            Console.ReadLine();
        }
    }
}
