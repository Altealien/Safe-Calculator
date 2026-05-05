Console.Write("Enter first number: "); 
string rawA = Console.ReadLine()!; 
Console.Write("Enter operator (+, -, *, /): "); 
string op = Console.ReadLine()!; 
Console.Write("Enter second number: "); 
string rawB = Console.ReadLine()!;

double result = Calculate(double.Parse(rawA), double.Parse(rawB), op);
Console.WriteLine(result);

static double Calculate(double num1, double num2, string op)
{
    return op switch
    {
        "+" => num1 + num2,
        "-" => num1 - num2,
        "*" => num1 * num2,
        "/" => num1 / num2,
        _ => throw new ArgumentException("Operand isn't valid. Enter one of the following: +,-,*,/")
    };
}