using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TsafakA.Sprint1.Task5.V6.Lib;

namespace Tyuiu.TsafakA.Sprint1.Task5.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod] public void FirstDayIsMonday() { Assert.AreEqual(1, new DataService().Calculate(1)); }
        [TestMethod] public void SeventhDayIsSunday() { Assert.AreEqual(7, new DataService().Calculate(7)); }
        [TestMethod] public void EighthDayIsMonday() { Assert.AreEqual(1, new DataService().Calculate(8)); }
        [TestMethod] public void Day365IsMonday() { Assert.AreEqual(1, new DataService().Calculate(365)); }
        [TestMethod] public void Day366IsTuesday() { Assert.AreEqual(2, new DataService().Calculate(366)); }
    }
}
