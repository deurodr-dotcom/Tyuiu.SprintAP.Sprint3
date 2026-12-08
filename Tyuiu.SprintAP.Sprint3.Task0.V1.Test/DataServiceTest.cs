using Tyuiu.SprintAP.Sprint3.Task0.V1.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task0.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(4, 1, 15, 1935.000)]
        [DataRow(4, 1, 1, 17.000)]
        [DataRow(4, 1, 5, 245.000)]
        [DataRow(4, 2, 10, 873.000)]
        [DataRow(4, 5, 15, 1771.000)]
        [DataRow(4, 15, 15, 241.000)]
        [DataRow(4, 3, 7, 405.000)]
        [DataRow(4, 10, 15, 1206.000)]
        [DataRow(2, 1, 15, 495.000)]
        [DataRow(5, 1, 15, 3015.000)]
        public void GetSumSeriesTest(int value, int startValue, int stopValue, double expected)
        {
            DataService ds = new DataService();

            var res = ds.GetSumSeries(value, startValue, stopValue);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
