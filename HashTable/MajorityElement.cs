using Common;
using Problems.Common;

namespace HashTable
{
    internal class MajorityElementSolution : ISolution<int[], int>
    {
        public List<Func<int[], int>> ObsoleteSolutions => new List<Func<int[], int>>
        {
            Solve1
        };

        public int Solve1(int[] nums)
        {
            if (nums.Length <= 2) return nums[0];
            var countSet = new Dictionary<int, long>();
            int higher = -1;
            countSet.Add(higher, 0);
            for (int i = 0; i < nums.Length; i++)
            {
                if (countSet.TryGetValue(nums[i], out var element) && element >= nums.Length / 2)
                    return nums[i];
                if (countSet.TryGetValue(nums[i], out var item))
                {
                    if (countSet[nums[i]] >= countSet[higher])
                        higher = nums[i];
                }
                else
                {
                    countSet.Add(nums[i], 1);
                    if (1 >= countSet[higher])
                        higher = nums[i];
                }
                countSet[nums[i]]++;
            }
            return higher;
        }
        public int Solve(int[] nums)
        {
            if (nums.Length <= 2) return nums[0];

            var candidate = nums[0];
            var count = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (count == 0)
                    candidate = nums[i];
                if (nums[i] == candidate)
                    count++;
                else
                    count--;
            }
            return candidate;

        }
    }
    public class MajorityElementProblem : Problem<int[], int>
    {
        public override IEnumerable<TestCase<int[], int>> TestCases => new List<TestCase<int[], int>>
        {
            // Standard cases
            new() { Input = new[] { 3, 2, 3 }, Expected = 3 },
            new() { Input = new[] { 2, 2, 1, 1, 1, 2, 2 }, Expected = 2 },
            
            // Single element array
            new() { Input = new[] { 1 }, Expected = 1 },
            
            // All elements are identical
            new() { Input = new[] { 5, 5, 5, 5 }, Expected = 5 },
            
            // Negative numbers included
            new() { Input = new[] { -1, 1, -1, -1, 2 }, Expected = -1 },
            new() { Input = new[] { -10, -10, -10, 5, 5 }, Expected = -10 },
            
            // Large inputs with clear majority
            new() { Input = new[] { 4, 4, 2, 4, 3, 4, 4, 1, 4 }, Expected = 4 }
        };
        public override ISolution<int[], int> Solution => new MajorityElementSolution();
    }
}
