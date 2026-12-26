using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TsafakA.Sprint1.Task1.V14.Lib;
namespace Tyuiu.TsafakA.Sprint1.Task1.V14.Test { [TestClass] public class DataServiceTest { [TestMethod] public void Calculate_ReturnsExpectedValue() { Assert.AreEqual(1.7857142857142856, new DataService().Calculate(2,3,4), 1e-10); } } }
