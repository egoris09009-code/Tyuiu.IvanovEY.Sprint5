using System.Text.RegularExpressions;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.IvanovEY.Sprint5.Task7.V23.Lib
{
    public class DataService : ISprint5Task7V23
    {
        public string LoadDataAndSave(string path)
        {
            string text = File.ReadAllText(path);
            string result = Regex.Replace(text, @"\b[А-Яа-яЁё]+\b", "");

            string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V23.txt");
            File.WriteAllText(outPath, result);

            return outPath;
        }
    }
}
