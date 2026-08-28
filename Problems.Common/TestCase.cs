namespace Problems.Common;

public class TestCase<TInput, TResult>
{
    public required TInput Input { get; init; }
    public required TResult Expected { get; init; }
}
public class TestCase<TInput1, TInput2, TResult>
{
    public required TInput1 Input1 { get; init; }
    public required TInput2 Input2 { get; init; }
    public required TResult Expected { get; init; }
}
