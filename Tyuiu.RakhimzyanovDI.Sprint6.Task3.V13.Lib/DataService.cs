using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13.Lib
{
    public class DataService : ISprint6Task3V13
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;   // количество строк
            int columns = matrix.Length / rows;       // количество столбцов

            int[,] result = (int[,])matrix.Clone();

            // пузырьковая сортировка строк по второму столбцу (индекс 1)
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - 1 - i; j++)
                {
                    if (result[j, 1] > result[j + 1, 1])
                    {
                        // меняем местами строки целиком, чтобы данные не перемешались
                        for (int k = 0; k < columns; k++)
                        {
                            int tmp = result[j, k];
                            result[j, k] = result[j + 1, k];
                            result[j + 1, k] = tmp;
                        }
                    }
                }
            }

            return result;
        }
    }
}