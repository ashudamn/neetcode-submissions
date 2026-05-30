public class Solution {
    public int[] TwoSum(int[] nums, int target) {
bool foundPair = false;
         int targetI = -1;
         int targetJ = -1;
        for(int i = 0; i < nums.Length; i++)
        {
            for(int j =i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    foundPair = true;
                    targetI = i;
                    targetJ = j; 
                    break;
                }
            }
                if (foundPair)
                {
                    break;
                }
        }
        return [targetI,targetJ];
    }
}
