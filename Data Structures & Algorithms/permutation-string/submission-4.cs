public class Solution {
    public bool CheckInclusion(string s1, string s2) 
    {
        var dct = new Dictionary<char,int>();
        if(s2.Count()< s1.Count()) return false;
        foreach(var c in s1)
        {
            if(dct.ContainsKey(c))
            {
                dct[c]++;
                continue;
            }
            dct.Add(c,1);
        }

        var tot = 0;

        for(int i =0; i< s1.Count();i++)
        {
            if(dct.ContainsKey(s2[i]))
            {
                dct[s2[i]]--;
            }
        }
        if(dct.Values.All(v => v == 0))
        {
            return true;
        }

        var left = 0;
        var right = s1.Count()-1;

        while(right< s2.Count()-1)
        {
            if(dct.Values.All(v => v == 0))
            {
                return true;
            }
            if(dct.ContainsKey(s2[left]))
            {
                dct[s2[left]]++;
            }
            left++;
            right++;
            if(dct.ContainsKey(s2[right]))
            {
                dct[s2[right]]--;
            }
            if(dct.Values.All(v => v == 0))
            {
                return true;
            }
        }
        return false;
    }
}
