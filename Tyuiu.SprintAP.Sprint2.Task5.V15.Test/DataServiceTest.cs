using Tyuiu.SprintAP.Sprint2.Task5.V15.Lib;

namespace Tyuiu.SprintAP.Sprint2.Task5.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        [DataRow(1, "Понедельник")]
        [DataRow(2, "Вторник")]
        [DataRow(3, "Среда")]
        [DataRow(4, "Четверг")]
        [DataRow(5, "Пятница")]
        [DataRow(6, "Суббота")]
        [DataRow(7, "Воскресенье")]
        [DataRow(8, "Понедельник")]
        [DataRow(14, "Воскресенье")]
        [DataRow(100, "Вторник")]
        [DataRow(180, "Пятница")]
        [DataRow(364, "Воскресенье")]
        [DataRow(365, "Понедельник")]
        public void FindDayNameTest(int k, string expected)
        {
            DataService ds = new DataService();

            var res = ds.FindDayName(k);

            Assert.AreEqual(expected, res);
        }
    }
}
