using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SprintAP.Sprint2.Task3.V7.Lib
{
    public class DataService : ISprint2Task3V7
    {
        public double Calculate(double x)
        {
            double y;

            if (x > 1)
            {
                y = x * Math.Pow((x * x + 1) / (x - 1), x);
            }
            else if (x == 0)
            {
                y = (x * x - Math.Cos(x * x) + 10) / (x * x - Math.Sin(x * x) + 12);
            }
            else if (x > -11 && x < 2)
            {
                y = Math.Pow(7 + 1 / (x * x), 2);
            }
            else
            {
                y = Math.Pow(x, 4) - 3 / x;
            }

            return Math.Round(y, 3);
        }
    }
}
