using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task7.V30.Lib
{
    public class DataService : ISprint4Task7V30
    {
        public int Calculate(string str)
        {
            // Создаем матрицу 5 на 3
            int[,] matrix = new int[5, 3];
            int index = 0;

            // Преобразуем строку в матрицу
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    // Преобразуем символ в число (char - '0' дает числовое значение цифры)
                    matrix[i, j] = str[index] - '0';
                    index++;
                }
            }

            // Инициализируем произведение единицей (нейтральный элемент умножения)
            int product = 1;

            // Считаем произведение четных чисел
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 3; j++)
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