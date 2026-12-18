using System;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task1.V20.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task1.V20
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            Console.Title = "Спринт #5 | Выполнил: Иванов Е.Ю. | ИСТНб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Класс File. Запись набора данных в текстовый файл                 *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #20                                                             *");
            Console.WriteLine("* Выполнил: Иванов Е.Ю. | ИСТНб-26-1                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дана функция F(x) = (5x + 2.5) / (sin(x) + 3) + 2x + cos(x).            *");
            Console.WriteLine("* Произвести табулирование f(x) на заданном диапазоне [-5; 5] с шагом 1.  *");
            Console.WriteLine("* Произвести проверку деления на ноль. При делении на ноль вернуть 0.     *");
            Console.WriteLine("* Результат сохранить в текстовый файл OutPutFileTask1.txt и вывести на   *");
            Console.WriteLine("* консоль в таблицу. Значения округлить до двух знаков после запятой.     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("* startValue = " + startValue);
            Console.WriteLine("* stopValue = " + stopValue);
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            string path = ds.SaveToFileTextData(startValue, stopValue);

            Console.WriteLine("Файл: " + path);
            Console.WriteLine("Создан!");
            Console.WriteLine();

            string[] lines = File.ReadAllLines(path);
            Console.WriteLine("+----------+----------+");
            Console.WriteLine("|    x     |   F(x)   |");
            Console.WriteLine("+----------+----------+");

            for (int i = 0; i < lines.Length; i++)
            {
                int x = startValue + i;
                Console.WriteLine($"| {x,8} | {lines[i],8} |");
            }

            Console.WriteLine("+----------+----------+");
            Console.ReadLine();
        }
    }
}