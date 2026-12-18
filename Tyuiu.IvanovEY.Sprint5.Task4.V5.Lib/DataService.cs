using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.IvanovEY.Sprint5.Task4.V5.Lib
{
    public class DataService : ISprint5Task4V5
    {
        public double LoadFromDataFile(string path)
        {
            string strX = File.ReadAllText(path).Replace(',', '.').Trim();
            double x = Convert.ToDouble(strX, CultureInfo.InvariantCulture);

            double y = (4.26 * x) / Math.Sin(x);
            y = Math.Round(y, 3);

            return y;
        }
    }
}
