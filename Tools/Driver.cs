using System;
using Fizzlift;

public sealed class Driver
{
    readonly Random rng;
    readonly int skill;
    int yaw, pitch = 4, move = 360, buttons, way = 1, mode;
    int stepCount;
    public Driver(int skill, int seed)
    {
        this.skill = skill;
        rng = new Random(seed);
    }
    static int Angle(int x, int z) => (360 + (int)Math.Round(Math.Atan2(x, z) * 180 / Math.PI)) % 360;
    public int Choice => skill == 0 ? 2 : skill == 1 ? rng.Next(3) : 0;
    public bool Act(Journal j)
    {
        var r = j.run;
        if (r.Elapsed == 0)
        {
            mode = stepCount = 0;
            yaw = r.heading;
            way = -1;
        }
        if (stepCount++ % (skill == 0 ? 1 : skill == 1 ? 4 : 8) == 0)
        {
            if (r.carried.count > 0)
                mode = 3;
            else if (mode == 3)
                mode = 0;
            if (mode == 1 && r.bag.Count == 0)
                mode = r.AutoShip ? 0 : 2;
            if (r.bag.Count > 0 && (r.bag.Count >= r.Capacity || r.Night || r.bag.Count >= 8 && r.Dist < 440))
                mode = 1;
            if (mode == 2 && r.Queued + r.Transit + r.Ready == 0)
                mode = 0;
            if (!r.AutoShip && r.Night && r.Ready > 0 && r.carried.count == 0 && r.bag.Count == 0)
                mode = 2;
            int tx = 0, tz = 0;
            if (mode == 1)
            {
                tx = 0;
                tz = Run.Hopper + 208;
                way = r.x < 0 ? -1 : 1;
            }
            else if (mode == 2)
            {
                tx = Run.LaneX[r.CrateLane];
                tz = r.CaseZ - 124;
                if (r.z > r.CaseZ + 60)
                {
                    tx = way * 439;
                    if (Math.Abs(r.x) < 327 && r.z > -298)
                        tz = Run.Hopper - 135;
                }
            }
            else if (mode == 3)
            {
                tx = 0;
                tz = Run.Lift;
            }
            else if (r.z < -220)
            {
                tx = way * 445;
                tz = r.z < -795 && Math.Abs(r.x) < 320 ? r.z : 240;
            }
            else
            {
                int best = int.MaxValue;
                foreach (var m in r.mobs)
                {
                    if (m.wait != 0 || m.boss && r.guard > 0)
                        continue;
                    int d = Run.Len(m.x - r.x, m.z - r.z);
                    if ((m.ace || m.boss) && m.Live)
                        d -= 6000;
                    if (m.rare)
                        d -= 80;
                    if (m.Core && r.bag.Count < r.Capacity)
                        d -= 170;
                    if (d < best)
                    {
                        tx = m.x;
                        tz = m.z;
                        best = d;
                    }
                }
                if (best == int.MaxValue)
                {
                    tx = 0;
                    tz = 1200;
                }
            }
            int dx = tx - r.x, dz = tz - r.z;
            int goal = Angle(dx, dz), n = Run.Len(dx, dz);
            pitch = Math.Min(40, Angle(98, n));
            int delta = (goal - yaw + 540) % 360 - 180;
            int limit = skill == 0 ? 180 : skill == 1 ? 53 : 74;
            yaw = (360 + yaw + Math.Min(limit, Math.Max(-limit, delta)) + rng.Next(-skill * 4, skill * 4 + 1)) %
                  360;
            move = n < (mode == 2 ? 49 : mode == 0 ? 102 : 65) ? 360 : goal;
            buttons = Run.Attack | Run.Vacuum | Run.Pulse;
            if (n > 485 && r.stamina > 13)
                buttons |= Run.RunFast;
            if (skill == 2 && rng.Next(5) == 0)
            {
                buttons = 0;
                move = 360;
            }
        }
        return j.Input(yaw, move, buttons, pitch);
    }
}
