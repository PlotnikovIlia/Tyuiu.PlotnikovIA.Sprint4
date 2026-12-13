using Tyuiu.PlotnikovIA.Sprint4.Task2.V12.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task2.V12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы (генерация)                                    *");
            Console.WriteLine("* Задание #2                                                              *");
            Console.WriteLine("* Вариант #12                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан одномерный целочисленный массив на 14 элементов заполненный         *");
            Console.WriteLine("* случайными в диапазоне от 4 до 9 подсчитать сумму нечетных элементов    *");
            Console.WriteLine("* массива.                                                                *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            // Создаем массив на 14 элементов
            int[] array = new int[14];
            Random rnd = new Random();

            // Заполняем массив случайными числами от 4 до 9
            // Внимание: Random.Next(min, max) генерирует от min до max-1, поэтому пишем (4, 10)
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rnd.Next(4, 10);
            }

            Console.WriteLine("Сгенерированный массив: {" + string.Join(", ", array) + "}");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод. Если он называется иначе, замените Calculate на нужное имя
            Console.WriteLine("Сумма нечетных элементов: " + ds.Calculate(array));

            Console.Read();
        }
    }
}