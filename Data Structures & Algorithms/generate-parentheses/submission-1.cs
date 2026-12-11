public class Solution {  
    public List<string> GenerateParenthesis(int n) 
    {
        var res = new List<string>();
        dfs(n,0,0,res,"");
        return res;
    }

    public void dfs(int n, int l, int r, List<string> res,string path )
    {
        if(path.Length == n*2 && l == r)
        {
            res.Add(path);
            return;
        }
        if(l > n)
        {
            return;
        }

        if(r>l)
        {
             return;
        }

        dfs(n, l+1,r, res, path + "(");
        dfs(n, l,r+1, res, path + ")");

    }
}
