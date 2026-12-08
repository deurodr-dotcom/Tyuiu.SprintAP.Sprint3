using Tyuiu.SprintAP.Sprint3.Task4.V4.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task4.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(-5, 5, -35.317)]
        [DataRow(-5, -1, -35.317)]
        [DataRow(-3, 5, 7.482)]
        [DataRow(-5, 0, -35.317)]
        [DataRow(1, 5, -8.995)]
        [DataRow(-5, -2, -38.638)]
        [DataRow(2, 4, -2.315)]
        [DataRow(0, 5, 0.000)]
        [DataRow(-1, 1, 3.320)]
        [DataRow(4, 4, -2.836)]
        public void CalculateTest(int startValue, int stopValue, double expected)
        {
            DataService ds = new DataService();

            var res = ds.Calculate(startValue, stopValue);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
