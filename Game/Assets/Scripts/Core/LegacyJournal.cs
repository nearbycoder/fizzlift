using System;
using System.Collections.Generic;

namespace Fizzlift.Legacy
{
// The save contains only player commands. No balances, ranks or progress flags.
// Rebuild through the same rules as live play, rejecting malformed histories.
internal sealed class Journal
{
    public Run run = new Run();
    const int BuyCode = 360 * 361 * 8 * 16, StartCode = BuyCode + 8, FlyCode = StartCode + 3,
              AgainCode = FlyCode + 1;
    readonly List<byte> data = new List<byte>();
    int last = -1;
    public bool Advance() => Command(FlyCode);
    public bool Start(int p) => p >= 0 && p < 3 && Command(StartCode + p);
    public bool Buy(int i) => i >= 0 && i < 8 && Command(BuyCode + i);
    public bool Season() => Command(AgainCode);
    public bool Input(int yaw, int move, int keys,
                      int pitch = 14) => yaw >= 0 && yaw < 360 && move >= 0 && move <= 360 && keys >= 0 &&
                                         keys <= 7 && pitch >= -42 && pitch <= 63 &&
                                         Command(yaw + 360 * (move + 361 * (keys + 8 * ((pitch + 45) / 7))));
    bool Command(int n)
    {
        if (n < BuyCode)
        {
            if (!run.Tick(n % 360, n / 360 % 361, n / (360 * 361) % 8, (n / (360 * 361 * 8)) * 7 - 42))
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
            var r = new Run { cycle = Math.Min(8, run.cycle + 1), record = run.record, score = run.stars * 15 };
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
        return "FL1." + Hash(b, b.Length).ToString("X8") + "." + Convert.ToBase64String(b);
    }
    public static Journal Read(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length < 13 || !s.StartsWith("FL1.") || s[12] != '.')
            return null;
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
        var j = new Journal();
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
}
}
