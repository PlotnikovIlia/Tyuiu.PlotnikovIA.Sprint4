using Tyuiu.PlotnikovIA.Sprint4.Task6.V25.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task6.V25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();

            Console.Title = "Спринт #4 | Выполнил: Плотников И. А. | НТм25-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #4                                                               *");
            Console.WriteLine("* Тема: Класс Array                                                       *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #25                                                             *");
            Console.WriteLine("* Выполнил: Плотников Илья Алексеевич | НТм25-1                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дан строковый массив данных [\"Теннис\", \"Футбол\", \"Крикет\",           *");
            Console.WriteLine("* \"Баскетбол\", \"Бейсбол\", \"Регби\", \"Хоккей\"]. Используя класс Array   *");
            Console.WriteLine("* подсчитайте количество элементов, длина которых больше 6.               *");
            Console.WriteLine("*                                                                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            string[] array = { "Теннис", "Футбол", "Крикет", "Баскетбол", "Бейсбол", "Регби", "Хоккей" };

            Console.WriteLine("Исходный массив: {" + string.Join(", ", array) + "}");

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            // Вызываем метод. Если он называется иначе, замените Calculate на нужное имя
            Console.WriteLine("Количество элементов, длина которых больше 6: " + ds.Calculate(array));

            Console.Read();
        }
    }
}