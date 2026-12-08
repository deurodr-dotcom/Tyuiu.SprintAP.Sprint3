using Tyuiu.SprintAP.Sprint3.Task3.V21.Lib;

namespace Tyuiu.SprintAP.Sprint3.Task3.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow("f3g5ht g4j 34kg4", 'e', "fegeht gej eekge")]
        [DataRow("123", 'e', "eee")]
        [DataRow("abc", 'e', "abc")]
        [DataRow("a1b2c3", 'x', "axbxcx")]
        [DataRow("7", '0', "0")]
        [DataRow("a 9 z", 'Z', "a Z z")]
        [DataRow("", 'e', "")]
        public void ReplaceNumOnCharTest(string value, char item, string expected)
        {
            DataService ds = new DataService();

            var res = ds.ReplaceNumOnChar(value, item);

            Assert.AreEqual(expected, res);
        }
    }
}
