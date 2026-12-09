using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13.Lib
{
    public class DataService : ISprint6Task3V13
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);

            int[,] result = (int[,])matrix.Clone();

            // выписываем второй столбец (индекс 1)
            int[] column = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                column[i] = result[i, 1];
            }

            // сортируем его по возрастанию (пузырьком)
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (column[j] > column[j + 1])
                    {
                        int tmp = column[j];
                        column[j] = column[j + 1];
                        column[j + 1] = tmp;
                    }
                }
            }

            // записываем обратно только во второй столбец
            for (int i = 0; i < rows; i++)
            {
                result[i, 1] = column[i];
            }

            return result;
        }
    }
}