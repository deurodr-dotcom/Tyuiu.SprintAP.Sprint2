using Tyuiu.SprintAP.Sprint2.Task1.V17.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task1.V17.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int a = 135;
            int b = 123;
            int c = 455;
            int d = 321;
            bool[] expected = { true, false, true, true, true, false };

            var res = ds.GetLogicOperations(a, b, c, d);

            CollectionAssert.AreEqual(expected, res);
        }
    }
}
