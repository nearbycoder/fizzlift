using System;
using System.Collections.Generic;

namespace Fizzlift
{
// The save contains only player commands. No balances, ranks or progress flags.
// Rebuild through the same rules as live play, rejecting malformed histories.
public sealed class Journal
{
    public Run run = new Run();
    const int BuyCode = 360 * 33 * 19 * 64, StartCode = BuyCode + 16, FlyCode = StartCode + 3,
              AgainCode = FlyCode + 1;
    readonly List<byte> data = new List<byte>();
    int last = -1;
    string prior = "";
    public bool Advance() => Command(FlyCode);
    public bool Start(int p) => p >= 0 && p < 3 && Command(StartCode + p);
    public bool Buy(int i) => i >= 0 && i < Run.Gear.Length && Command(BuyCode + i);
    public bool Season() => Command(AgainCode);
    public bool Input(int yaw, int move, int keys, int pitch = 14)
    {
        if (yaw < 0 || yaw >= 360 || move < 0 || move > 360 || keys < 0 || keys > 63 || pitch < -60 || pitch > 84)
            return false;
        int step = move == 360 ? 32 : ((move * 32 + 180) / 360) % 32;
        return Command(yaw + 360 * (step + 33 * ((pitch + 64) / 8 + 19 * keys)));
    }
    bool Command(int n)
    {
        if (n < BuyCode)
        {
            int step = n / 360 % 33;
            if (!run.Tick(n % 360, (step * 360 + 16) / 32, n / (360 * 33 * 19), n / (360 * 33) % 19 * 8 - 60))
                return false;
        }
        else if (n < StartCode)
        {
            if (!run.Buy(n - BuyCode))
                return false;
        }
        else if (n < FlyCode)
        {
            if (!run.Begin(n - StartCode))
                return false;
        }
        else if (n == FlyCode)
        {
            if (!run.Depart())
                return false;
        }
        else if (n == AgainCode && run.won)
        {
            var r = new Run { originalRoster = run.originalRoster, cycle = Math.Min(8, run.cycle + 1),
                              record = run.record, score = run.stars * 15 };
            run = r;
        }
        else
            return false;
        if (last == n && data[data.Count - 1] < 255)
            data[data.Count - 1]++;
        else
        {
            data.Add((byte)n);
            data.Add((byte)(n >> 8));
            data.Add((byte)(n >> 16));
            data.Add(1);
            last = n;
        }
        return true;
    }
    static uint Hash(byte[] b, int length)
    {
        uint h = 2166136261;
        for (int i = 0; i < length; i++)
            h = unchecked((h ^ b[i]) * 16777619);
        return h;
    }
    public string Encode()
    {
        var b = data.ToArray();
        return "FL3." + Hash(b, b.Length).ToString("X8") + "." + Convert.ToBase64String(b) + "|" + prior;
    }
    public static Journal Read(string s)
    {
        if (string.IsNullOrEmpty(s))
            return null;
        if (s.StartsWith("FL1."))
            return Migrate(s);
        return s.StartsWith("FL2.") ? ImportV2(s) : Replay(s, false);
    }
    // Keep the old inputs as one immutable prefix. A new spawn table must never
    // change what an old movement command hit, bought, or carried into the upgrade.
    static Journal ImportV2(string s)
    {
        var saved = Replay(s, true);
        if (saved == null)
            return null;
        saved.run.originalRoster = false;
        return new Journal { run = saved.run, prior = s };
    }
    static Journal Replay(string s, bool old)
    {
        if (s.Length < 14 || !s.StartsWith(old ? "FL2." : "FL3.") || s[12] != '.')
            return null;
        int split = s.IndexOf('|');
        if (split < 13)
            return null;
        string prefix = s.Substring(split + 1);
        // Limit nesting to FL3 -> FL2 -> FL1.
        var j = prefix.Length == 0                  ? new Journal()
                : !old && prefix.StartsWith("FL2.") ? ImportV2(prefix)
                                                    : Migrate(prefix, old);
        if (j == null)
            return null;
        j.run.originalRoster = old;
        s = s.Substring(0, split);
        byte[] b;
        try
        {
            b = Convert.FromBase64String(s.Substring(13));
        }
        catch (FormatException)
        {
            return null;
        }
        if (b.Length % 4 != 0 || Hash(b, b.Length).ToString("X8") != s.Substring(4, 8))
            return null;

        for (int i = 0; i < b.Length; i += 4)
        {
            int n = b[i] | (b[i + 1] << 8) | (b[i + 2] << 16);
            if (b[i + 3] == 0)
                return null;
            for (int rep = 0; rep < b[i + 3]; rep++)
                if (!j.Command(n))
                    return null;
        }
        return j;
    }

    // Verify old runs against their frozen rules before importing. A live shift reopens at the entry.
    static Journal Migrate(string s, bool original = false)
    {
        var old = Legacy.Journal.Read(s)?.run;
        if (old == null)
            return null;
        var j = new Journal { prior = s };
        var r = j.run;
        r.originalRoster = original;
        r.stage = old.stage;
        r.day = old.day;
        r.daysHere = old.daysHere;
        r.cycle = old.cycle;
        r.record = old.record;
        r.earned = old.earned;
        r.score = old.score;
        r.kingKills = old.kingKills;
        r.crowned = old.crowned;
        r.stamps = old.stamps;
        r.stars = old.stars;
        r.won = old.won;
        r.totalKills = old.totalKills;
        r.totalSold = old.totalSold;
        r.totalMix = old.totalMix;
        r.rares = old.rares;
        r.kills = old.kills;
        r.logStars = old.logStars;
        r.shipped = old.shipped;
        r.featured = old.featured;
        r.mixed = old.mixed;
        Array.Copy(old.rank, r.rank, old.rank.Length);
        if (old.day > 0)
        {
            r.rank[15] = 1;
            r.rank[3] = Math.Max(2, r.rank[3]);
        }
        while (r.Capacity < old.bag.Count && r.rank[3] < Run.Caps[3])
            r.rank[3]++;
        r.charge = old.charge;
        foreach (var f in old.bag)
            r.bag.Add(new Run.Seed { kind = f.kind, rare = f.rare });
        foreach (var f in old.line)
            r.bays[0].line.Enqueue(new Run.Seed { kind = f.kind, rare = f.rare });
        if (old.Playing)
        {
            r.day--;
            r.daysHere--;
            r.Begin(old.perk);
            r.left = Math.Min(r.ShiftLength, old.left + Run.LastCall);
            r.stamped = old.stamped;
        }
        r.todayBest = old.todayBest;
        r.todayCoins = old.todayCoins;
        r.todayKills = old.todayKills;
        r.todaySold = old.todaySold;
        return j;
    }
}
}
