using Common;
using Problems.Common;

namespace TowPointers
{
    internal class RemoveDuplicatesFromSortedArray2Solution
    : ISolution<int[], int>
    {
        public List<Func<int[], int>> ObsoleteSolutions => new List<Func<int[], int>>();

        public static int RemoveDuplicates2(int[] nums)
        {

            if (nums == null || nums.Length == 0)
                return 0;

            var len = nums.Length;
            if (len == 1) return 1;

            var lower = 0;

            int firstShow = int.MinValue;
            int moreShow = int.MinValue;

            for (int upper = 0; upper < len; upper++)
            {
                if (moreShow != nums[upper] &&
                    firstShow == nums[upper])
                {
                    nums[lower++] = nums[upper];
                    moreShow = nums[lower - 1];
                }
                else if (firstShow != nums[upper])
                {
                    nums[lower++] = nums[upper];
                    firstShow = nums[lower - 1];
                }
            }
            return lower;
        }

        public int Solve(int[] input)
        {
            return RemoveDuplicates(input);
        }

        private int RemoveDuplicates(int[] nums)
        {
            if (nums.Length <= 2)
                return nums.Length;

            var len = nums.Length;

            var lower = 2;
            for (int upper = 2; upper < len; upper++)
            {
                if (nums[lower - 2] != nums[upper])
                    nums[lower++] = nums[upper];
            }
            return lower;
        }
    }

    public class RemoveDuplicatesFromSortedArray2Problem : Problem<int[], int>
    {
        public override IEnumerable<TestCase<int[], int>> TestCases =>
        [
            new()
            {
                Input = [1, 2, 3, 3, 3, 4, 4, 4, 5, 6, 6, 6, 6, 7],
                Expected = 10
            },

            new()
            {
                Input = [1, 1, 1, 2, 2, 3],
                Expected = 5
            },

            new()
            {
                Input = [0, 0, 1, 1, 1, 1, 2, 3, 3],
                Expected = 7
            }
        ];

        public override ISolution<int[], int> Solution =>
            new RemoveDuplicatesFromSortedArray2Solution();
    }



}
