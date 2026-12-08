using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.SprintAP.Sprint3.Task7.V30.Lib
{
    public class DataService : ISprint3Task7V30
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] values = new double[count];

            for (int i = 0; i < count; i++)
            {
                int x = startValue + i;
                double denominator = Math.Sin(x) + 2;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (5.0 * x + 2.5) / denominator + 2.0 * x + 2;
                }

                values[i] = Math.Round(y, 2);
            }

            return values;
        }
    }
}
