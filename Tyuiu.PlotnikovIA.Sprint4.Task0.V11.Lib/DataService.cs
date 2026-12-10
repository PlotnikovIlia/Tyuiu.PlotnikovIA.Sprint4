using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task0.V30.Lib
{
    public class DataService : ISprint4Task0V30
    {
        public int GetSumEvenArrEl(int[] array)
        {
            var sum = 0;
            for(int i = 0; i < array.Length; i++)
                if (array[i] % 2 == 0)
                    sum += array[i];

            return sum;
        }
    }
}