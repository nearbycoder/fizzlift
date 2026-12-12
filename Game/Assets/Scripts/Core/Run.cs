using System;
using System.Collections.Generic;

namespace Fizzlift
{
// Integer centimetres, 20 Hz. All game rules (including purchases) run here.
public sealed partial class Run
{
    public const int Hz = 20, Duration = 80 * Hz, Count = 6, Max = 168;
    public const int Attack = 1, Vacuum = 2, Pulse = 4, RunFast = 8, Jump = 16, Toss = 32;
    public static readonly string[] Places = { "Tangerine Pier", "Lime Lagoon",  "Bluebell Bluffs",
                                               "Plum Hollow",    "Pitaya Peaks", "Solar Summit" };
    public static readonly string[] Fruit = { "Tang", "Limeling", "Bluebat", "Plumkin", "Pitaya", "Pineking" };
    public static readonly string[] Kings = { "Big Zest",   "The Sour Baron", "Admiral Blue",
                                              "Count Pulp", "Madame Thorn",   "King Bristle" };
    public static readonly string[] Notes = {
        "The soda tap at the pier ran dry. Then the oranges grew teeth. Kill the Tangs and send us your first " +
            "batch!",
        "The Limelings drank the lagoon. Watch for their zigzags. Alternate flavors in the press to make blends.",
        "The Bluebats travel in tight little flocks. Save a shockwave for when they swoop in together.",
        "There's a rumble under the orchard. The purple ones charge straight at you. Sidestep and burst the " +
            "pack.",
        "These prickly pink things take a beating. Get close to double your damage, then suck up the whole " +
            "spill.",
        "The last tap in the sky belongs to King Bristle. Finish the summit order, bring him down and light " +
            "the festival."
    };
    public static readonly string[] Gear = { "Thump",        "Ricochet",      "Vortex",      "Flask",
                                             "Rollers",      "Twin taps",     "Skates",      "Bee crew",
                                             "Freight belt", "Extra presses", "Overtime",    "Feed chutes",
                                             "Spring coil",  "Lob assist",    "Pallet jack", "Citrus popper" };
    public static readonly int[] Caps = { 10, 5, 6, 8, 10, 5, 6, 5, 3, 2, 5, 6, 5, 4, 4, 1 };
    static readonly int[] BaseCost = { 3, 390, 36, 12, 17, 46, 14, 2600, 83, 2340, 220, 52, 25, 13, 18, 177 };
    static readonly int[] Life = { 17, 28, 44, 66, 94, 141 };
    static readonly int[] Price = { 3, 8, 22, 57, 124, 241 };
    static readonly int[] Orders = { 44, 780, 2850, 6400, 11200, 19400 };
    static readonly int[] Heads = { 34, 161, 448, 718, 1094, 1735 };
    static readonly int[] Mixes = { 0, 55, 162, 311, 460, 776 };
    public static readonly string[] Perks = { "Golden hour", "Swarm call", "Turbo press" };
    public static readonly string[] PerkText = { "+35% coins", "More targets", "+40% speed" };
    public struct Mob
    {
        public int x, z, vx, vz, kind, hp, full, flash, wait, turn;
        public bool boss, rare, ace;
        public int wild, beat, hand;
        public bool Tell => wild != 0   ? beat == Wild[wild].steps.Length - 1
                            : kind == 1 ? turn % 10 <= 2
                            : kind == 5 ? turn % 17 <= 4
                                        : turn <= (kind == 3 ? 7 : 4);
        public int Form(int slot, int day) => wild != 0 ? 4 + wild - FirstWild[kind]
                                              : boss    ? 3
                                              : ace     ? 1
                                                        : (slot + day - 1 + kind) % 3;
        public bool Live => wait == 0 && hp > 0;
        public bool Core => wait == 0 && hp == 0;
    }
    public struct Seed
    {
        public int kind, wild;
        public bool rare;
    }
    // These counters are reconstructed from the inputs, never used to unlock a stop.
    public readonly int[,] formKills = new int[Count, 8];
    public int Discovered
    {
        get {
            int found = 0;
            foreach (int n in formKills)
                if (n > 0)
                    found++;
            return found;
        }
    }
    public int BaseHealth(int k, int form)
    {
        int hp = Life[k] * (form == 3 ? 21 : 1) * (4 + cycle) / 4;
        return form < 4 ? hp : (hp * Wild[FirstWild[k] + form - 4].health + 50) / 100;
    }
    public Mob[] mobs = new Mob[Max];
    public int[] rank = new int[Gear.Length], kills = new int[Count], logStars = new int[Count];

    public List<Seed> bag = new List<Seed>();
    public int x, z, heading, tilt = 7, left, day, stage, perk, cycle, score, earned, shipped, featured, mixed,
                              kingKills;
    public int totalKills, totalSold, totalMix, record, rares, combo, charge, rush, delay, streak;
    public int todayKills, todaySold, todayCoins, todayMix, todayBest, peakLine, todayIdle, daysHere;
    public int focus = -1, guard, stars, boosts;
    int fire, bee;
    uint seed = 73471;
    public bool crowned, won, stamped;
    public int stamps;
    public int AceSlot => Max - 2;
    public static readonly string[] Aces = { "Dash", "Shell", "Spark" };
    public int AceKind => Math.Min(2, stamps);
    public bool AceHunt => mobs[AceSlot].Live;
    public bool BossHunt => mobs[BossSlot].Live;
    public bool Playing => left > 0;
    public int Order => Orders[stage] * (4 + cycle) / 4;
    public int Hunt => Heads[stage] * (4 + cycle) / 4;
    public int Mix => Mixes[stage] * (4 + cycle) / 4;
    public bool Qualified => stamps == 3 && shipped >= Order && featured >= Hunt && mixed >= Mix;
    public bool Complete => Qualified && crowned;
    public int Capacity => 1 + rank[3] * (rank[3] + 3) / 2;
    public int Power => 2 + rank[0] * (rank[0] + 3) / 2;
    public int Reach => rank[2] == 0 ? 220 : 345 + rank[2] * 122;
    public int Speed => 21 + rank[6] * 3;
    public int Rate => (6 + rank[4] * 4 + rank[4] * rank[4] / 2) * (perk == 2 ? 14 : 10) / 10;
    public int Multi => 1 + rank[5];
    public int Slots => 3 + stage * 3 + rank[11] * (8 + rank[11] * 2) + (perk == 1 ? 5 : 0);
    public bool HasPopper => rank[15] > 0;
    public int FireRange => HasPopper ? 1800 : 280;
    public bool Frenzy => left > LastCall && left <= LastCall + Hz * 14;
    public int BossSlot => Max - 1;
    public int BonusGoal => 4 + stage * 3;
    public bool Bonus => todayBest >= BonusGoal;
    public int Gift => Price[stage] * (2 + stage * 4);
    public Action<int, int, int> onEvent;
    public const int Hit = 0, Kill = 1, Grab = 2, Empty = 3, Sale = 4, Surge = 5, Boss = 6, Bump = 7, Shield = 8,
                     Packed = 9, Shipped = 10, Collected = 11, Siren = 12, Launch = 13, Landed = 14, Charged = 15;
    static readonly int[] sin = MakeSin();
    static int[] MakeSin()
    {
        var a = new int[360];
        for (int i = 0; i < 360; i++)
            a[i] = (int)Math.Round(Math.Sin(i * Math.PI / 180) * 1000);
        return a;
    }
    public static int Sin(int deg) => sin[(deg % 360 + 360) % 360];
    public static int Cos(int deg) => Sin(deg + 90);
    public static int Len(int a, int b) => (int)Math.Sqrt(a * a + b * b);
    int Roll(int max)
    {
        seed ^= seed << 13;
        seed ^= seed >> 17;
        seed ^= seed << 5;
        return (int)(seed % (uint)max);
    }
    static bool Aim(int dx, int dz, int yaw, int width)
    {
        int side = Math.Abs(dx * Cos(yaw) - dz * Sin(yaw));
        int dot = dx * Sin(yaw) + dz * Cos(yaw);
        return dot > 0 && side < width * 1000 + dot / 12;
    }
    public int Need(int i)
    {
        switch (i)
        {
        case 1:
        case 7:
            return rank[i] + 1;
        case 5:
        case 11:
        case 10:
            return rank[i];
        case 8:
            return rank[i];
        case 9:
            return rank[i] * 2 + 1;
        case 12:
        case 13:
        case 14:
            return rank[i] / 2;
        case 15:
            return 0;
        case 3:
            return Math.Max(0, (rank[i] - 1) / 2);
        default:
            return rank[i] / 2;
        }
    }
    public int Cost(int i)
    {
        int n = BaseCost[i];
        for (int j = 0; j < rank[i]; j++)
            n = i == 8 || i == 9                                   ? n * 8
                : i == 1 || i == 5 || i == 7 || i == 10 || i == 11 ? n * 6
                                                                   : n * 332 / 100;
        return n;
    }
    public bool Buy(int i)
    {
        if (Playing || won || i < 0 || i >= Gear.Length || rank[i] >= Caps[i] || Need(i) > stage ||
            Cost(i) > score)
            return false;
        score -= Cost(i);
        rank[i]++;
        if (i == 8)
            ExtendBelt();
        return true;
    }
    public bool Depart()
    {
        if (Playing || won || !Complete)
            return false;
        logStars[stage] = (daysHere <= 6 ? 3 : daysHere <= 9 ? 2 : 1);
        stars += logStars[stage];
        if (stage == Count - 1)
        {
            won = true;
            return true;
        }
        stage++;
        stamps = shipped = featured = mixed = daysHere = 0;
        crowned = false;
        return true;
    }
    public bool Begin(int choice)
    {
        if (Playing || won || choice < 0 || choice > 2)
            return false;
        stamped = false;
        perk = choice;
        day++;
        daysHere++;
        left = ShiftLength;
        x = StartX;
        z = StartZ;
        heading = StartYaw;
        y = vertical = 0;
        stamina = MaxStamina;
        relayTaken = running = false;
        firstTrip = 0;
        todayCrates = todayLoaded = todayMeters = todayJumps = todayThrows = 0;
        todayFirstKill = todayFirstPress = todayFirstCase = todayFirstSale = -1;
        todayKills = todaySold = todayMix = todayCoins = todayBest = peakLine = todayIdle = combo = streak =
            fire = delay = bee = rush = 0;
        focus = -1;
        guard = 0;
        Array.Clear(arrivals, 0, Count);
        tilt = 1;
        for (int i = 0; i < Max; i++)
        {
            mobs[i] = new Mob { wait = -1 };
            if (i < Slots)
            {
                // The first pod is already docked. Its passengers keep spilling out behind the leader.
                if (i == 0)
                    Spawn(i);
                else
                    mobs[i].wait = 7 + i * 103 / Slots;
            }
        }
        if (Qualified && !crowned)
            Spawn(BossSlot);
        return true;
    }
    void Spawn(int i)
    {
        bool king = i == BossSlot, ace = i == AceSlot;
        int k = king || ace || i < 2 || Roll(100) < 46 ? stage : Roll(stage + 1);
        bool rare = !king && !ace && i != 0 && Roll(100) < (Frenzy ? 26 : 5);
        int hp = Life[k] * (king ? 21 : ace ? (AceKind == 1 ? 8 : 5) : rare ? 2 : 1) * (4 + cycle) / 4;
        int wild = originalRoster || king || ace ? 0 : Passenger(k);
        if (wild != 0)
            hp = (hp * Wild[wild].health + 50) / 100;
        int gateway = LaneX[i % Math.Min(3, stage + 1)];
        int sx = gateway + Roll(312) - 156, sz = 1960;
        if (king || ace)
        {
            sx = 0;
            sz = 1560;
        }
        mobs[i] = new Mob { x = sx,
                            z = sz,
                            vx = i == 0 ? -4 : Roll(21) - 10,
                            vz = -15,
                            hp = hp,
                            full = hp,
                            kind = k,
                            wild = wild,
                            beat = -1,
                            hand = i % 2 == 0 ? 1 : -1,
                            rare = rare,
                            boss = king,
                            ace = ace,
                            turn = i == 0 ? 63 : 29 + Roll(48) };
        if (wild != 0)
            mobs[i].turn = 16 + i % 7;
        if (ace || king)
            onEvent?.Invoke(Boss, i, k);
    }
    int NextTruck()
    {
        // Pods dock in waves. High capacity increases the load each pod carries.
        return FreightPeriod - GateTime + Roll(94) + 1;
    }
    int LocalStep(ref Mob m)
    {
        if (--m.turn <= 0)
        {
            int angle = Roll(360), s = 4 + Roll(6) + m.kind;
            int dx = x - m.x, dz = z - m.z, n = Math.Max(1, Len(dx, dz));
            m.turn = 12 + Roll(32);
            if (!m.ace && !m.boss && m.kind < 2 && n < 390 && Roll(100) < 50)
            {
                m.vx = -dx * 12 / n;
                m.vz = -dz * 12 / n;
                m.turn = 10;
            }
            else if (m.ace || m.boss || m.kind == 3 || Roll(100) < 19)
            {
                s = m.ace ? (AceKind == 0 ? 29 : AceKind == 1 ? 10 : 19) : m.kind == 3 ? 24 : m.boss ? 15 : 11;
                m.vx = dx * s / n;
                m.vz = dz * s / n;
            }
            else if (m.kind == 2)
            {
                m.vx = (dx - dz) * 13 / n;
                m.vz = (dx + dz) * 13 / n;
            }
            else
            {
                m.vx = Sin(angle) * s / 1000;
                m.vz = Cos(angle) * s / 1000;
            }
        }
        if (m.kind == 1 && m.turn % 10 == 0 && m.z < 1740)
        {
            int v = m.vx;
            m.vx = -m.vz;
            m.vz = v;
        }
        if ((m.kind == 5 || m.ace && AceKind == 2) && m.turn % 17 == 0 && m.z < 1740)
        {
            m.vx = -m.vx;
            m.vz = -m.vz;
        }
        int speed = 100;
        if (m.z < 1740 && !m.ace && !m.boss)
        {
            switch (m.kind)
            {
            case 1:
                speed = m.Tell ? 24 : 128;
                break; // fold, then spring
            case 2:
                speed = 111;
                break;
            case 3:
                speed = m.Tell ? 16 : 115;
                break; // lower horns before the next charge
            case 4:
                speed = m.Tell ? 39 : m.turn > 36 ? 169 : 95;
                break;
            case 5:
                speed = m.Tell ? 22 : 84;
                break;
            }
        }
        return speed;
    }
    void Walk(ref Mob m)
    {
        int speed = 100;
        if (m.wild != 0)
            WildStep(ref m);
        else
            speed = LocalStep(ref m);
        int ax = m.x + m.vx * speed / 100, az = m.z + m.vz * speed / 100;
        BoundMob(ref ax, ref az);
        if (ax != m.x + m.vx * speed / 100 || az != m.z + m.vz * speed / 100)
        {
            m.vx = -m.vx;
            m.vz = -m.vz;
            m.turn = m.wild == 0 ? 6 : Math.Min(6, m.turn);
        }
        m.x = ax;
        m.z = az;
        if (m.flash > 0)
            m.flash--;
        if (y > 125)
            return;
        int gap = m.boss ? 206 : m.ace ? 130 : 89;
        if (Len(x - ax, z - az) < gap)
        {
            int d = Math.Max(1, Len(x - ax, z - az));
            m.x = x + (ax - x) * gap / d;
            m.z = z + (az - z) * gap / d;
            if (ax == x && az == z)
                m.x += gap;
            BoundMob(ref m.x, ref m.z);
            if (delay != 0)
                return;
            int n = Math.Max(1, Len(x - ax, z - az));
            x += (x - ax) * 58 / n;
            z += (z - az) * 58 / n;
            ClampDeck();
            m.vx = -m.vx;
            m.vz = -m.vz;
            delay = 15;
            onEvent?.Invoke(Bump, 0, 0);
        }
    }
    void Strike(int i, int damage)
    {
        ref var m = ref mobs[i];
        if (!m.Live || m.boss && guard > 0)
            return;
        int old = m.hp;
        m.hp = Math.Max(0, m.hp - damage);
        if (m.boss && old > m.full / 2 && m.hp <= m.full / 2)
        {
            m.hp = m.full / 2;
            guard = 3 + stage;
            // Reinforcements ensure a late boss can always be unshielded, even after the last pod.
            int need = guard;
            for (int j = 0; j < BossSlot; j++)
                if (mobs[j].Live)
                    need--;
            for (int j = Slots; j < AceSlot && need > 0; j++)
            {
                if (mobs[j].wait != -1)
                    continue;
                Spawn(j);
                need--;
            }
            m.x = x > 0 ? -605 : 605;
            m.z = 1450;
            onEvent?.Invoke(Shield, guard, 0);
        }
        m.flash = 3;
        onEvent?.Invoke(Hit, i, damage);
        if (m.hp != 0)
            return;
        if (guard > 0)
            guard--;
        if (m.ace)
        {
            stamps++;
            stamped = true;
        }
        if (m.boss)
        {
            crowned = true;
            kingKills++;
        }
        totalKills++;
        todayKills++;
        if (todayFirstKill < 0)
            todayFirstKill = Elapsed;
        kills[m.kind]++;
        if (!m.ace)
            formKills[m.kind, m.Form(i, day)]++;
        if (m.kind == stage)
            featured++;
        if (m.rare)
            rares++;
        combo++;
        streak = 58;
        todayBest = Math.Max(todayBest, combo);
        record = Math.Max(record, combo);
        if (rush == 0)
            charge = Math.Min(100, charge + (m.rare ? 20 : 9));
        onEvent?.Invoke(Kill, i, m.kind);
    }
    void Add(int money)
    {
        score = (int)Math.Min(2000000000L, (long)score + money);
        earned = (int)Math.Min(2000000000L, (long)earned + money);
        todayCoins += money;
    }
    public bool Tick(int yaw, int move, int keys, int pitch = 14)
    {
        if (!Playing || yaw < 0 || yaw >= 360 || move < 0 || move > 360 || keys < 0 || keys > 63 || pitch < -60 ||
            pitch > 84)
            return false;
        heading = yaw;
        tilt = pitch;
        Move(move, keys);
        HandleCargo(keys);
        if (left == LastCall)
            onEvent?.Invoke(Siren, 0, 0);
        if (fire > 0)
            fire--;
        if (rush > 0)
            rush--;
        if (delay > 0)
            delay--;
        if (streak > 0 && --streak == 0)
            combo = 0;
        bool wave = (keys & Pulse) != 0 && charge == 100;
        if (wave)
        {
            charge = 0;
            rush = 72;
            boosts++;
            onEvent?.Invoke(Surge, 0, 0);
        }
        focus = -1;
        int best = int.MaxValue;
        int drone = -1;
        bool collect = (keys & Vacuum) != 0 || rush > 0;
        if (Slots >= 12)
            SeparateCrowd();
        for (int i = 0; i < Max; i++)
        {
            ref var m = ref mobs[i];
            if (m.wait < 0)
                continue;
            if (m.wait > 0)
            {
                if (Night)
                    continue;
                if (--m.wait == 0)
                    Spawn(i);
                continue;
            }
            if (m.Live)
                Walk(ref m);
            int dx = m.x - x, dz = m.z - z, n = Len(dx, dz);
            if (m.Live)
            {
                int w = m.boss ? 165 : m.ace ? 107 : m.rare ? 81 : 66;
                if (!HasPopper)
                    w += 46;
                int height = y +
                             (m.boss  ? 19
                              : m.ace ? 72
                                      : 111) -
                             (m.wild != 0   ? Wild[m.wild].lift
                              : m.kind == 2 ? 43
                              : m.kind == 5 ? 19
                                            : 0);
                bool vertical = Math.Abs(n * Sin(tilt) - height * Cos(tilt)) < 1000 * w + 112 * n ||
                                (y < 70 && n < 275 && tilt >= -7);
                if (z >= -220 && n <= FireRange && vertical && Aim(dx, dz, yaw, w) && (y < 200 || HasPopper) &&
                    (!m.boss || guard == 0))
                {
                    int err = Math.Abs(dx * Cos(yaw) - dz * Sin(yaw)) / 180;
                    if (n + err < best)
                    {
                        focus = i;
                        best = n + err;
                    }
                }
                if (wave && n < 750 && (y < 185 || OnGallery))
                    Strike(i, Power * 4);
            }
            if (!m.Core)
                continue;
            if (drone == -1)
                drone = i;
            if (y < 145 && z > -300 && bag.Count < Capacity && collect && n < Reach + (rush > 0 ? 350 : 0))
            {
                if (n > 129 && rank[2] > 0)
                {
                    m.x -= dx * 106 / n;
                    m.z -= dz * 106 / n;
                }
                else
                {
                    bag.Add(new Seed { kind = m.kind, wild = m.wild, rare = m.rare || m.boss || m.ace });
                    m.wait = m.boss || m.ace || i >= Slots ? -1 : NextTruck();
                    onEvent?.Invoke(Grab, i, m.kind);
                    if (drone == i)
                        drone = -1;
                }
            }
        }
        if (focus >= 0 && (keys & Attack) != 0 && fire == 0 && mobs[focus].Live)
        {
            var t = mobs[focus];
            fire = rush > 0 ? 2 : HasPopper ? 4 : 11;
            Strike(focus, Power * (Len(x - t.x, z - t.z) < 345 ? 2 : 1));
            int hops = rank[1];
            for (int i = 0; i < Max && hops > 0; i++)
            {
                var m = mobs[i];
                if (i != focus && m.Live && Len(m.x - t.x, m.z - t.z) < 420 + rank[1] * 40)
                {
                    Strike(i, Power);
                    hops--;
                }
            }
        }
        if (rank[7] > 0 && ++bee >= 100 / rank[7] && drone >= 0 && Queued < 120)
        {
            ref var m = ref mobs[drone];
            bee = 0;
            int lane = LeastBusy;
            bays[lane].line.Enqueue(new Seed { kind = m.kind, wild = m.wild, rare = m.rare || m.ace || m.boss });
            m.wait = m.boss || m.ace || drone >= Slots ? -1 : NextTruck();
            onEvent?.Invoke(Grab, drone, -lane - 1);
        }
        Process();
        if (!stamped && stamps < 3 && todayKills >= AceThreshold && mobs[AceSlot].wait < 0)
            Spawn(AceSlot);
        if (!crowned && Qualified && mobs[BossSlot].wait < 0)
            Spawn(BossSlot);
        if (--left == 0 && Bonus && todaySold > 0)
            Add(Gift);
        return true;
    }
}
}
