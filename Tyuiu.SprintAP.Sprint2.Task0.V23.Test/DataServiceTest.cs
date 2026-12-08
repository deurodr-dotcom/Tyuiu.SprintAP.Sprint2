using Tyuiu.SprintAP.Sprint2.Task0.V23.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task0.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int x = 105;
            int y = 795;
            bool[] expected = { true, false, true, true, false, true };

            var res = ds.GetCompareOperations(x, y);

            CollectionAssert.AreEqual(expected, res);
        }
    }
}
