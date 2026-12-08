using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SprintAP.Sprint2.Task0.V23.Lib
{
    public class DataService : ISprint2Task0V23
    {
        public bool[] GetCompareOperations(int x, int y)
        {
            return new bool[]
            {
                x + y == y + x,
                x + y != y + x,
                x - y < y - x,
                y * y > x * x,
                x * y <= x + y,
                x * y >= x + y
            };
        }
    }
}
