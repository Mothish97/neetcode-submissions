public class Solution {
    public int CanCompleteCircuit(int[] gas, int[] cost) 
    {
        var total = 0;
        var cur = 0;
        var res =0;

        for(int i =0; i<gas.Count();i++)
        {
            var diff = gas[i] - cost[i];
            cur += diff;
            total += diff; 

            if(cur<0)
            {
                res = i+1;
                cur = 0; 
            }
        }
        if(total<0) return -1;

        return res;
        
    }
}
