using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task7.V30.Lib
{
    public class DataService : ISprint4Task7V30
    {
        // Сигнатура под интерфейс: (int rows, int cols, string str)
        public int Calculate(int rows, int cols, string str)
        {
            // Создаем матрицу rows на cols
            int[,] matrix = new int[rows, cols];
            int index = 0;

            // Преобразуем строку в матрицу
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    // Преобразуем символ в число
                    matrix[i, j] = str[index] - '0';
                    index++;
                }
            }

            // Инициализируем произведение единицей
            int product = 1;

            // Считаем произведение четных чисел
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] % 2 == 0)
                    {
                        product *= matrix[i, j];
                    }
                }
            }

            return product;
        }
    }
}