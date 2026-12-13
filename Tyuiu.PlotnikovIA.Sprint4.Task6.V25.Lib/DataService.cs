using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.PlotnikovIA.Sprint4.Task6.V25.Lib
{
    public class DataService : ISprint4Task6V25
    {
        public int Calculate(string[] array)
        {
            // Используем класс Array (метод FindAll) для поиска строк длиной > 6
            string[] longWords = Array.FindAll(array, s => s.Length > 6);

            // Возвращаем количество найденных элементов
            return longWords.Length;
        }
    }
}