using Tyuiu.PlotnikovIA.Sprint4.Task6.V25.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task6.V25.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            string[] array = { "Теннис", "Футбол", "Крикет", "Баскетбол", "Бейсбол", "Регби", "Хоккей" };

            var res = ds.Calculate(array);

            // Ожидаемое значение: 2 ("Баскетбол" и "Бейсбол")
            Assert.AreEqual(2, res);
        }
    }
}
