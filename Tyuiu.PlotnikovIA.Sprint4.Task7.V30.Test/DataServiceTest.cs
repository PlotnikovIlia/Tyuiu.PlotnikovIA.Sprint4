using Tyuiu.PlotnikovIA.Sprint4.Task7.V30.Lib;

namespace Tyuiu.PlotnikovIA.Sprint4.Task7.V30.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();

            string str = "684259137159648";

            var res = ds.Calculate(str);

            // Ожидаемое значение: 73728
            Assert.AreEqual(73728, res);
        }
    }
}