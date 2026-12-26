using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.TsafakA.Sprint1.Task5.V6.Lib
{
    public class DataService : ISprint1Task5V6
    {
        public int Calculate(int value)
        {
            if (value < 1 || value > 366)
                throw new System.ArgumentOutOfRangeException(nameof(value), "k должно быть от 1 до 366.");

            // 1 января — понедельник; дни недели повторяются каждые 7 дней.
            return ((value - 1) % 7) + 1;
        }
    }
}
