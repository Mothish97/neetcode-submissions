public class Solution {
    public int MaxSubArray(int[] nums) 
    {

        var res = int.MinValue;
        var cur = 0;

        foreach(var n in nums)
        {
            var add = cur + n;

            if(n > add)
            {
                cur = n;
            }
            else{
                cur = add;
            }
            res = Math.Max(res,cur);
        }
        return res;
        
    }
}
