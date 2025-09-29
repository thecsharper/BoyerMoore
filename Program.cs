var solution = new Solution();

// Test cases
int[][] tests = { [1, 2, 1, 1, 3, 4, 0], [3, 3, 3, 2, 4] };
foreach (var test in tests)
{
    try
    {
        var majority = solution.FindMajorityElement(test);
        Console.WriteLine($"Majority element in [{string.Join(", ", test)}]: {majority}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

public class Solution
{
    public int FindMajorityElement(int[] nums)
    {
        if (nums == null || nums.Length == 0) throw new ArgumentException("Array cannot be null or empty.");

        var candidate = nums[0]; // Initial candidate
        var count = 1;           // Count of candidate

        // Boyer-Moore Voting Algorithm
        for (var i = 1; i < nums.Length; i++)
        {
            if (count == 0)
            {
                candidate = nums[i];
                count = 1;
            }
            else if (nums[i] == candidate)
            {
                count++;
            }
            else
            {
                count--;
            }
        }

        return candidate; // Majority element by assumption
    }
}