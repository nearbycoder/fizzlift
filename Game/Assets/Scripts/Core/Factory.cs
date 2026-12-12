using System;
using System.Collections.Generic;

namespace Fizzlift
{
public sealed partial class Run
{
    // Centimetres. Positive Z points from dispatch toward the incoming freight doors.
    public const int HalfX = 3000, HalfZ = 2400, StartX = -1050, StartZ = -1860, StartYaw = 14;
    public const int Hopper = 90, Outlet = -768, Lift = -2150, Gallery = 690, LastCall = 12 * Hz;
    public const int RampStart = -920, RampEnd = 530, WalkwayX = 2490, BridgeZ = 1920;
    public static readonly int[] LaneX = { 0, -1390, 1390 };
    public int MaxStamina => 78 + rank[12] * 22;
    public int ShiftLength => Duration + LastCall + rank[10] * 12 * Hz;
    public int Elapsed => ShiftLength - left;
    public bool Night => Playing && left <= LastCall;
    public int AceThreshold => stage == 0 ? 4 : 8;
    public int Presses => 1 + rank[9];
    public int Belt => rank[8];
    public bool AutoShip => Belt == 3;
    public int CaseZ => -1030 - Belt * 306;
    public int CaseSize => 10 + rank[14] * 15;
    public int Ground(int px, int pz)
    {
        if (pz >= BridgeZ)
            return Gallery;
        if (Math.Abs(px) < WalkwayX)
            return 0;
        return Math.Min(Gallery, Math.Max(0, (pz - RampStart) * Gallery / (RampEnd - RampStart)));
    }
    public int y, stamina, vertical, todayMeters, todayCrates, todayLoaded, todayThrows, todayJumps;
    public int firstTrip;
    public int todayFirstKill, todayFirstSale, todayFirstPress, todayFirstCase;
    public int workDone;
    public int FreightPeriod => (22 - Math.Min(5, stage)) * Hz;
    public int GateTime => Elapsed % FreightPeriod;
    public int Pending
    {
        get {
            int count = 0;
            for (int i = 0; i < Slots; i++)
                if (mobs[i].wait > 0 && mobs[i].wait < left - LastCall)
                    count++;
            return count;
        }
    }
    public bool relayTaken;
    public int RelayX => day % 2 == 1 ? -2650 : 2650;
    public const int RelayZ = 1230;
    public bool running;
    public int Dist => Len(x - LaneX[Closest], z - Hopper);
    public bool Delivery => Dist <= 349 && y < 150;
    public int ShipDist => Len(x, z - Lift);
    public bool AtLift => ShipDist <= 352 && y < 150;
    public bool OnGallery => y >= Gallery;
    public int Closest => NearLane(x);
    public int CrateLane => NearCase(x, z);
    public int CrateDist => Len(x - LaneX[CrateLane], z - CaseZ);
    public int CollectedCount => bag.Count + carried.count;
    public int Queued
    {
        get {
            int n = 0;
            foreach (var b in bays)
                n += b.line.Count;
            return n;
        }
    }
    public int Ready
    {
        get {
            int n = 0;
            foreach (var b in bays)
                n += b.output.count;
            return n;
        }
    }
    public int Transit
    {
        get {
            int n = 0;
            foreach (var b in bays)
                foreach (var item in b.belt)
                    n += item.lot.count;
            return n;
        }
    }
    public int LeastBusy
    {
        get {
            int n = 0;
            for (int i = 1; i < Presses; i++)
                if (bays[i].line.Count < bays[n].line.Count)
                    n = i;
            return n;
        }
    }
    public int NearLane(int px)
    {
        if (Presses >= 2 && px < LaneX[1] / 2)
            return 1;
        if (Presses >= 3 && px > LaneX[2] / 2)
            return 2;
        return 0;
    }
    public int NearCase(int px, int pz)
    {
        int best = 0, d = int.MaxValue;
        for (int i = 0; i < Presses; i++)
        {
            if (bays[i].output.count == 0)
                continue;
            int dist = Len(px - LaneX[i], pz - CaseZ);
            if (dist < d)
            {
                d = dist;
                best = i;
            }
        }
        return best;
    }
    // Batches retain the price, grade and blend at bottling, even if a perk changes in transit.
    public struct Batch
    {
        public int kind, count, price, blends;
        public void Join(Batch other)
        {
            if (other.count == 0)
                return;
            kind = other.kind;
            count += other.count;
            blends += other.blends;
            price += other.price;
        }
    }
    public struct Parcel
    {
        public Batch lot;
        public int start, finish;
    }
    public sealed class Bay
    {
        public Queue<Seed> line = new Queue<Seed>();
        public Queue<Parcel> belt = new Queue<Parcel>();
        public Batch output;
        public int progress, prev = -1;
    }
    public readonly Bay[] bays = { new Bay(), new Bay(), new Bay() };
    public Batch carried;
    public sealed class Lob
    {
        public int x, z, y, dx, dz, age, life;
        public List<Seed> fruit;
        public Batch lot;
        public bool Landed => age >= life;
        public bool IsCase => lot.count > 0;
    }
    public List<Lob> loose = new List<Lob>();
    public int ThrowRange => Math.Max(200, 630 + rank[13] * 160 - tilt * 7 + y / 2);
    public int LandX => Clamp(x + Sin(heading) * ThrowRange / 1000, -2300, 2300);
    public int LandZ => Clamp(z + Cos(heading) * ThrowRange / 1000, -HalfZ + 100, 1920);
    static int Clamp(int v, int lo, int hi) => Math.Max(lo, Math.Min(hi, v));
    static void BoundMob(ref int px, ref int pz)
    {
        px = Clamp(px, -2380, 2380);
        pz = Clamp(pz, 308, 2020);
    }
    // A one-cell guard band surrounds the 48 x 18 m hunting floor. Visit each close pair
    // once, keeping the fixed simulation tick independent of the number of rendered frames.
    const int GridWidth = 40;
    readonly int[] grid = new int[GridWidth * 18], nextMob = new int[Max];
    void SeparateCrowd()
    {
        Array.Clear(grid, 0, grid.Length);
        for (int i = 0; i < Max; i++)
        {
            ref var m = ref mobs[i];
            if (!m.Live)
                continue;
            int cell = 1 + (m.x + 2400) / 135 + (1 + (m.z - 300) / 135) * GridWidth;
            for (int row = cell - GridWidth; row <= cell + GridWidth; row += GridWidth)
                for (int c = row - 1; c <= row + 1; c++)
                    for (int v = grid[c]; v != 0; v = nextMob[v - 1])
                    {
                        ref var mate = ref mobs[v - 1];
                        int dx = mate.x - m.x, dz = mate.z - m.z;
                        if (Math.Abs(dx) > 132 || Math.Abs(dz) > 132)
                            continue;
                        int gap = m.boss || mate.boss ? 132 : 108;
                        int d = Len(dx, dz);
                        if (d >= gap)
                            continue;
                        if (d == 0)
                        {
                            dx = 1;
                            dz = 0;
                            d = 1;
                        }
                        int push = Math.Min(12, (gap - d + 1) / 2);
                        int ax = dx * push / d, az = dz * push / d;
                        mate.x += ax;
                        mate.z += az;
                        m.x -= ax;
                        m.z -= az;
                        BoundMob(ref mate.x, ref mate.z);
                        BoundMob(ref m.x, ref m.z);
                    }
            nextMob[i] = grid[cell];
            grid[cell] = i + 1;
        }
    }
    static void Exclude(ref int px, ref int pz, int cx, int cz, int rx, int rz)
    {
        int dx = px - cx, dz = pz - cz;
        if (Math.Abs(dx) >= rx || Math.Abs(dz) >= rz)
            return;
        if (rx - Math.Abs(dx) < rz - Math.Abs(dz))
            px = cx + (dx < 0 ? -rx : rx);
        else
            pz = cz + (dz < 0 ? -rz : rz);
    }
    void ClampDeck()
    {
        x = Clamp(x, -HalfX + 66, HalfX - 66);
        z = Clamp(z, -HalfZ + 66, HalfZ - 66);
        if (z < -2010 && Math.Abs(x) > 2370)
        {
            if (z + 2010 > 2370 - Math.Abs(x))
                z = -2010;
            else
                x = x > 0 ? 2370 : -2370;
        }
        if (z > 2050)
        {
            for (int i = 0; i < 3; i++)
                if (y < Gallery - 120)
                    Exclude(ref x, ref z, LaneX[i], 2370, 368, 319);
        }
        for (int i = 0; i < Presses; i++)
        {
            Exclude(ref x, ref z, LaneX[i], -551, 289, 237);
            if (y < 86)
            {
                Exclude(ref x, ref z, LaneX[i], Hopper, 190, 180);
                Exclude(ref x, ref z, LaneX[i], (Outlet + CaseZ) / 2, 106, (Outlet - CaseZ) / 2 - 39);
            }
        }
    }
    void Move(int move, int keys)
    {
        int beforeX = x, beforeZ = z;
        bool sprint = move < 360 && (keys & RunFast) != 0;
        running = sprint && stamina > 0;
        if (running)
            stamina--;
        else if (!sprint)
            stamina = Math.Min(MaxStamina, stamina + 1);
        if (move < 360)
        {
            int speed = Speed + (running ? 12 : 0) + (rush > 0 ? 8 : 0);
            x += Sin(move) * speed / 1000;
            z += Cos(move) * speed / 1000;
        }
        if ((keys & Jump) != 0 && vertical == 0 && (y == 0 || y == Ground(beforeX, beforeZ)))
        {
            vertical = 37;
            todayJumps++;
        }
        ClampDeck();
        int ground = Ground(x, z);
        // Enter stairs from the foot, walk underneath the upper landings, or jump off the inside edge.
        if (ground > y + 36)
        {
            int prev = Ground(beforeX, beforeZ);
            // Block a side entry into the low end, including when walking downhill underneath it.
            if (ground < y + 230 && (prev <= y + 36 || prev >= y + 230))
            {
                if (Math.Abs(beforeX) < WalkwayX)
                    x = beforeX;
                else
                    z = beforeZ;
                ground = Ground(x, z);
            }
            if (ground > y + 36)
            {
                if (vertical > 0 && ground - y - vertical < 225)
                    vertical = 0;
                ground = 0;
            }
        }
        y += vertical;
        if (y <= ground)
        {
            y = ground;
            vertical = 0;
        }
        else
            vertical = Math.Max(-54, vertical - 5);
        if (!relayTaken && OnGallery && Len(x - RelayX, z - RelayZ) < 162)
        {
            charge = 100;
            relayTaken = true;
            onEvent?.Invoke(Charged, 0, 0);
        }
        todayMeters += Len(x - beforeX, z - beforeZ);
    }
    int LaneAt(int px, int pz)
    {
        int i = NearLane(px);
        return Len(px - LaneX[i], pz - Hopper) <= 267 ? i : -1;
    }
    void Feed(int lane, List<Seed> source)
    {
        foreach (Seed seed in source)
            bays[lane].line.Enqueue(seed);
        int qty = source.Count;
        todayLoaded += qty;
        source.Clear();
        if (todayFirstPress < 0)
            todayFirstPress = Elapsed;
        onEvent?.Invoke(Empty, qty, lane);
    }
    void Pay(Batch batch)
    {
        if (batch.count == 0)
            return;
        if (todayFirstSale < 0)
        {
            todayFirstSale = Elapsed;
            firstTrip = todayMeters;
        }
        Add(batch.price);
        shipped += batch.count;
        todaySold += batch.count;
        totalSold += batch.count;
        mixed += batch.blends;
        todayMix += batch.blends;
        totalMix += batch.blends;
        onEvent?.Invoke(Sale, batch.kind, batch.blends);
        onEvent?.Invoke(Shipped, batch.price, batch.count);
    }
    void ExtendBelt()
    {
        if (!AutoShip)
            return;
        // Existing crates join the extended line, with no sale at purchase time.
        foreach (var bay in bays)
        {
            if (bay.output.count > 0)
                bay.belt.Enqueue(new Parcel { lot = bay.output, start = workDone, finish = workDone + 35 });
            bay.output = default;
        }
    }
    void Throw()
    {
        if (loose.Count >= 12 || CollectedCount == 0)
            return;
        var lob = new Lob { x = x, z = z, y = y + 132, dx = LandX, dz = LandZ, life = 15 + y / 74 };
        if (carried.count > 0)
        {
            lob.lot = carried;
            carried = default;
        }
        else
        {
            lob.fruit = new List<Seed>(bag);
            bag.Clear();
        }
        // Keep missed throws reachable even if they collide with a machine.
        for (int i = 0; i < Presses; i++)
        {
            Exclude(ref lob.dx, ref lob.dz, LaneX[i], -550, 314, 262);
            if (lob.IsCase)
                Exclude(ref lob.dx, ref lob.dz, LaneX[i], Hopper, 208, 208);
        }
        // A miss never drops under the stairs, into a tank or inside a receiving gate.

        loose.Add(lob);
        todayThrows++;
        onEvent?.Invoke(Launch, 0, 0);
    }
    void HandleCargo(int keys)
    {
        bool collect = (keys & Vacuum) != 0;
        if ((keys & Toss) != 0)
            Throw();
        for (int j = loose.Count - 1; j >= 0; j--)
        {
            var lob = loose[j];
            if (!lob.Landed)
            {
                if (++lob.age < lob.life)
                    continue;
                int lane = LaneAt(lob.dx, lob.dz);
                if (lob.IsCase && Len(lob.dx, lob.dz - Lift) < 348)
                {
                    Pay(lob.lot);
                    loose.RemoveAt(j);
                    continue;
                }
                if (!lob.IsCase && lane >= 0)
                {
                    Feed(lane, lob.fruit);
                    loose.RemoveAt(j);
                    continue;
                }
                onEvent?.Invoke(Landed, 0, 0);
            }
            if (!collect || y > 145 || Len(x - lob.dx, z - lob.dz) > 303)
                continue;
            if (lob.IsCase)
            {
                if (carried.count > 0)
                    continue;
                carried = lob.lot;
            }
            else if (bag.Count + lob.fruit.Count <= Capacity)
                bag.AddRange(lob.fruit);
            else
                continue;
            loose.RemoveAt(j);
        }
        if (y > 145)
            return;
        if (bag.Count > 0 && Delivery)
            Feed(Closest, bag);
        if (Ready > 0 && collect && CrateDist <= 269)
        {
            var bay = bays[CrateLane];
            if (bay.output.count > 0 && carried.count == 0)
            {
                carried = bay.output;
                bay.output = default;
                todayCrates++;
                if (todayFirstCase < 0)
                    todayFirstCase = Elapsed;
                onEvent?.Invoke(Collected, carried.count, 0);
            }
        }
        if (carried.count > 0 && AtLift)
        {
            Pay(carried);
            carried = default;
        }
    }
    void Process()
    {
        workDone++;
        peakLine = Math.Max(peakLine, Queued);
        if (Queued == 0)
            todayIdle++;
        for (int i = 0; i < Presses; i++)
        {
            var b = bays[i];
            while (b.belt.Count > 0 && b.belt.Peek().finish <= workDone)
            {
                if (!AutoShip && b.output.count + b.belt.Peek().lot.count > CaseSize)
                    break;
                var next = b.belt.Dequeue();
                if (AutoShip)
                    Pay(next.lot);
                else
                    b.output.Join(next.lot);
            }
            if (b.line.Count == 0 || b.belt.Count > 48 || (!AutoShip && b.output.count + Multi > CaseSize))
                continue;
            b.progress += Rate * (rush > 0 ? 2 : 1);
            while (b.progress >= 240 && b.line.Count > 0)
            {
                b.progress -= 240;
                Seed f = b.line.Dequeue();
                bool blend = b.prev >= 0 && b.prev != f.kind;
                int price = Price[f.kind] * Multi * (f.rare ? 4 : 1) * (blend ? 2 : 1);
                Batch batch = new Batch { kind = f.kind, count = Multi,
                                          price = price * (perk == 0 ? 135 : 100) / 100, blends = blend ? 1 : 0 };
                b.belt.Enqueue(new Parcel { lot = batch, start = workDone,
                                            finish = workDone + 22 + Belt * 8 + (AutoShip && i > 0 ? 25 : 0) });
                b.prev = f.kind;
                onEvent?.Invoke(Packed, i, f.kind);
            }
        }
    }
}
}
