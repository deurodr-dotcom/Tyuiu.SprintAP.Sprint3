using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.SprintAP.Sprint3.Task1.V3.Lib
{
    public class DataService : ISprint3Task1V3
    {
        public double GetMultiplySeries(int startValue, int stopValue)
        {
            double p = 1;
            double denominator = Math.Pow(Math.Cos(5) + 1, 2);

            for (int k = startValue; k <= stopValue; k++)
            {
                p *= k / denominator;
            }

            return Math.Round(p, 3);
        }
    }
}
