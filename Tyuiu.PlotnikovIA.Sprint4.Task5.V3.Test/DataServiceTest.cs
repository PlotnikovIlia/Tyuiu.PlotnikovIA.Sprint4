using Tyuiu.PlotnikovIA.Sprint4.Task5.V3.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task5.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Массив с отрицательными значениями для теста
            int[,] inputArray = new int[,]
            {
                { -5,  4, -3,  2, -1 },
                {  0, -2,  3,  1, -4 },
                {  4,  4, -5,  0,  2 },
                { -1, -1,  2,  3, -3 },
                {  1,  2,  3,  4, -5 }
            };

            // Ожидаемый массив (отрицательные заменены на 0)
            int[,] expectedArray = new int[,]
            {
                { 0, 4, 0, 2, 0 },
                { 0, 0, 3, 1, 0 },
                { 4, 4, 0, 0, 2 },
                { 0, 0, 2, 3, 0 },
                { 1, 2, 3, 4, 0 }
            };

            var actual = ds.Calculate(inputArray);

            // Проверяем каждый элемент массива
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    Assert.AreEqual(expectedArray[i, j], actual[i, j], $"Несовпадение в ячейке [{i},{j}]");
                }
            }
        }
    }
}