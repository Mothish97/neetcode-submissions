public class Solution {
    public List<List<int>> CombinationSum(int[] nums, int target)
    {
        var res = new List<List<int>>();
        dfs( nums, res, new List<int>(),target,0,0);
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
            path.Add(nums[i]);
            dfs(nums,res,path,target,i, cur+nums[i]);
            path.RemoveAt(path.Count()-1);
        }
    }
}
