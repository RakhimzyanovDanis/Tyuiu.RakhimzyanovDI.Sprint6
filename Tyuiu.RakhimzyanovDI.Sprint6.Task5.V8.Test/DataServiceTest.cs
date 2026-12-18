using Tyuiu.RakhimzyanovDI.Sprint6.Task5.V8.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task5.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = @"C:\Users\User\source\repos\Tyuiu.RakhimzyanovDI.Sprint6\Tyuiu.RakhimzyanovDI.Sprint6.Task5.V8\bin\Debug\net8.0-windows\InPutFileTask5V8.txt";

            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;
            Assert.AreEqual(wait, fileExists);
        }
    }
}
