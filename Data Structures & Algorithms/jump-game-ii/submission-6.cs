public class Solution {
    public int Jump(int[] nums) {
        if(nums.Count() ==1) return 0;
        var maxreach = 0;

        var step = 0;

        for(int i =0; i< nums.Count();i++)
        {
            var reach = i + nums[i];
            //Console.WriteLine($"{reach}");
            
            if(reach >= nums.Count()-1)
            {
                return step+1;
            }
            
            if(i >= maxreach)
            {
                step++;
                maxreach = Math.Max(reach,maxreach);
            }
            



        }
        return 0;
    }
}
