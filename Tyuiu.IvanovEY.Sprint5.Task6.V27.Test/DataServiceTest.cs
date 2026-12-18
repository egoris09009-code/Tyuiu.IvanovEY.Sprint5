using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task6.V27.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task6.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();

            File.WriteAllText(tempPath, "это просто 487 строка 432123 с 34509 циф 324 ра 23 ми");

            int expected = 2;

            int res = ds.LoadFromDataFile(tempPath);

            Assert.AreEqual(expected, res);

            File.Delete(tempPath);
        }
    }
}