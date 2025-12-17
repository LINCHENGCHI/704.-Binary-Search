namespace _704._Binary_Search
{
    internal class Program
    {
        static void Main()
        {
            Solution s = new Solution();

            int[] nums = { -1, 0, 3, 5, 9, 12 };
            int target = 9;

            int result = s.Search(nums, target);
            Console.WriteLine(result); // 輸出 4
        }
    }

    public class Solution
    {
        public int Search(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (nums[mid] == target)
                    return mid;
                if (nums[mid] < target)
                    left = mid + 1;
                else
                    right = mid - 1;
            }

            return -1;
        }
    }
}
//LeetCode解
/*
public class Solution {
    public int Search(int[] nums, int target) {
        int left = 0;
        int right = nums.Length - 1;

        while (left <= right) {
            int mid = left + (right - left) / 2;

            if (nums[mid] == target) {
                return mid;
            }
            else if (nums[mid] < target) {
                left = mid + 1;
            }
            else {
                right = mid - 1;
            }
        }

        return -1;
    }
}

*/

//LeetCode極簡解
/*
public class Solution {
    public int Search(int[] nums, int target) {
        int l = 0, r = nums.Length - 1;

        while (l <= r) {
            int m = (l + r) / 2;
            if (nums[m] == target) return m;
            if (nums[m] < target) l = m + 1;
            else r = m - 1;
        }

        return -1;
    }
}

*/
/*
public class Solution {
    public int Search(int[] nums, int target) {
        for (int i = 0 ; i < nums.Length; i ++)
        {
            if ( nums[ i ] == target)
            {
                return i;
            }
        }
    return -1;

    }
}
*/