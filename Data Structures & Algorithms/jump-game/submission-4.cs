public class Solution {
    public bool CanJump(int[] nums) {
    
        var maxJump = 0;
        for (var i = 0; i < nums.Length; i++)
        {
            if (i > maxJump)
                return false;
            
            maxJump = Math.Max(maxJump, nums[i]+i);
            if (maxJump >= nums.Length - 1)
                return true;
        }

        return true;
    }
}
