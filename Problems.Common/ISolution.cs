namespace Common;

public interface ISolution<TInput, TResult>
{
    TResult Solve(TInput nums);
    List<Func<TInput, TResult>> ObsoleteSolutions { get; }
}