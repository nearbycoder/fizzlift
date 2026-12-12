using System;
using System.IO;
using System.Collections.Generic;
using Fizzlift;

// Real inputs only. The first trip includes deliberate pauses to inspect the machine and its output.
// Save this trace for the proof player to re-run, including every missed throw and pickup.
public sealed class Walkthrough
{
    readonly Journal game;
    readonly List<string> trace = new List<string>();
    Run r => game.run;
    readonly int maxTurn;
    int yaw, pitch;
    static int Angle(int x, int z) => (360 + (int)Math.Round(Math.Atan2(x, z) * 180 / Math.PI)) % 360;
    static int Limit(int n, int d) => Math.Max(-d, Math.Min(n, d));
    Walkthrough(Journal j, int turn)
    {
        game = j;
        maxTurn = turn;
        yaw = r.heading;
        pitch = r.tilt;
    }
    void Step(int target, int tilt, int move = 360, int buttons = 0)
    {
        int delta = Limit((target - yaw + 540) % 360 - 180, maxTurn);
        yaw = (yaw + 360 + delta) % 360;
        pitch += Limit(tilt - pitch, 4);
        if (!game.Input(yaw, move, buttons, pitch))
            throw new Exception($"Walkthrough stalled at {r.x},{r.z} after {trace.Count} ticks");
        trace.Add($"{yaw} {move} {buttons} {pitch}");
    }
    void LookAt(int x, int z, int height, int time)
    {
        for (int i = 0; i < time; i++)
            Step(Angle(x - r.x, z - r.z), Math.Min(58, Angle(height, Run.Len(x - r.x, z - r.z))));
    }
    void To(int x, int z, int distance, int tilt, int buttons = 0)
    {
        int limit = 260;
        while (Run.Len(x - r.x, z - r.z) > distance && --limit > 0)
        {
            int goal = Angle(x - r.x, z - r.z);
            Step(goal, tilt, Math.Abs((goal - yaw + 540) % 360 - 180) > 22 ? 360 : goal, buttons);
        }
        if (limit == 0)
            throw new Exception($"Blocked on the way to {x},{z} at {r.x},{r.z}");
    }
    void FirstTrip(bool miss)
    {
        int pause = miss ? 48 : 8;
        for (int i = 0; i < pause; i++)
            Step(Run.StartYaw, 2);
        for (int i = 0; i < pause; i++)
            Step(37, -4);
        for (int i = 0; i < pause; i++)
            Step(Run.StartYaw, 2);
        To(-515, 308, 70, 3);
        int nearTime = 0;
        while (r.todayKills == 0)
        {
            var m = r.mobs[0];
            int dx = m.x - r.x, dz = m.z - r.z, d = Run.Len(dx, dz), goal = Angle(dx, dz);
            if (d < 320)
                nearTime++;
            int use = nearTime > (miss ? 38 : 0) && d < 270 ? Run.Attack : 0;
            Step(goal, Math.Min(46, Angle(106, d)), d > 161 ? goal : 360, use);
        }
        var body = r.mobs[0];
        LookAt(body.x, body.z, 131, pause);
        while (r.bag.Count == 0)
        {
            int dx = body.x - r.x, dz = body.z - r.z, d = Run.Len(dx, dz), a = Angle(dx, dz);
            Step(a, Math.Min(46, Angle(110, d)), d > 170 ? a : 360, Run.Vacuum);
        }
        LookAt(0, Run.Hopper, 43, pause);
        To(0, Run.Hopper, 302, 12);
        LookAt(0, Run.Hopper, 137, pause + 4);
        if (r.todayLoaded != 1 || r.score != 0)
            throw new Exception("Invalid intake");
        To(-414, 115, 63, 7);
        To(-398, -811, 73, 5);
        LookAt(0, -822, 55, pause);
        To(-137, r.CaseZ - 111, 55, 13);
        LookAt(0, r.CaseZ, 52, pause);
        int limit = 90;
        while (r.carried.count == 0 && --limit > 0)
            Step(yaw, pitch, 360, Run.Vacuum);
        if (r.carried.count != 1 || r.score != 0)
            throw new Exception("Invalid crate");
        LookAt(0, Run.Lift, 20, pause + 27);
        if (miss)
        {
            Step(yaw, 2, 360, Run.Toss);
            LookAt(0, Run.Lift, 34, 26);
            if (r.loose.Count != 1 || !r.loose[0].Landed || r.score != 0)
                throw new Exception("Miss paid out");
            var drop = r.loose[0];
            LookAt(drop.dx, drop.dz, 126, pause);
            To(drop.dx, drop.dz, 222, 20);
            Step(yaw, 20, 360, Run.Vacuum);
            if (r.carried.count != 1 || r.loose.Count != 0)
                throw new Exception("Unrecoverable miss");
            To(0, Run.Lift, 282, 3);
        }
        else
        {
            To(0, Run.Lift, 681, 3);
            Step(yaw, 3, 360, Run.Toss);
            LookAt(0, Run.Lift, 1, 27);
        }
        LookAt(0, Run.Lift, 22, 22);
        if (r.todaySold != 1 || r.todayFirstSale <= r.todayFirstCase || r.totalSold != 1 || r.score != 4)
            throw new Exception("Expected a single sale");
        var copy = Journal.Read(game.Encode()).run;
        if (copy.totalSold != 1 || copy.x != r.x || copy.z != r.z || copy.score != r.score || copy.bag.Count != 0)
            throw new Exception("Trace did not replay");
        Console.WriteLine(
            $"First trip {(miss?"learner":"guided")}: {maxTurn*20} deg/s. Kill {r.todayFirstKill/20f}s, load {r.todayFirstPress/20f}s, crate {r.todayFirstCase/20f}s, sale {r.todayFirstSale/20f}s, path {r.firstTrip/100f} m.");
    }
    void Rush()
    {
        // Enter the final stop with purchases earned by the same campaign bot as the save test.
        for (int i = 0; i < 270; i++)
        {
            int best = int.MaxValue, goal = yaw, aim = 0;
            foreach (var m in r.mobs)
            {
                if (!m.Live)
                    continue;
                int d = Run.Len(m.x - r.x, m.z - r.z), a = Angle(m.x - r.x, m.z - r.z);
                int score = d + Math.Abs((a - yaw + 540) % 360 - 180) * 17;
                if (score < best)
                {
                    best = score;
                    goal = a;
                    aim = Math.Min(29, Angle(97, d));
                }
            }
            int move = r.z < 611 ? 11 : r.z < 901 ? 0 : 360;
            if (r.z < 0)
            {
                goal = 13;
                aim = 2;
            }
            Step(goal, aim, move, Run.Attack | Run.Vacuum | Run.Pulse | Run.RunFast);
        }
        if (r.todayKills < 5)
            throw new Exception("No swarm");
        Console.WriteLine(
            $"Late shift trace: {r.todayKills} kills, {r.bag.Count} held, {r.todaySold} bottles shipped");
    }
    public static void Check()
    {
        foreach (bool miss in new[] { false, true })
        {
            var j = new Journal();
            j.Start(0);
            var pilot = new Walkthrough(j, miss ? 4 : 8);
            pilot.FirstTrip(miss);
            if (!miss)
                File.WriteAllLines("Local/Play.trace", pilot.trace);
        }
        var late = new Walkthrough(Journal.Read(File.ReadAllText("Local/Peak.run")), 8);
        late.Rush();
        File.WriteAllLines("Local/Peak.trace", late.trace);
    }
}
