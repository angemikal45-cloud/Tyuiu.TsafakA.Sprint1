using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.TsafakA.Sprint1.Task4.V1.Lib { public class DataService : ISprint1Task4V1 { public double Calculate(double x) { double d=x+2.0; if (d==0) throw new System.DivideByZeroException(); return 1.0/(d*d); } } }
