using System;
using System.Linq;
using Fizzlift;

class Pilot
{
    static int Angle(int x, int z) => (360 + (int)Math.Round(Math.Atan2(x, z) * 180 / Math.PI)) % 360;
    static void Assert(bool ok)
    {
        if (!ok)
            throw new Exception("Rule failure");
    }
    static void Play(int skill, int seed, bool detail)
    {
        var rng = new Random(seed);
        var j = new Journal();
        var r = j.run;
        void Capture(string name)
        {
            if (skill == 0 && seed == 13)
                System.IO.File.WriteAllText("Local/" + name + ".run", j.Encode());
        }
        int pitch = 9, yaw = 0, move = 360, buttons = 0, first = 0, buys = 0;
        while (!r.won && r.day < 130)
        {
            Assert(!j.Advance());
            int perk = skill == 0 ? 2 : skill == 1 ? rng.Next(3) : 0;
            Assert(j.Start(perk) && !j.Start(perk) && !j.Buy(0));
            if (r.day == 1)
                Capture("Play");
            if (r.stage == 5 && r.daysHere == 1)
                Capture("Peak");
            while (r.Playing)
            {
                if ((r.left % (skill == 0 ? 1 : skill == 1 ? 5 : 10)) == 0)
                {
                    int dx = -r.x, dz = Run.Hopper - r.z, best = 99999;
                    if (r.bag.Count < r.Capacity)
                    {
                        foreach (var m in r.mobs)
                        {
                            if (m.wait != 0)
                                continue;
                            int x = m.x - r.x, z = m.z - r.z, d = Run.Len(x, z);
                            if (m.boss && r.guard > 0)
                                continue;
                            if ((m.ace || m.boss) && m.Live)
                                d -= 5000;
                            if (m.rare)
                                d -= 75;
                            if (m.Core)
                                d -= 100;
                            if (d < best)
                            {
                                dx = x;
                                dz = z;
                                best = d;
                            }
                        }
                    }
                    int goal = Angle(dx, dz);
                    pitch = Math.Min(42, Angle(74, Run.Len(dx, dz)));
                    int delta = (goal - yaw + 540) % 360 - 180;
                    int limit = skill == 0 ? 180 : skill == 1 ? 52 : 60;
                    yaw = (360 + yaw + Math.Min(limit, Math.Max(-limit, delta)) +
                           rng.Next(-skill * 5, skill * 5 + 1)) %
                          360;
                    move = goal;
                    buttons = Run.Attack | Run.Vacuum | Run.Pulse;
                    if (skill == 2 && rng.Next(4) == 0)
                    {
                        buttons = 0;
                        move = 360;
                    }
                }
                Assert(j.Input(yaw, move, buttons, pitch));
                if (r.score >= 65 && first == 0)
                    first = r.day * 60 - r.left / 20;
                if (!r.Qualified)
                    Assert(!r.crowned);
            }
            for (int pass = 0; pass < 10; pass++)
                foreach (int i in new[] { 4, 0, 5, 1, 3, 2, 7, 6 })
                    if (j.Buy(i))
                        buys++;
            if (r.day == 1)
                Capture("Shop");
            if (r.day == 3)
                Capture("Board");
            if (r.stage == 2)
                Capture("Atlas");
            if (detail)
                Console.WriteLine(
                    $" {r.day,2} {r.stage} kills {r.todayKills,3} sold {r.todaySold,4} +{r.todayCoins,7} idle {r.todayIdle/12,2}% peak {r.peakLine,3} bag {r.bag.Count} Q {r.line.Count} shop {string.Join(",",r.rank)}");
            if (r.Complete)
            {
                Console.WriteLine(
                    $" {Run.Places[r.stage],16}  {r.daysHere,2} shifts   {r.shipped,4} bottles   {r.featured,4} featured   {r.mixed,3} blends");
                Assert(r.kingKills == r.stage + 1 && j.Advance() && !j.Advance());
            }
        }
        Console.WriteLine(
            $"pilot {skill} seed {seed}   {r.day} shifts   first affordability {first}s   {r.totalKills} kills   {r.totalSold} sold   {buys} purchases   {r.stars} stars");
        Assert(r.won && r.kingKills == 6 && r.day >= 18 && !j.Start(1));
        Capture("Finale");
        var s = j.Encode();
        var copy = Journal.Read(s).run;
        Assert(copy.won && copy.score == r.score && copy.totalKills == r.totalKills &&
               copy.rank.SequenceEqual(r.rank));
        Assert(Journal.Read(s + "X") == null && Journal.Read(s.Substring(0, s.Length - 4)) == null);
        Assert(j.Season() && !j.run.won && j.run.stage == 0 && !j.Advance());
    }
    static void Main(string[] args)
    {
        var j = new Journal();
        Assert(!j.Advance() && !j.Buy(0) && !j.Buy(8) && !j.Start(-1) && !j.Season() && !j.Input(0, 0, 1));
        for (int i = 0; i < 6; i++)
        {
            Assert(j.Start(1) && !j.Input(360, 0, 0) && !j.Input(0, 361, 1) && !j.Input(0, 0, 8));
            for (int n = 0; n < Run.Duration; n++)
                Assert(j.Input(0, 360, 0));
            Assert(!j.Advance() && j.run.score == 0);
        }
        Console.WriteLine("Idle, illegal input and early departure checks passed.");
        var fixedAim = new Journal();
        for (int day = 0; day < 12; day++)
        {
            Assert(fixedAim.Start(day % 3));
            while (fixedAim.run.Playing)
                Assert(fixedAim.Input(0, 360, 7));
            if (fixedAim.run.Complete)
                Assert(fixedAim.Advance());
        }
        Assert(!fixedAim.run.won);
        Console.WriteLine("Stationary held buttons after 12 shifts, stop " + (fixedAim.run.stage + 1));
        // A valid checksum cannot make an illegal command history playable.
        int fly = 360 * 361 * 8 * 16 + 11;
        byte[] skip = { (byte)fly, (byte)(fly >> 8), (byte)(fly >> 16), 1 };
        uint hash = 2166136261;
        foreach (byte b in skip)
            hash = unchecked((hash ^ b) * 16777619);
        Assert(Journal.Read("FL1." + hash.ToString("X8") + "." + Convert.ToBase64String(skip)) == null);
        Console.WriteLine("Rejected a forged departure with a valid checksum.");
        for (int s = 0; s <= 2; s++)
            Play(s, 13, args.Contains("-v"));
        if (args.Contains("--sweep"))
            for (int seed = 14; seed <= 33; seed++)
                for (int s = 1; s <= 2; s++)
                    Play(s, seed, false);
    }
}
