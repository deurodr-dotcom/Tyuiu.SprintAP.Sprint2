using Tyuiu.SprintAP.Sprint2.Task7.V14.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task7.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(0.1, 0.0, true)]
        [DataRow(0.5, 0.5, true)]
        [DataRow(0.9, -0.3, true)]
        [DataRow(0.2, -0.8, true)]
        [DataRow(0.0, 0.9, true)]
        [DataRow(0.0, -0.9, true)]
        [DataRow(-0.3, 0.5, true)]
        [DataRow(-0.6, 0.7, true)]
        [DataRow(-0.5, 0.8, true)]
        [DataRow(0.7, 0.7, true)]
        [DataRow(0.6, -0.7, true)]
        [DataRow(0.8, 0.8, false)]
        [DataRow(1.1, 0.0, false)]
        [DataRow(0.0, -1.1, false)]
        [DataRow(0.5, -0.9, false)]
        [DataRow(-0.8, -0.8, false)]
        [DataRow(-0.5, 0.3, false)]
        [DataRow(-0.2, 0.1, false)]
        [DataRow(-0.7, -0.1, false)]
        [DataRow(-0.1, -0.9, false)]
        [DataRow(-0.9, 0.1, false)]
        [DataRow(-0.4, 0.95, false)]
        [DataRow(-1.0, 0.5, false)]
        public void CheckDotInShadedAreaTest(double x, double y, bool expected)
        {
            DataService ds = new DataService();

            var res = ds.CheckDotInShadedArea(x, y);

            Assert.AreEqual(expected, res);
        }
    }
}
