using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task1.V20.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task1.V20.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();
            int startValue = -5;
            int stopValue = 5;

            string path = ds.SaveToFileTextData(startValue, stopValue);
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}