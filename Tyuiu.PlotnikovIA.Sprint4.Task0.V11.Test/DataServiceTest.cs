using Tyuiu.PlotnikovIA.Sprint4.Task0.V11.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task0.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            int[] array = { 8, 9, 5, 4, 3, 2, 1, 0, 5, 7 };

            var res = ds.GetMultOddArrEl(array);

            // Ожидаемое значение: 4725
            Assert.AreEqual(4725, res);
        }
    }
}