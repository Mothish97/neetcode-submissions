public class Solution {
    public List<List<int>> SubsetsWithDup(int[] nums) 
    {
        Array.Sort(nums);
        var res = new List<List<int>>();
        dfs(nums,res,new  List<int>(),0);
        return res;

    }

    public void dfs(int[] nums, List<List<int>> res, List<int> path, int ind)
    {   
        res.Add(new List<int> (path));
        if(ind >= nums.Count())
        {
            return;
        }

        for(int i =ind ; i < nums.Count(); i++)
        {
            if(i >ind && nums[i] == nums[i-1] )
            {
                continue;
            }
            path.Add(nums[i]);
            dfs(nums, res, path,i+1);
            path.RemoveAt(path.Count()-1);
        }

    }
}
