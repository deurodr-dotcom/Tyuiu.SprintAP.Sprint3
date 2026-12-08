using Tyuiu.SprintAP.Sprint3.Task7.V30.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task7.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        private static void AssertArray(double[] expected, double[] actual)
        {
            Assert.AreEqual(expected.Length, actual.Length);

            for (int i = 0; i < expected.Length; i++)
            {
                Assert.AreEqual(expected[i], actual[i], 0.001);
            }
        }

        [TestMethod]
        public void GetMassFunctionFullRangeTest()
        {
            DataService ds = new DataService();
            double[] expected = { -15.60, -12.35, -10.72, -8.88, -2.16, 3.25, 6.64, 10.30, 16.17, 28.10, 38.41 };

            AssertArray(expected, ds.GetMassFunction(-5, 5));
        }

        [TestMethod]
        public void GetMassFunctionLeftPartTest()
        {
            DataService ds = new DataService();
            double[] expected = { -15.60, -12.35, -10.72 };

            AssertArray(expected, ds.GetMassFunction(-5, -3));
        }

        [TestMethod]
        public void GetMassFunctionMiddlePartTest()
        {
            DataService ds = new DataService();
            double[] expected = { 3.25, 6.64, 10.30 };

            AssertArray(expected, ds.GetMassFunction(0, 2));
        }

        [TestMethod]
        public void GetMassFunctionRightPartTest()
        {
            DataService ds = new DataService();
            double[] expected = { 16.17, 28.10, 38.41 };

            AssertArray(expected, ds.GetMassFunction(3, 5));
        }

        [TestMethod]
        public void GetMassFunctionSingleValueTest()
        {
            DataService ds = new DataService();
            double[] expected = { 28.10 };

            AssertArray(expected, ds.GetMassFunction(4, 4));
        }
    }
}
