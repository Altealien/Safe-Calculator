Console.Write("Enter first number: ");
string rawA = Console.ReadLine()!;
Console.Write("Enter operator (+, -, *, /): ");
string op = Console.ReadLine()!;
Console.Write("Enter second number: ");
string rawB = Console.ReadLine()!;

try
{
    double num1 = double.Parse(rawA);
    double num2 = double.Parse(rawB);
    double result = Calculate(num1, num2, op);
    Console.WriteLine(result);
}
catch (DivisionByZeroException e)
{
    Console.WriteLine(e.Message);
}
catch (FormatException)
{
    Console.WriteLine("That's not a valid number.");
}
finally
{
    Console.WriteLine("Calculator session ended!");
}


static double Calculate(double num1, double num2, string op)
{
    return op switch
    {
        "+" => num1 + num2,
        "-" => num1 - num2,
        "*" => num1 * num2,
        "/" => num2 == 0 ? throw new DivisionByZeroException("Cannot divide by zero") : num1 / num2,
        _ => throw new ArgumentException("Operand isn't valid. Enter one of the following: +,-,*,/")
    };
}