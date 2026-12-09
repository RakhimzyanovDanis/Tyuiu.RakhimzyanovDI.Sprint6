using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task3.V13.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] waitMatrix = new int[5, 5]
            {
                { 3, -15, 12, 5, -5 },
                { -16, -12, 30, -3, 17 },
                { 17, 22, -3, 32, -11 },
                { 9, 28, 1, -9, -2 },
                { -7, 34, -2, 25, 5 }
            };

            int[,] matrix = new int[5, 5]
            {
                { -7, 34, -2, 25, 5 },
                { -16, -12, 30, -3, 17 },
                { 3, -15, 12, 5, -5 },
                { 17, 22, -3, 32, -11 },
                { 9, 28, 1, -9, -2 }
            };

            int[,] res = ds.Calculate(matrix);

            // сравниваем по элементам, чтобы при ошибке тест показал, где именно разошлось
            for (int i = 0; i < res.GetLength(0); i++)
            {
                for (int j = 0; j < res.GetLength(1); j++)
                {
                    Assert.AreEqual(waitMatrix[i, j], res[i, j]);
                }
            }
        }
    }
}