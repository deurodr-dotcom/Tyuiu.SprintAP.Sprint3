using Tyuiu.SprintAP.Sprint3.Task2.V7.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task2.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(1, 10, 81.083)]
        [DataRow(1, 1, 1.412)]
        [DataRow(1, 3, 52.836)]
        [DataRow(1, 5, 55.669)]
        [DataRow(2, 5, 54.257)]
        [DataRow(3, 7, 68.173)]
        [DataRow(5, 10, 26.501)]
        [DataRow(2, 10, 79.670)]
        [DataRow(10, 10, 3.379)]
        public void GetSumSeriesTest(int startValue, int stopValue, double expected)
        {
            DataService ds = new DataService();

            var res = ds.GetSumSeries(startValue, stopValue);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
