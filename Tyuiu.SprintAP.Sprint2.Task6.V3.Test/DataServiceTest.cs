using Tyuiu.SprintAP.Sprint2.Task6.V3.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task6.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(1, "понедельник")]
        [DataRow(2, "вторник")]
        [DataRow(3, "среда")]
        [DataRow(4, "четверг")]
        [DataRow(5, "пятница")]
        [DataRow(6, "суббота")]
        [DataRow(7, "воскресенье")]
        public void FindDayNameTest(int value, string expected)
        {
            DataService ds = new DataService();

            var res = ds.FindDayName(value);

            Assert.AreEqual(expected, res);
        }
    }
}
