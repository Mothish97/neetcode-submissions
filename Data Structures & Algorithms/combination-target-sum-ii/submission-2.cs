public class Solution {
    public List<List<int>> CombinationSum2(int[] candidates, int target) 
    {
        Array.Sort(candidates);
        var res = new List<List<int>>();
        dfs(candidates, res,new List<int>(),target,0,0);
        return res;
    }
    public static void dfs(int[] nums, List<List<int>> res, List<int> path, int target, int ind, int cur)
    {
        if(cur > target)
        {
            return;
        }

        if(cur == target)
        {
            res.Add(new List<int>(path));
            return;
        }


        for(int i =ind; i<nums.Count();i++)
        {
            if(i >ind && nums[i] == nums[i-1] )
            {
                continue;
            }
            path.Add(nums[i]);
            dfs(nums,res,path,target,i+1, cur+nums[i]);
            path.RemoveAt(path.Count()-1);
        }
    }
}
