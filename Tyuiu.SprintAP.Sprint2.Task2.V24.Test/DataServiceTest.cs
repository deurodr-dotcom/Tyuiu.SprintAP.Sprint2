using Tyuiu.SprintAP.Sprint2.Task2.V24.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task2.V24.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(3, 3, true)]
        [DataRow(5, 4, true)]
        [DataRow(9, 3, true)]
        [DataRow(12, 4, true)]
        [DataRow(3, 5, true)]
        [DataRow(12, 5, true)]
        [DataRow(13, 6, true)]
        [DataRow(3, 7, true)]
        [DataRow(8, 7, true)]
        [DataRow(6, 8, true)]
        [DataRow(8, 8, true)]
        [DataRow(6, 9, true)]
        [DataRow(12, 10, true)]
        [DataRow(3, 11, true)]
        [DataRow(7, 11, true)]
        [DataRow(11, 11, true)]
        [DataRow(12, 11, true)]
        [DataRow(7, 12, true)]
        [DataRow(11, 12, true)]
        [DataRow(12, 12, true)]
        [DataRow(1, 1, false)]
        [DataRow(2, 3, false)]
        [DataRow(6, 3, false)]
        [DataRow(8, 3, false)]
        [DataRow(13, 3, false)]
        [DataRow(15, 3, false)]
        [DataRow(2, 5, false)]
        [DataRow(13, 5, false)]
        [DataRow(3, 8, false)]
        [DataRow(5, 8, false)]
        [DataRow(13, 9, false)]
        [DataRow(5, 10, false)]
        [DataRow(8, 11, false)]
        [DataRow(9, 11, false)]
        [DataRow(10, 11, false)]
        [DataRow(6, 12, false)]
        [DataRow(8, 12, false)]
        [DataRow(10, 12, false)]
        [DataRow(13, 12, false)]
        [DataRow(1, 15, false)]
        [DataRow(15, 15, false)]
        public void CheckDotInShadedAreaTest(int x, int y, bool expected)
        {
            DataService ds = new DataService();

            var res = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(expected, res);
        }
    }
}
