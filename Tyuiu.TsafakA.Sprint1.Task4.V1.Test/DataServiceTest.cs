using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TsafakA.Sprint1.Task4.V1.Lib;
namespace Tyuiu.TsafakA.Sprint1.Task4.V1.Test { [TestClass] public class DataServiceTest { [TestMethod] public void Calculate_ReturnsExpectedValue() { Assert.AreEqual(0.25, new DataService().Calculate(0), 1e-10); } } }
