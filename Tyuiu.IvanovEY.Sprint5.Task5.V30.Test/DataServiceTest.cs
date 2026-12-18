using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task5.V30.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task5.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, "8 20 2 4.45 19.58 10 1 -1 4.29 -7.47 -6.91 0 20 5.24 -7.65 -1.97 6.64 3.67 6 13.61");

            double expected = 2;
            double res = ds.LoadFromDataFile(tempPath);

            Assert.AreEqual(expected, res);

            File.Delete(tempPath);
        }
    }
}