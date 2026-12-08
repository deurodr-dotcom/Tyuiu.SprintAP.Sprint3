using Tyuiu.SprintAP.Sprint3.Task5.V16.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task5.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(2, 1, 1, 3, 10, 115.748)]
        [DataRow(2, 1, 1, 1, 10, 38.583)]
        [DataRow(2, 2, 1, 2, 10, 38.583)]
        [DataRow(2, 1, 1, 3, 1, 13.621)]
        [DataRow(2, 1, 1, 1, 1, 4.540)]
        [DataRow(2, 1, 2, 3, 5, 42.672)]
        [DataRow(2, 1, 3, 3, 3, 9.030)]
        [DataRow(0, 1, 1, 3, 10, -4.252)]
        public void GetSumSumSeriesTest(int x, int startValue1, int startValue2, int stopValue1, int stopValue2, double expected)
        {
            DataService ds = new DataService();

            var res = ds.GetSumSumSeries(x, startValue1, startValue2, stopValue1, stopValue2);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
