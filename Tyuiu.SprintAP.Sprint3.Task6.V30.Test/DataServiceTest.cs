using Tyuiu.SprintAP.Sprint3.Task6.V30.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task6.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(11, 17, 25)]
        [DataRow(11, 11, 2)]
        [DataRow(12, 12, 6)]
        [DataRow(11, 12, 8)]
        [DataRow(12, 16, 21)]
        [DataRow(1, 5, 10)]
        [DataRow(1, 1, 1)]
        public void GetSumTheDivisorsTest(int startValue, int stopValue, int expected)
        {
            DataService ds = new DataService();

            var res = ds.GetSumTheDivisors(startValue, stopValue);

            Assert.AreEqual(expected, res);
        }
    }
}
