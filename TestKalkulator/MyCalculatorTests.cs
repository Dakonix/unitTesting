namespace TestKalkulator
{
    public class CalculatorTests
    {
        [Test]
        public void Add_ShouldReturnSum()
        {
            Calculator calculator = new Calculator();
            int result = calculator.Add(1, 2);
            Assert.AreEqual(3, result);
        }
        [Test]
        public void Subtract_ShouldReturnDifference()
        {
            Calculator calculator = new Calculator();
            int result = calculator.Subtract(1, 6);
            Assert.AreEqual(-5, result);
        }
        [Test]
        public void Multiply_ShouldReturnProduct()
        {
            Calculator calculator = new Calculator();
            int result = calculator.Multiply(5, 4);
            Assert.AreEqual(20, result);
        }
        [Test]
        public void Divide_ShouldReturnQuotient()
        {
            Calculator calculator = new Calculator();
            int result = calculator.Divide(45, 9);
            Assert.AreEqual(5, result);
        }
        [Test]
        public void Factor_ShouldReturnFactorial()
        {
            Calculator calculator = new Calculator();
            int result = calculator.Factor(4);
            Assert.AreEqual(24, result);
        }
        [Test]
        public void DivideByZero_ShouldReturnDivideByZeroEx()
        {
            Calculator calculator = new Calculator();
            Assert.Throws<DivideByZeroException>(() => calculator.Divide(332, 0));
        }
        [Test]
        public void FactorByLessThanZero_ShouldReturnSilniaEx()
        {
            Calculator calculator = new Calculator();
            Assert.Throws<SilniaException>(() => calculator.Factor(-3));
        }
    }
}