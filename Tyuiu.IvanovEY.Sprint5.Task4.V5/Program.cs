using System;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task4.V5.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task4.V5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #5 | Выполнил: Иванов Е.Ю. | ИСТНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Чтение данных из текстового файла                                 *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #5                                                              *");
            Console.WriteLine("* Выполнил: Иванов Е.Ю. | ИСТНб-26-1                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан файл C:\\DataSprint5\\InPutDataFileTask4V5.txt в котором есть          *");
            Console.WriteLine("* вещественное значение. Прочитать значение из файла и подставить вместо  *");
            Console.WriteLine("* X в формуле y = 4.26x / sin(x). Вычислить значение по формуле           *");
            Console.WriteLine("* (полученное значение округлить до трёх знаков после запятой) и вернуть  *");
            Console.WriteLine("* полученный результат на консоль.                                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string path = Path.Combine("C:\\", "DataSprint5", "InPutDataFileTask4V5.txt");

            Console.WriteLine("Путь к файлу: " + path);

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл не найден! Убедитесь, что он лежит по пути: " + path);
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Содержимое файла: " + File.ReadAllText(path));

            Console.WriteLine();
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            double res = ds.LoadFromDataFile(path);

            Console.WriteLine("Результат = " + res);

            Console.ReadKey();
        }
    }
}