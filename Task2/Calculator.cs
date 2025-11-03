namespace Task2;

public class Calculator(double a, double b, string operation)
{
    public double Calculate()
    {
        return operation switch
        {
            "+" => a + b,
            "-" => a - b,
            "*" => a * b,
            "/" => b != 0 ? a / b : throw new DivideByZeroException("/ by zero"),
            _ => throw new InvalidOperationException($"Invalid operation: {operation}")
        };
    }
}