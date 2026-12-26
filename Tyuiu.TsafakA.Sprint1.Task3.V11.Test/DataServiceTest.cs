using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TsafakA.Sprint1.Task3.V11.Lib;
namespace Tyuiu.TsafakA.Sprint1.Task3.V11.Test { [TestClass] public class DataServiceTest { [TestMethod] public void TriangleArea_ReturnsExpectedArea() { Assert.AreEqual(5.5, new DataService().TriangleArea(2,5,1,7,5,3), 1e-10); } } }
