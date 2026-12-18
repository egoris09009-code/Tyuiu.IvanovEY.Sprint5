using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.IvanovEY.Sprint5.Task5.V30.Lib
{
    public class DataService : ISprint5Task5V30
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] parts = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            int maxPrime = -1;

            for (int i = 0; i < parts.Length; i++)
            {
                double val = Convert.ToDouble(parts[i], CultureInfo.InvariantCulture);

                if (val == Math.Floor(val))
                {
                    int n = (int)val;
                    if (IsPrime(n) && n > maxPrime)
                    {
                        maxPrime = n;
                    }
                }
            }

            return maxPrime;
        }

        private bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0) return false;
            }
            return true;
        }
    }
}
