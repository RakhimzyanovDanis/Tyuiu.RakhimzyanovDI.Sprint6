using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13.Lib
{
    public class DataService : ISprint6Task3V13
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            // Создаем копию, чтобы не менять исходные данные напрямую (хорошая практика)
            int[,] result = (int[,])matrix.Clone();

            // Пузырьковая сортировка строк по второму столбцу (индекс 1)
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    // Сравниваем элементы во втором столбце (индекс 1)
                    if (result[j, 1] > result[j + 1, 1])
                    {
                        // Меняем местами всю строку j и j+1
                        for (int k = 0; k < cols; k++)
                        {
                            int temp = result[j, k];
                            result[j, k] = result[j + 1, k];
                            result[j + 1, k] = temp;
                        }
                    }
                }
            }
            return result;
        }
    }
}