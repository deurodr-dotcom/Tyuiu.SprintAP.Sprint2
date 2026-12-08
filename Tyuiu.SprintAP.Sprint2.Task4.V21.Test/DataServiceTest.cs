using Tyuiu.SprintAP.Sprint2.Task4.V21.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task4.V21.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(1.0, 5.0, 1024.0)]
        [DataRow(1.0, 4.0, 256.0)]
        [DataRow(2.0, 6.0, 432.51)]
        [DataRow(-2.0, 1.0, 1.75)]
        [DataRow(2.0, 5.0, 157.276)]
        [DataRow(3.0, 5.0, 0.519)]
        [DataRow(0.0, 1.0, 0.769)]
        [DataRow(-1.0, 0.0, 0.986)]
        [DataRow(-2.0, 0.0, 1.097)]
        [DataRow(5.0, 1.0, 2.665)]
        [DataRow(10.0, 3.0, 5.115)]
        public void CalculateTest(double x, double y, double expected)
        {
            DataService ds = new DataService();

            var res = ds.Calculate(x, y);

            Assert.AreEqual(expected, res, 0.001);
        }
    }
}
