public class Solution {
    public List<List<int>> Permute(int[] nums) {
    var res = new List<List<int>>();

    dfs(nums,res, new HashSet<int>());
    return res;
    }

    public void dfs(int[] nums, List<List<int>> res, HashSet<int> path)
    {
        if(nums.Count() == path.Count())
        {
            res.Add(path.ToList());
            return;
        }

        for(int i =0; i< nums.Count();i++)
        {
            if(path.Contains(nums[i]))
            {
                continue;
            }
            path.Add(nums[i]);
            dfs(nums,res,path);
            path.Remove(nums[i]);
        }
    }

}
