using System;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task3.V14.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task3.V14
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int x = 3;

            Console.Title = "Спринт #5 | Выполнил: Иванов Е.Ю. | ИСТНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Потоковый метод записи данных в бинарный файл                     *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #14                                                             *");
            Console.WriteLine("* Выполнил: Иванов Е.Ю. | ИСТНб-26-1                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дано выражение y(x) = 4x^3 / (x^3 - 1). Вычислить его значение при      *");
            Console.WriteLine("* x = 3, результат сохранить в бинарный файл OutPutFileTask3.bin и        *");
            Console.WriteLine("* вывести на консоль. Округлить до трёх знаков после запятой.             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("* x = " + x);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            string res = ds.SaveToFileTextData(x);
            Console.WriteLine("Файл: " + res);
            Console.WriteLine("Создан!");
            Console.WriteLine();

            double result;
            using (BinaryReader reader = new BinaryReader(File.Open(res, FileMode.Open)))
            {
                result = reader.ReadDouble();
            }

            Console.WriteLine(result);
            Console.WriteLine("***************************************************************************");
            Console.ReadLine();
        }
    }
}