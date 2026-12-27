public class Solution {
    public int Jump(int[] nums) 
    {
       if(nums.Count() ==1) return 0;
        var maxhigh =0;
        var maxsofar = 0;
        var step = 0;

        for(int i =0; i< nums.Count();i++)
        {
            var cur = i + nums[i];
            maxsofar = Math.Max(cur,maxsofar);

            if(cur >= nums.Count()-1)
            {
                return step+1;
            }
            if(i >= maxhigh)
            {
                step++;
                maxhigh = Math.Max(maxhigh,maxsofar);
                maxsofar = maxhigh;
            }   
        }
        return 0;
        
    }
}
