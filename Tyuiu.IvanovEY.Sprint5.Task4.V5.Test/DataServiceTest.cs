using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task4.V5.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task4.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, "3.25");

            double expected = -127.963;
            double res = ds.LoadFromDataFile(tempPath);

            Assert.AreEqual(expected, res, 0.001);

            File.Delete(tempPath);
        }
    }
}