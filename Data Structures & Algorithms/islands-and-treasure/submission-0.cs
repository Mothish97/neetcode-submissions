public class Solution {
    public void islandsAndTreasure(int[][] grid) 
    {
        var zeros = new List<(int x, int y)>();
        var lx = grid.Count();
        var ly = grid[0].Count();
        var q = new Queue<(int x, int y)>();
        var visited = new HashSet<(int x, int y)>();
        for(int i =0; i<lx;i++)
        {
            for(int j =0; j<ly;j++)
            {
                if(grid[i][j] == 0)
                {
                    q.Enqueue((i,j));
                }
            }
        }
        while(q.Count()>0)
        {
            var q2 = new Queue<(int x, int y)>();
            var one = q.Dequeue();
            if(!visited.Contains(one))
            {
                q2.Enqueue(one);
                visited.Add(one);
                var step = 1;
                while(q2.Count()>0)
                {
                    var qct = q2.Count();
                    for(int i =0; i< qct; i++)
                    {
                        var cur = q2.Dequeue();

                        var nei = GetNei(cur.x,cur.y,lx,ly,grid);
                        foreach(var n in nei)
                        {
                            if(!visited.Contains(n))
                            {
                                q2.Enqueue(n);
                                visited.Add(n);
                                grid[n.x][n.y] = Math.Min(grid[n.x][n.y], step);
                            }
                        }

                    }
                    step++;
                } 
            }
            visited.Clear();
            

        }
        
    }

    public List<(int x, int y)> GetNei(int r,int c, int lx, int ly,int[][] grid )
    {
        var dx = new int[]{0,1,0,-1};
        var dy = new int[]{1,0,-1,0};
        var res = new List<(int x,int y)>();

        for(int i =0; i<4;i++)
        {
            var nx = r + dx[i];
            var ny = c+ dy[i];

            if(nx< lx && ny <ly && nx >=0 && ny >=0 && grid[nx][ny] != -1 && grid[nx][ny] != 0 )
            {
                res.Add((nx,ny));
            }
        }
        return res;
    }
}
