using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SprintAP.Sprint2.Task1.V17.Lib
{
    public class DataService : ISprint2Task1V17
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            return new bool[]
            {
                (a + b < c) | (c - d > b),
                (a + b == c) & (c - d > b),
                (a - b > 0) || (c - d < b),
                (a + b < c) && (c - d >= b),
                !(a + b > c),
                (a - b != 0) ^ (c - d > 0)
            };
        }
    }
}
