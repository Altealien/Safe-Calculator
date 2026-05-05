public class DivisionByZeroException : Exception
{
    public DivisionByZeroException(string message): base(message)
    {

    }
}

public class UnsupportedOperationException : Exception
{
    public string Operation { get; }

    public UnsupportedOperationException(string operation)
        : base($"'{operation}' is not a supported operation. Use +, -, *, or /.")
    {
        Operation = operation;
    }
}