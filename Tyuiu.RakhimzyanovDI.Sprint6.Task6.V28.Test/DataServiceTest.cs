using Tyuiu.RakhimzyanovDI.Sprint6.Task6.V28.Lib;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task6.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckedExistsFile()
        {
            string path = Path.Combine(Path.GetTempPath(), "InPutDataFileTask6V28.txt");
            File.WriteAllText(path, "один два три четыре\n пять шесть\n семь\n");

            bool fileExists = File.Exists(path);
            Assert.AreEqual(true, fileExists);
            File.Delete(path);
        }
    }
}   
