using System;
using System.IO;
using System.Linq;
using Fizzlift;

internal static class FactoryChecks
{
    static void Require(bool ok, string test)
    {
        if (!ok)
            throw new Exception("Factory check failed: " + test);
    }
    static void Sim(Run r, int n, int move = 360, int buttons = 0, int yaw = 0, int pitch = 4)
    {
        while (n-- > 0)
            Require(r.Tick(yaw, move, buttons, pitch), "unexpected shift end");
    }
    static Run Start()
    {
        var r = new Run();
        Require(r.Begin(0), "begin");
        return r;
    }
    static void Gallery()
    {
        // Use only real movement commands to approach the west stairs, ride the landing and jump down.
        var j = new Journal();
        j.Start(0);
        var r = j.run;
        void Travel(int n, int heading, int key = 0)
        {
            while (n-- > 0)
                Require(j.Input(heading == 360 ? 0 : heading, heading, key), "gallery movement");
        }
        Travel(76, 270);
        Travel(148, 0);
        Require(r.relayTaken && r.charge == 100 && r.OnGallery, "charge station");
        Travel(1, 360, Run.Pulse);
        Travel(10, 360);
        Require(r.charge == 0 && r.boosts == 1, "one charge only");
        Travel(23, 0);
        Travel(1, 90, Run.Jump);
        Travel(41, 90);
        Require(r.todayJumps == 1 && r.y == 0 && r.z < Run.BridgeZ, "jump from the inner edge");
        var copy = Journal.Read(j.Encode()).run;
        Require(r.y == copy.y && copy.x == r.x && copy.z == r.z && copy.relayTaken, "gallery replay");
        var sprint = Start();
        Sim(sprint, sprint.MaxStamina, 0, Run.RunFast);
        Require(sprint.stamina == 0, "stamina depleted");
        Sim(sprint, sprint.MaxStamina);
        Require(sprint.stamina == sprint.MaxStamina, "stamina restored");
        Sim(sprint, 170, 270);
        Require(sprint.x >= -Run.HalfX + 66, "west wall");
        Sim(sprint, 170, 0);
        Require(sprint.z <= Run.HalfZ - 66, "north wall");
        Sim(sprint, 350, 90);
        Require(sprint.x <= Run.HalfX - 66, "east wall");
        Sim(sprint, 300, 180);
        Require(sprint.z >= -Run.HalfZ + 66, "south wall");
    }
    static void Freight()
    {
        var r = Start();
        Require(r.ShiftLength == 1840 && r.Presses == 1 && r.Capacity == 1 && !r.HasPopper, "opening equipment");
        r.bag.Add(new Run.Seed());
        r.z = 820;
        r.x = 0;
        Sim(r, 1, 360, Run.Toss, 180, 4);
        Require(r.Queued == 0 && r.bag.Count == 0 && r.loose.Count == 1, "physical toss");
        Sim(r, 14);
        Require(r.Queued == 1 && r.loose.Count == 0 && r.todayLoaded == 1, "on target");
        Sim(r, 39);
        Require(r.Transit == 1 && r.Ready == 0 && r.score == 0, "unpaid in transit");
        Sim(r, 22);
        Require(r.Ready == 1 && r.totalSold == 0, "unpaid crate");
        Sim(r, 13, 360, Run.Vacuum);
        Require(r.Ready == 1 && r.carried.count == 0, "no distant pickup");
        r.x = -154;
        r.z = r.CaseZ;
        Sim(r, 1, 360, Run.Vacuum);
        Require(r.carried.count == 1 && r.score == 0, "unpaid while held");
        Sim(r, 1, 360, Run.Toss, 0);
        Sim(r, 19);
        Require(r.score == 0 && r.loose.Count == 1, "bad throw");
        r.x = r.loose[0].dx;
        r.z = r.loose[0].dz;
        Sim(r, 1, 360, Run.Vacuum);
        Require(r.carried.count == 1 && r.loose.Count == 0, "blocked throw recovery");
        r.x = 0;
        r.z = Run.Lift;
        Sim(r, 10);
        Require(r.score == 4 && r.totalSold == 1, "one payment only");
        var night = Start();
        Sim(night, Run.Duration);
        Require(night.Night, "nightfall");
        night.mobs[0].wait = 1;
        night.bays[0].line.Enqueue(new Run.Seed());
        Sim(night, Run.LastCall);
        Require(!night.Playing && night.mobs[0].wait == 1 && night.Ready == 1, "last call processing");
        Require(night.Begin(0) && night.Ready == 1, "new shift crate");
        var line = Start();
        line.rank[9] = 2;
        line.rank[8] = 3;
        foreach (var b in line.bays)
            b.line.Enqueue(new Run.Seed());
        Sim(line, 85);
        Require(line.score == 0 && line.Transit == 3, "auto belt travel");
        Sim(line, 1);
        Require(line.totalSold == 1 && line.Transit == 2, "center before outlying lines");
        Sim(line, 25);
        Require(line.totalSold == 3 && line.totalMix == 0 && line.score == 12, "all lanes settled");
        line.bays[0].line.Enqueue(new Run.Seed { kind = 1 });
        Sim(line, 86);
        Require(line.totalMix == 1 && line.totalSold == 4, "blends are earned at dispatch");
        var full = Start();
        full.bays[0].output = new Run.Batch { count = full.CaseSize, price = 40 };
        full.bays[0].line.Enqueue(new Run.Seed());
        Sim(full, 80);
        Require(full.Queued == 1 && full.score == 0, "full case stops the line");
    }
    static void Gates()
    {
        var r = new Run { score = 50000000 };
        Require(!r.Buy(1) && !r.Buy(9), "stop gates despite money");
        Require(r.Buy(8) && !r.Buy(8), "no early auto dispatch");
        for (int i = 0; i < Run.Count; i++)
        {
            var stage = new Run { stage = i, stamps = 2 };
            stage.shipped = stage.Order;
            stage.featured = stage.Hunt;
            stage.mixed = stage.Mix;
            Require(!stage.Qualified && !stage.Depart(), "three stamps");
            stage.stamps = 3;
            stage.shipped--;
            Require(!stage.Qualified, "sales quota");
            stage.shipped++;
            stage.featured--;
            Require(!stage.Qualified, "kill quota");
            stage.featured++;
            if (stage.Mix > 0)
            {
                stage.mixed--;
                Require(!stage.Qualified, "blend quota");
                stage.mixed++;
            }
            Require(stage.Qualified && !stage.Depart() && stage.Begin(0) && stage.BossHunt, "crown required");
            stage.rank[0] = 10;
            stage.x = 0;
            stage.z = 1310;
            stage.left = Run.LastCall;
            for (int j = 0; j < stage.Slots; j++)
                stage.mobs[j].wait = -1;
            stage.mobs[stage.BossSlot].hp = stage.mobs[stage.BossSlot].full / 2 + 1;
            Sim(stage, 1, 360, Run.Attack, 0, 4);
            Require(stage.guard == 3 + i && stage.mobs.Count(m => m.Live && !m.boss) >= stage.guard,
                    "night boss reinforcements");
        }
    }
    static void Migration()
    {
        var j = new Fizzlift.Legacy.Journal();
        j.Start(0);
        for (int i = 0; i < 227; i++)
            Require(j.Input(0, 0, 3), "legacy commands");
        int files = 0;
        void Check(string value)
        {
            var old = Fizzlift.Legacy.Journal.Read(value).run;
            var saved = Journal.Read(value);
            Require(saved != null && saved.run.HasPopper, "legacy equipment");
            var current = Journal.Read(saved.Encode()).run;
            Require(current.stage == old.stage && current.score == old.score && current.stars == old.stars &&
                        current.day == old.day && current.totalSold == old.totalSold &&
                        current.totalKills == old.totalKills && current.Queued == old.line.Count &&
                        current.bag.Count == old.bag.Count && current.won == old.won &&
                        current.Playing == old.Playing,
                    "legacy balances");
            if (old.Playing)
            {
                Require(saved.Input(21, 90, Run.RunFast | Run.Jump, 23), "resume legacy");
                Require(Journal.Read(saved.Encode()).run.x == saved.run.x, "mixed history");
            }
            files++;
        }
        Check(j.Encode());
        while (j.run.Playing)
            j.Input(0, 360, 0);
        Check(j.Encode());
        if (Directory.Exists("Local/old"))
            foreach (string file in Directory.GetFiles("Local/old", "*.run"))
                Check(File.ReadAllText(file));
        Console.WriteLine($"Migrated and replayed {files} legacy saves.");
    }
    static void Shipments()
    {
        // A fixed FL2 prefix containing the original first shift command.
        var j = Journal.Read("FL2.783E2392.Em7cAQ==|");
        Require(j != null && j.run.Playing && j.run.day == 1, "old manifest");
        for (int n = 0; n < 165; n++)
            Require(j.Input(0, 360, 0), "resumed command");
        var copy = Journal.Read(j.Encode()).run;
        Require(copy.mobs.Any(m => m.Live && m.wild > 0) && copy.mobs.SequenceEqual(j.run.mobs),
                "new arrivals after import");
        int imported = 1;
        if (Directory.Exists("Local/v2"))
            foreach (string path in Directory.GetFiles("Local/v2", "*.run"))
            {
                var save = Journal.Read(File.ReadAllText(path));
                Require(save != null, "FL2 import");
                var a = save.run;
                var b = Journal.Read(save.Encode()).run;
                Require(a.won == b.won && a.score == b.score && a.mobs.SequenceEqual(b.mobs) &&
                            a.totalKills == b.totalKills && a.rank.SequenceEqual(b.rank) &&
                            a.bag.SequenceEqual(b.bag) && a.totalSold == b.totalSold,
                        "mixed roster journal");
                imported++;
            }
        Require(Run.Wild.Length == 21 && Run.Wild.Skip(1).Select(a => a.name).Distinct().Count() == 20,
                "new species");
        for (int k = 0; k < Run.Count; k++)
            for (int n = Run.FirstWild[k]; n < Run.FirstWild[k + 1]; n++)
            {
                var r = new Run { stage = k };
                r.Begin(0);
                for (int i = 1; i < Run.Max; i++)
                    r.mobs[i].wait = -1;
                r.x = 153;
                r.z = 912;
                ref var m = ref r.mobs[0];
                m.x = 931;
                m.z = 1402;
                m.turn = 1;
                m.wild = n;
                int seen = 0;
                bool tell = false;
                for (int i = 0; i < 170; i++)
                {
                    Sim(r, 1);
                    seen |= 1 << m.beat;
                    tell |= m.Tell;
                    Require(m.x >= -2380 && m.x <= 2380 && m.z >= 308 && m.z <= 2020, "hunting floor bounds");
                }
                Require(tell && seen == (1 << Run.Wild[n].steps.Length) - 1, "full maneuver");
                m.x = r.x;
                m.z = r.z + 144;
                m.hp = 1;
                m.vx = m.vz = 0;
                Sim(r, 2, 360, Run.Attack | Run.Vacuum);
                Require(r.featured == 1 && r.totalKills == 1 && r.stamps == 0 && !r.crowned && r.bag.Count == 1 &&
                            r.bag[0].wild == n && r.bag[0].kind == k,
                        "new arrival yield");
            }
        Console.WriteLine($"Replayed {imported} FL2 saves. Checked 20 movement cycles, local kills and pickups.");
    }
    public static void Check()
    {
        Shipments();
        Gallery();
        Freight();
        Gates();
        Migration();
        Console.WriteLine("Gallery, stamina, walls, cargo, night, three lanes, upgrades and boss gates passed.");
    }
}
