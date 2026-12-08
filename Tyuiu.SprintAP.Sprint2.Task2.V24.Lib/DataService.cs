using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SprintAP.Sprint2.Task2.V24.Lib
{
    public class DataService : ISprint2Task2V24
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            return
                ((y == 3 || y == 4) && ((x >= 3 && x <= 5) || (x >= 9 && x <= 12)))
                || (y == 5 && x >= 3 && x <= 12)
                || (y == 6 && x >= 3 && x <= 13)
                || (y == 7 && x >= 3 && x <= 8)
                || (y == 8 && x >= 6 && x <= 8)
                || ((y == 9 || y == 10) && x >= 6 && x <= 12)
                || (y == 11 && ((x >= 3 && x <= 7) || (x >= 11 && x <= 12)))
                || (y == 12 && (x == 7 || (x >= 11 && x <= 12)));
        }
    }
}
