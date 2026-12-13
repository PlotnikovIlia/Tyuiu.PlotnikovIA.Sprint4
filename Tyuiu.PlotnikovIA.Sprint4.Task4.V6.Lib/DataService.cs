using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task4.V6.Lib
{
    public class DataService : ISprint4Task4V6
    {
        public int[,] Calculate(int[,] array)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    // Если элемент нечетный, заменяем его на 0
                    if (array[i, j] % 2 != 0)
                    {
                        array[i, j] = 0;
                    }
                }
            }

            // Возвращаем измененный массив
            return array;
        }
    }
}