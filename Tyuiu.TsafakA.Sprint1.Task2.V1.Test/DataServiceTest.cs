using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.TsafakA.Sprint1.Task2.V1.Lib;
namespace Tyuiu.TsafakA.Sprint1.Task2.V1.Test { [TestClass] public class DataServiceTest { [TestMethod] public void ConvertKmToM_ReturnsMilesRoundedToThreeDecimals() { Assert.AreEqual(6.215, new DataService().ConvertKmToM(10), 1e-10); } } }
