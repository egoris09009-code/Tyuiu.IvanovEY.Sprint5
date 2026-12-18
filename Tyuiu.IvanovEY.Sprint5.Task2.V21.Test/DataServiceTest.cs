using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task2.V21.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task2.V21.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();
            int[,] matrix = new int[3, 3]
            {
                { 4, 8, 5 },
                { 6, 3, 2 },
                { 9, 4, 5 }
            };

            string path = ds.SaveToFileTextData(matrix);
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}