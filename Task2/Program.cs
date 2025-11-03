using Task2;

var sumCalc = new Calculator(40, 30, "+");
var diffCalc = new Calculator(10, 20, "-");
var prodCalc = new Calculator(100, 2, "*");
var divCalc = new Calculator(100, 25, "/");

Console.WriteLine($"Sum: {sumCalc.Calculate()}");
Console.WriteLine($"Difference: {diffCalc.Calculate()}");
Console.WriteLine($"Product: {prodCalc.Calculate()}");
Console.WriteLine($"Division: {divCalc.Calculate()}");

try
{
    new Calculator(50, 0, "/").Calculate();
}
catch (DivideByZeroException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    new Calculator(10, 20, "^").Calculate();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}