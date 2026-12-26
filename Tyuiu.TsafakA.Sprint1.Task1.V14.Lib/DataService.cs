using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.TsafakA.Sprint1.Task1.V14.Lib { public class DataService : ISprint1Task1V14 { public double Calculate(double a, double b, double c) { if (c == 0 || b + c == 0) throw new System.DivideByZeroException(); return a * b / c + a / (b + c); } } }
