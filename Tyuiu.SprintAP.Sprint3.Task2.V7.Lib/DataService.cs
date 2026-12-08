using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.SprintAP.Sprint3.Task2.V7.Lib
{
    public class DataService : ISprint3Task2V7
    {
        public double GetSumSeries(int startValue, int stopValue)
        {
            double sum = 0;
            int k = startValue;

            do
            {
                sum += Math.Pow(1.0 / Math.Sin(k), 2);
                k++;
            }
            while (k <= stopValue);

            return Math.Round(sum, 3);
        }
    }
}
