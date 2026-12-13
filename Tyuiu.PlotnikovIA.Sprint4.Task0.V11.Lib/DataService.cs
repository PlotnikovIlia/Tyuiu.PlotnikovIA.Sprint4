using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task0.V11.Lib
{
    public class DataService : ISprint4Task0V11
    {
        // Типичное название метода для таких задач
        public int GetMultOddArrEl(int[] array)
        {
            // Инициализируем произведение единицей (нейтральный элемент умножения)
            int product = 1;
            bool foundOdd = false;

            for (int i = 0; i < array.Length; i++)
            {
                // Если элемент нечетный
                if (array[i] % 2 != 0)
                {
                    product *= array[i];
                    foundOdd = true;
                }
            }

            // Если нечетных элементов не было, вернем 0 (хотя в данном массиве они есть)
            return foundOdd ? product : 0;
        }
    }
}