double a = 10;
double b = 5;
string op = "&";

double result = Calculate(a, b, op);
Console.WriteLine(result);

double Calculate(double num1, double num2, string op)
{
    return op switch
    {
        "+" => a + b,
        "-" => a - b,
        "*" => a * b,
        "/" => a / b,
        _ => throw new ArgumentException("Operand isn't valid. Enter one of the following: +,-,*,/")
    };
}