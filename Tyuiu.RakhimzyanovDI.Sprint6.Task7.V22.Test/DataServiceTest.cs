using System.IO;
using Tyuiu.RakhimzyanovDI.Sprint6.Task7.V22.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task7.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {

            string path = Path.Combine(Path.GetTempPath(), "InPutFileTask7V22.csv");
            File.WriteAllText(path,
    "1;2;3;4;5;6\n" +
    "7;8;9;10;11;12\n" +
    "-2;-4;-6;-8;-10;-12\n" +
    "0;1;0;1;0;3\n");

            var ds = new DataService();
            int[,] result = ds.GetMatrix(path);

            int[,] wait = {
                { 1, 2, 3, 4, 5, 111 },
                { 7, 8, 9, 10, 11, 111 },
                { -2, -4, -6, -8, -10, -12 },
                { 0, 1, 0, 1, 0, 3 }
            };


            for (int r = 0; r < result.GetLength(0); r++)
            {
                for (int c = 0; c < result.GetLength(1); c++)
                {
                    Assert.AreEqual(wait[r, c], result[r, c],
                        $"Ошибка в ячейке [{r},{c}]: ожидалось {wait[r, c]}, получено {result[r, c]}");
                }
            }

            File.Delete(path);
        }
    }
}