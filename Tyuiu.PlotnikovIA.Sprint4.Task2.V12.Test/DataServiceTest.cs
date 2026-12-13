using Tyuiu.PlotnikovIA.Sprint4.Task2.V12.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task2.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            // Фиксированный массив для проверки логики
            // Нечетные элементы: 5, 7, 9, 5, 7, 9, 5. Их сумма: 47
            int[] array = { 4, 5, 6, 7, 8, 9, 4, 5, 6, 7, 8, 9, 4, 5 };

            var res = ds.Calculate(array);

            // Ожидаемое значение: 47
            Assert.AreEqual(47, res);
        }
    }
}