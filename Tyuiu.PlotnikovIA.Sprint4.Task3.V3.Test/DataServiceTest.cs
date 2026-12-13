using Tyuiu.PlotnikovIA.Sprint4.Task3.V3.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task3.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            int[,] array = new int[,]
            {
                { 9, 4, 5, 4, 8 },
                { 7, 6, 7, 7, 4 },
                { 4, 4, 3, 5, 6 },
                { 6, 5, 9, 4, 9 },
                { 9, 7, 8, 7, 7 }
            };

            var res = ds.Calculate(array);

            // Ожидаемое значение: 14
            Assert.AreEqual(14, res);
        }
    }
}