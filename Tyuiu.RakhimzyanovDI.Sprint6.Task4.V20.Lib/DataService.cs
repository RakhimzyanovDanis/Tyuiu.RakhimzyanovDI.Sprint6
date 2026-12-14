using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task4.V20.Lib
{
    public class DataService : ISprint6Task4V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray;
            int len = (stopValue - startValue) + 1;
            valueArray = new double[len];
            double y;
            int count = 0;
            for (int x = startValue; x <= stopValue; x++) 
            {
                y = Math.Round(((Math.Sin(x) - 2 * x) / (3 * x - 1)) + Math.Sin(x) - 3 * x + 2, 2);
                valueArray[count] = y;
                count++;
            }
            return valueArray;
        }
    }
}
