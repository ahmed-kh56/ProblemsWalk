using Common;

namespace Problems.Common;

public abstract class Problem<TInput, TResult> : IProblem
{
    public abstract IEnumerable<TestCase<TInput, TResult>> TestCases { get; }

    public abstract ISolution<TInput, TResult> Solution { get; }

    public void Run()
    {
        foreach (var testCase in TestCases)
        {
            var actual = Solution.Solve(testCase.Input);

            Console.WriteLine(
                $"Expected = {testCase.Expected}, Actual = {actual}");
        }
    }
}
public interface IProblem
{
    void Run();
}