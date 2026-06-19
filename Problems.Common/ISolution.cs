namespace Common;

public interface ISolution<TInput, TResult>
{
    TResult Solve(TInput nums);
}