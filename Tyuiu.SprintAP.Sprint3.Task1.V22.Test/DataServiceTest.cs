using Tyuiu.SprintAP.Sprint3.Task1.V22.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task1.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(1.5, 1, 20, 3550.571)]
        [DataRow(1.5, 1, 1, 1.081)]
        [DataRow(1.5, 1, 2, -0.064)]
        [DataRow(1.5, 1, 5, -5.240)]
        [DataRow(1.5, 3, 7, 19.499)]
        [DataRow(1.5, 1, 10, -68.654)]
        [DataRow(1.5, 2, 10, -69.734)]
        [DataRow(1.5, 5, 20, 3558.107)]
        [DataRow(1.5, 10, 20, 3570.420)]
        [DataRow(1.5, 20, 20, 1357.182)]
        [DataRow(2.0, 1, 5, -10.503)]
        [DataRow(0.5, 1, 10, -0.681)]
        public void GetSumSeriesTest(double value, int startValue, int stopValue, double expected)
        {
            DataService ds = new DataService();

            var res = ds.GetSumSeries(value, startValue, stopValue);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
