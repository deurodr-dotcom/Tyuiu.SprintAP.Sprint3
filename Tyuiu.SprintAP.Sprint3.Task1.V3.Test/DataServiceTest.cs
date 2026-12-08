using Tyuiu.SprintAP.Sprint3.Task1.V3.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task1.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(1, 10, 24589.408)]
        [DataRow(1, 5, 9.878)]
        [DataRow(2, 4, 5.364)]
        [DataRow(3, 3, 1.821)]
        [DataRow(5, 7, 46.937)]
        [DataRow(10, 10, 6.069)]
        [DataRow(1, 1, 0.607)]
        [DataRow(2, 6, 59.269)]
        public void GetMultiplySeriesTest(int startValue, int stopValue, double expected)
        {
            DataService ds = new DataService();

            var res = ds.GetMultiplySeries(startValue, stopValue);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
