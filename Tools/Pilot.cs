using System;
using System.Linq;
using Fizzlift;

class Pilot
{
    static long campaignTicks;
    static readonly int[] wildKills = new int[Run.Wild.Length];
    static void Assert(bool ok)
    {
        if (!ok)
            throw new Exception("Rule failure");
    }
    static void Play(int skill, int seed, bool detail)
    {
        var pilot = new Driver(skill, seed);
        var j = new Journal();
        var r = j.run;
        int[] sightings = new int[Run.Wild.Length];
        r.onEvent = (ev, i, k) =>
        {
            if (ev != Run.Kill || r.mobs[i].wild == 0)
                return;
            int wild = r.mobs[i].wild;
            Assert(!r.mobs[i].boss && !r.mobs[i].ace && wild >= Run.FirstWild[k] && wild < Run.FirstWild[k + 1] &&
                   k <= r.stage);
            sightings[wild]++;
            wildKills[wild]++;
        };
        void Capture(string name)
        {
            if (skill == 0 && seed == 13)
                System.IO.File.WriteAllText("Local/" + name + ".run", j.Encode());
        }
        int first = 0, buys = 0;
        while (!r.won && r.day < 130)
        {
            Assert(!j.Advance());
            int perk = pilot.Choice;
            Assert(j.Start(perk) && !j.Start(perk) && !j.Buy(0));
            campaignTicks += r.ShiftLength;
            if (r.day == 1)
                Capture("Play");
            if (r.stage == 5 && r.daysHere == 1)
                Capture("Peak");
            while (r.Playing)
            {
                Assert(pilot.Act(j));
                if (r.y < 0 || Math.Abs(r.x) > Run.HalfX || Math.Abs(r.z) > Run.HalfZ)
                    throw new Exception("Escaped");
                if (r.day == 1 && r.Elapsed == 260)
                    Capture("Hunt");
                if (r.day == 1 && r.todayFirstCase == r.Elapsed - 1)
                    Capture("Freight");
                if (r.stage == 5 && r.daysHere == 1 && r.Elapsed == 120)
                    Capture("Wave");
                if (r.stage == 5 && r.daysHere == 1 && r.Elapsed == 400)
                    Capture("Swarm");
                if (r.score >= 3 && first == 0)
                    first = (r.day - 1) * 92 + r.Elapsed / 20;
                if (!r.Qualified)
                    Assert(!r.crowned);
            }
            for (int pass = 0; pass < 10; pass++)
                foreach (int i in new[] { 0, 3, 2, 5, 8, 15, 6, 4, 11, 1, 7, 9, 10, 12, 13, 14 })
                    if (j.Buy(i))
                        buys++;
            if (r.day == 1)
            {
                Capture("Shop");
                Console.WriteLine(
                    $"First events (ticks) kill {r.todayFirstKill} press {r.todayFirstPress} case {r.todayFirstCase} sale {r.todayFirstSale}");
            }
            if (r.day == 3)
                Capture("Board");
            if (r.stage == 2)
                Capture("Atlas");
            if (detail)
                Console.WriteLine(
                    $" {r.day,2} {r.stage} kills {r.todayKills,3} sold {r.todaySold,4} +{r.todayCoins,7} idle {r.todayIdle*100/r.ShiftLength,2}% peak {r.peakLine,3} bag {r.bag.Count} at {r.x},{r.z} cash {r.score} cases {r.todayCrates} ready {r.Ready} Q {r.Queued} shop {string.Join(",",r.rank)}");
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
        Assert(sightings.Skip(1).All(n => n > 0));
        Capture("Finale");
        var s = j.Encode();
        var copy = Journal.Read(s).run;
        Assert(copy.won && copy.score == r.score && copy.totalKills == r.totalKills &&
               copy.rank.SequenceEqual(r.rank));
        Assert(r.Discovered == 44 && r.formKills.Cast<int>().Sum() == r.totalKills - 18);
        Assert(copy.formKills.Cast<int>().SequenceEqual(r.formKills.Cast<int>()));
        Assert(Journal.Read(s + "X") == null && Journal.Read(s.Substring(0, s.Length - 4)) == null);
        Assert(j.Season() && !j.run.won && j.run.stage == 0 && j.run.Discovered == 0 && !j.Advance());
    }
    static void Main(string[] args)
    {
        FactoryChecks.Check();
        var j = new Journal();
        Assert(!j.Advance() && !j.Buy(0) && !j.Buy(8) && !j.Start(-1) && !j.Season() && !j.Input(0, 0, 1));
        for (int i = 0; i < 6; i++)
        {
            Assert(j.Start(1) && !j.Input(360, 0, 0) && !j.Input(0, 361, 1) && !j.Input(0, 0, 64));
            for (int n = 0; n < Run.Duration + Run.LastCall; n++)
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
        int fly = 360 * 33 * 19 * 64 + 19;
        byte[] skip = { (byte)fly, (byte)(fly >> 8), (byte)(fly >> 16), 1 };
        uint hash = 2166136261;
        foreach (byte b in skip)
            hash = unchecked((hash ^ b) * 16777619);
        Assert(Journal.Read("FL2." + hash.ToString("X8") + "." + Convert.ToBase64String(skip) + "|") == null);
        Assert(Journal.Read("FL3." + hash.ToString("X8") + "." + Convert.ToBase64String(skip) + "|") == null);
        Console.WriteLine("Rejected a forged departure with a valid checksum.");
        for (int s = 0; s <= 2; s++)
            Play(s, 13, args.Contains("-v"));
        Walkthrough.Check();
        if (args.Contains("--sweep"))
            for (int seed = 14; seed <= 33; seed++)
                for (int s = 1; s <= 2; s++)
                    Play(s, seed, false);
        for (int n = 1; n < Run.Wild.Length; n++)
            Console.WriteLine($"New arrival {Run.Wild[n].name} kills {wildKills[n]}");
        Console.WriteLine($"Campaign time {campaignTicks} ticks ({campaignTicks/(3600.0*Run.Hz):F2} hours)");
    }
}
