using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task1.V2.Lib
{
    public class DataService : ISprint4Task1V2
    {
        public int Calculate(int[] array)
        {
            var sum = 0;
            for (int i = 0; i < array.Length; i++)
                if (array[i] % 2 != 0)
                    sum += array[i];

            return sum;
        }
    }
}