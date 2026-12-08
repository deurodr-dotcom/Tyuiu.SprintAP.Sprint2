using Tyuiu.SprintAP.Sprint2.Task3.V7.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task3.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(2.0, 50.0)]
        [DataRow(3.0, 375.0)]
        [DataRow(1.5, 24.858)]
        [DataRow(0.0, 0.75)]
        [DataRow(1.0, 64.0)]
        [DataRow(-5.0, 49.562)]
        [DataRow(-10.0, 49.14)]
        [DataRow(0.5, 121.0)]
        [DataRow(-0.5, 121.0)]
        [DataRow(-12.0, 20736.25)]
        [DataRow(-11.5, 17490.323)]
        public void CalculateTest(double x, double expected)
        {
            DataService ds = new DataService();

            var res = ds.Calculate(x);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
