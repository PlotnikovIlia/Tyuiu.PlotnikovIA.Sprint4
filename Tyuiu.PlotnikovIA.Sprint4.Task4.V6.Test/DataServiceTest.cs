using Tyuiu.PlotnikovIA.Sprint4.Task4.V6.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task4.V6.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            int[,] inputArray = new int[,]
            {
                { 7, 6, 6, 6, 9 },
                { 4, 4, 4, 9, 4 },
                { 5, 5, 5, 6, 5 },
                { 4, 9, 5, 9, 7 },
                { 6, 9, 5, 6, 7 }
            };

            int[,] expectedArray = new int[,]
            {
                { 0, 6, 6, 6, 0 },
                { 4, 4, 4, 0, 4 },
                { 0, 0, 0, 6, 0 },
                { 4, 0, 0, 0, 0 },
                { 6, 0, 0, 6, 0 }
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
