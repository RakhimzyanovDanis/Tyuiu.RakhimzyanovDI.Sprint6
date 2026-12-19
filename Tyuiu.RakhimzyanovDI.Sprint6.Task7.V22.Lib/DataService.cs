using System.IO;
using System.Reflection.Metadata.Ecma335;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task7.V22.Lib
{
    public class DataService : ISprint6Task7V22
    {
        public int[,] GetMatrix(string path)
        {

            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;

            int columns = lines[0].Split(';',
                StringSplitOptions.RemoveEmptyEntries).Length;

            int[,] matrix = new int[rows, columns];


            for (int r = 0; r < rows; r++)
            {
                string[] values = lines[r].Split(';',
                    StringSplitOptions.RemoveEmptyEntries);

                for (int c = 0; c < columns; c++)
                {
                    matrix[r, c] = int.Parse(values[c]);
                }
            }


            int col = 5;
            for (int r = 0; r < rows; r++)
            {
                if (matrix[r, col] > 0 && matrix[r, col] % 2 == 0)
                {
                    matrix[r, col] = 111;
                }
            }
            return matrix;
        }
    }
}