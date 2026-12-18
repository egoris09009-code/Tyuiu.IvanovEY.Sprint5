using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task3.V14.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task3.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidSaveToFileTextData()
        {
            DataService ds = new DataService();
            int x = 3;

            string path = ds.SaveToFileTextData(x);
            FileInfo fileInfo = new FileInfo(path);
            bool fileExists = fileInfo.Exists;
            bool wait = true;

            Assert.AreEqual(wait, fileExists);
        }
    }
}