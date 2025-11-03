namespace Task2;

public class CalculatorTests
{
    // Simple cases

    [Test]
    public void TestSimpleSum()
    {
        var calculator = new Calculator(10, 20, "+");
        Assert.That(calculator.Calculate(), Is.EqualTo(30));
    }

    [Test]
    public void TestSimpleDifference()
    {
        var calculator = new Calculator(100, 50, "-");
        Assert.That(calculator.Calculate(), Is.EqualTo(50));
    }

    [Test]
    public void TestSimpleProduct()
    {
        var calculator = new Calculator(5, 12, "*");
        Assert.That(calculator.Calculate(), Is.EqualTo(60));
    }

    [Test]
    public void TestSimpleDivision()
    {
        var calculator = new Calculator(100, 20, "/");
        Assert.That(calculator.Calculate(), Is.EqualTo(5));
    }


    // More cases

    [Test]
    public void TestAdditionWithNegativeNumbers()
    {
        var calculator = new Calculator(-10, 5, "+");
        Assert.That(calculator.Calculate(), Is.EqualTo(-5));
    }

    [Test]
    public void TestSubtractionResultingNegative()
    {
        var calculator = new Calculator(5, 10, "-");
        Assert.That(calculator.Calculate(), Is.EqualTo(-5));
    }

    [Test]
    public void TestMultiplicationWithZero()
    {
        var calculator = new Calculator(0, 999, "*");
        Assert.That(calculator.Calculate(), Is.Zero);
    }

    [Test]
    public void TestDivisionResultingFraction()
    {
        var calculator = new Calculator(7, 2, "/");
        Assert.That(calculator.Calculate(), Is.EqualTo(3.5).Within(0.0001));
    }

    [Test]
    public void TestLargeNumberMultiplication()
    {
        var calculator = new Calculator(1e6, 1e6, "*");
        Assert.That(calculator.Calculate(), Is.EqualTo(1e12));
    }

    [Test]
    public void TestNegativeDivision()
    {
        var calculator = new Calculator(-100, 20, "/");
        Assert.That(calculator.Calculate(), Is.EqualTo(-5));
    }


    // Precision tests

    [Test]
    public void TestFloatingPointAddition()
    {
        var calculator = new Calculator(0.1, 0.2, "+");
        Assert.That(calculator.Calculate(), Is.EqualTo(0.3).Within(0.0001));
    }

    [Test]
    public void TestFloatingPointDivision()
    {
        var calculator = new Calculator(1, 3, "/");
        Assert.That(calculator.Calculate(), Is.EqualTo(0.33).Within(0.01));
    }


    // Invalid cases

    [Test]
    public void TestDivisionByZeroThrowsException()
    {
        var calculator = new Calculator(10, 0, "/");
        Assert.Throws<DivideByZeroException>(() => calculator.Calculate());
    }

    [Test]
    public void TestInvalidOperatorThrowsException()
    {
        var calculator = new Calculator(5, 5, "%");
        Assert.Throws<InvalidOperationException>(() => calculator.Calculate());
    }

    [Test]
    public void TestEmptyOperatorThrowsException()
    {
        var calculator = new Calculator(5, 5, "");
        Assert.Throws<InvalidOperationException>(() => calculator.Calculate());
    }
}