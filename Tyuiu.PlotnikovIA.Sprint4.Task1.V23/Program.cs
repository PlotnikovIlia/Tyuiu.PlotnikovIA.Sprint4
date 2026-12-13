using Tyuiu.PlotnikovIA.Sprint4.Task1.V23.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task1.V23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Одномерные массивы                                                *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #23                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан одномерный целочисленный массив на 17 элементов заполненный         *");
            Console.WriteLine("* значениями с клавиатуры в диапазоне от 4 до 9 подсчитать сумму четных   *");
            Console.WriteLine("* элементов массива.                                                      *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            int[] array = new int[17];

            Console.WriteLine("Введите 17 целых чисел (от 4 до 9):");
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"Элемент {i + 1}: ");
                var input = Console.ReadLine();

                if (input is null)
                {
                    Console.WriteLine("Введите нормально в следующий раз");
                    return;
                }

                array[i] = Convert.ToInt32(input);
            }

            Console.WriteLine("\nВведенный массив: {" + string.Join(", ", array) + "}");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод. Если он называется иначе, замените Calculate на нужное имя
            Console.WriteLine("Сумма четных элементов: " + ds.Calculate(array));

            Console.Read();
        }
    }
}