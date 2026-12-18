using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.IvanovEY.Sprint5.Task2.V21.Lib
{
    public class DataService : ISprint5Task2V21
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask2.csv";

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] % 2 != 0)
                    {
                        matrix[i, j] = 0;
                    }
                }
            }

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (j == matrix.GetLength(1) - 1)
                    {
                        sb.Append(matrix[i, j]);
                    }
                    else
                    {
                        sb.Append(matrix[i, j] + ";");
                    }
                }
                if (i != matrix.GetLength(0) - 1)
                {
                    sb.Append(Environment.NewLine);
                }
            }

            File.WriteAllText(path, sb.ToString());
            return path;
        }
    }
}
