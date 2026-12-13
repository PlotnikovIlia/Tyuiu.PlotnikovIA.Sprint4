using Tyuiu.PlotnikovIA.Sprint4.Task1.V23.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task1.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            int[] array = { 9, 9, 5, 6, 5, 4, 4, 5, 8, 7, 6, 8, 7, 5, 9, 9, 9 };

            var res = ds.Calculate(array);

            // Ожидаемое значение: 36
            Assert.AreEqual(36, res);
        }
    }
}