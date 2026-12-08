using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.SprintAP.Sprint3.Task6.V30.Lib
{
    public class DataService : ISprint3Task6V30
    {
        public int GetSumTheDivisors(int startValue, int stopValue)
        {
            int total = 0;

            for (int number = startValue; number <= stopValue; number++)
            {
                int count = 0;

                for (int divisor = 1; divisor <= number; divisor++)
                {
                    if (number % divisor == 0)
                    {
                        count++;
                    }
                }

                total += count;
            }

            return total;
        }
    }
}
