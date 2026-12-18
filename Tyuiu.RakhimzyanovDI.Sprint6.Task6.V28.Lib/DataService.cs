using System.Security.AccessControl;
using tyuiu.cources.programming.interfaces.Sprint6;
using System.IO;

namespace Tyuiu.RakhimzyanovDI.Sprint6.Task6.V28.Lib
{
    public class DataService : ISprint6Task6V28
    {   
        public string CollectTextFromFile(string path)
        {
            string resStr = "";
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] words = line.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (words.Length >= 2) 
                    { 
                        resStr = resStr + words[words.Length - 2] + " ";
                    }
                }
            }
            return resStr.Trim(); 
        }
    }
}
