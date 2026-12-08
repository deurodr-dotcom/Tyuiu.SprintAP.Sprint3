using Tyuiu.SprintAP.Sprint3.Task5.V16.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task5.V16.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(2, 1, 1, 3, 10, -0.252)]
        [DataRow(2, 1, 1, 1, 10, 2.583)]
        [DataRow(2, 2, 1, 2, 10, 2.583)]
        [DataRow(2, 1, 1, 3, 1, 5.621)]
        [DataRow(2, 1, 1, 1, 1, 4.540)]
        [DataRow(2, 1, 2, 3, 5, -1.328)]
        [DataRow(2, 1, 3, 3, 3, 1.030)]
        [DataRow(0, 1, 1, 3, 10, -4.252)]
        public void GetSumSumSeriesTest(int x, int startValue1, int startValue2, int stopValue1, int stopValue2, double expected)
        {
            DataService ds = new DataService();

            var res = ds.GetSumSumSeries(x, startValue1, startValue2, stopValue1, stopValue2);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
