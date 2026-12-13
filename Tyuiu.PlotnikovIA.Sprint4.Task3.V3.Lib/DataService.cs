using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task3.V3.Lib
{
    public class DataService : ISprint4Task3V3
    {
        // Используется двумерный массив (запятая внутри квадратных скобок)
        public int Calculate(int[,] array)
        {
            int count = 0;

            // Получаем количество строк (0) и столбцов (1)
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    // Проверка на нечетность
                    if (array[i, j] % 2 != 0)
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }
}