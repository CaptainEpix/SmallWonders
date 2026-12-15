namespace SmallWonders.Core
{
    // Authored logical fixture, shared by all clients. The outer grid stays open for exploration.
    public static class HabitatLayout
    {
        public const int Store=71,Source=34,Refuge=69,Shelter=68,Project=103,LooseCap=119,Exit=159;
        public static int Bed(int slot)=>52+slot%4-16*(slot/4);
        public static int Approach(int from,int target,bool[] blocked)
        {
            int best=-1,distance=int.MaxValue;
            foreach(int n in new[]{target-Grid.Width,target%Grid.Width<Grid.Width-1?target+1:-1,target+Grid.Width,target%Grid.Width>0?target-1:-1})
            {
                if(n<0||n>=Grid.Count||blocked[n])continue;
                var path=Grid.Path(from,n,blocked);if(path!=null&&path.Length<distance){best=n;distance=path.Length;}
            }
            return best<0?target:best;
        }
    }
}
