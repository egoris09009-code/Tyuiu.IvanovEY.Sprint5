using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.IO;
using Tyuiu.IvanovEY.Sprint5.Task7.V23.Lib;

namespace Tyuiu.IvanovEY.Sprint5.Task7.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadDataAndSave()
        {
            DataService ds = new DataService();

            string tempPath = Path.GetTempFileName();
            File.WriteAllText(tempPath, "Привет, World! This моя Первая программа.");

            string resPath = ds.LoadDataAndSave(tempPath);
            string resText = File.ReadAllText(resPath);

            Assert.AreEqual(", World! This   .", resText);

            File.Delete(tempPath);
            File.Delete(resPath);
        }
    }
}