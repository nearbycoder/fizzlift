using System;

namespace Fizzlift
{
public sealed partial class Run
{
    // The first entry of a family is its regular shipment. The other entries
    // are new animals that yield the same local juice, including for blends.
    public static readonly int[] FirstWild = { 1, 4, 7, 10, 13, 17, 21 };
    public static int WildCount(int k) => FirstWild[k + 1] - FirstWild[k];
    readonly int[] arrivals = new int[Count];
    internal bool originalRoster;
    public readonly struct Beat
    {
        public readonly int ticks, forward, side;
        public readonly bool track;
        // Trackers steer continuously. Other beats commit to their opening direction.
        public Beat(int ticks, int forward, int side = 0, bool track = false)
        {
            this.ticks = ticks;
            this.forward = forward;
            this.side = side;
            this.track = track;
        }
    }
    public sealed class Animal
    {
        public readonly string name, tip;
        public readonly int health, lift;
        public readonly Beat[] steps;
        public Animal(string name, string tip, int health, int lift, params Beat[] steps)
        {
            this.name = name;
            this.tip = tip;
            this.health = health;
            this.lift = lift;
            this.steps = steps;
        }
    }
    // Health as a percentage of the local species. Lift is in cm. The last
    // beat of each pattern is a visible wind-up before the next opening.
    public static readonly Animal[] Wild = {
        null,
        new Animal(
            "Zestwing",
            "The striped abdomen tilts before a flyby. It circles back on the opposite wing. Wait for the hover.",
            90, 46, new Beat(13, 19, 6), new Beat(19, 3, 14, true), new Beat(7, 0)),
        new Animal("Rollquat",
                   "An armored kumquat that rolls in a straight line, then coasts. Step across its path as the " +
                   "plates settle.",
                   115, 0, new Beat(24, 18), new Beat(12, 6), new Beat(10, 1)),
        new Animal(
            "Pomelshell",
            "Eight tentacles pull this pomelo sideways. It backs into its shell before reaching forward again.",
            108, 0, new Beat(11, 13), new Beat(17, 5, -9, true), new Beat(8, -6)),
        new Animal(
            "Kiwi Stilt",
            "Two long steps and a jab. The beak stays down between strides, so aim where the second step ends.",
            89, 0, new Beat(7, 18, 8), new Beat(5, 0), new Beat(7, 18, -8), new Beat(6, 22), new Beat(8, 0)),
        new Animal(
            "Pearsaw",
            "Watch the forked mandibles. It cuts across your path, pivots, then closes the gap from the side.",
            118, 0, new Beat(16, 6, 16), new Beat(12, 21, -4), new Beat(9, 1, 2)),
        new Animal("Melonjaw",
                   "The striped back gives away a low ambush. It makes a short rush and turns slowly while its " +
                   "jaws reset.",
                   125, 0, new Beat(12, 28), new Beat(25, 5, 3, true), new Beat(12, 0)),
        new Animal("Bramble Ray",
                   "The dark wings bank in a wide spiral. Cut inside the curve when it starts to glide away.",
                   101, 49, new Beat(30, 8, 17, true), new Beat(12, -7, 11), new Beat(6, 3)),
        new Animal("Currant Coil",
                   "A glowing eye drifts above a curtain of tentacles. It slides one way, doubles back, then " +
                   "dives straight in.",
                   93, 56, new Beat(10, 24), new Beat(12, 4, 12), new Beat(18, 3, -12), new Beat(7, 0)),
        new Animal(
            "Frost Grape",
            "Four glassy wings hold this grape almost still between three quick darts. Follow the last turn.", 83,
            54, new Beat(6, 23, 13), new Beat(6, 0), new Beat(6, 20, -17), new Beat(5, 0), new Beat(8, 25),
            new Beat(9, 0)),
        new Animal("Fig Widow",
                   "Eight legs skitter around you, first one way and then the other. Watch for a short pounce " +
                   "between arcs.",
                   93, 0, new Beat(9, 25), new Beat(14, 6, 19, true), new Beat(11, 6, -17, true),
                   new Beat(6, -4)),
        new Animal("Damson Ram",
                   "Spiral horns drop before a long charge. Dodge twice. This ram turns for a second rush " +
                   "before it rests.",
                   117, 0, new Beat(18, 28), new Beat(7, 1), new Beat(13, 24), new Beat(14, 0)),
        new Animal(
            "Mirecap",
            "A mangosteen shell hides four heavy feet. It follows your turns until the crown dips for a shove.",
            134, 0, new Beat(8, 19), new Beat(32, 9, 0, true), new Beat(9, 0)),
        new Animal(
            "Lychee Fang",
            "Follow the hood as it weaves from side to side. When the coils pull back, move across the lunge.",
            95, 0, new Beat(11, 29), new Beat(8, 11, 14), new Beat(8, 11, -14), new Beat(8, 11, 14),
            new Beat(8, -9)),
        new Animal("Cherry Pair",
                   "Two cherries on one stem. They take turns leading a sideways hop and come together for a " +
                   "short rush.",
                   104, 0, new Beat(8, 21), new Beat(12, 8, -19), new Beat(12, 8, 19), new Beat(6, 1)),
        new Animal("Rosefin",
                   "The glowing lure bobs above a strawberry jaw. It curves into a bite, then retreats along a " +
                   "straight line.",
                   111, 21, new Beat(18, 15, 14, true), new Beat(9, 27), new Beat(16, -12), new Beat(7, 2)),
        new Animal("Rambutan",
                   "The spines flare on a tight turn. It darts past, circles close and slips away to try the " +
                   "other side.",
                   107, 0, new Beat(17, 22, 5), new Beat(19, 2, -23, true), new Beat(9, -6, -5)),
        new Animal(
            "Starskip",
            "Five golden points mark a stuttering diagonal run. It folds up for a moment after the last skip.",
            85, 0, new Beat(6, 20, 19), new Beat(4, 0), new Beat(6, 20, -19), new Beat(4, 0), new Beat(6, 20, 19),
            new Beat(9, 0)),
        new Animal(
            "Cococlaw",
            "A curled tail rises over the split coconut. It sidesteps with both claws open, then snaps back in.",
            122, 0, new Beat(9, 29), new Beat(12, -5, 14), new Beat(19, 6, -12, true), new Beat(9, 0)),
        new Animal(
            "Banana Roc",
            "A fan of yellow wings sweeps across the floor in two long passes. Turn as it banks for the return.",
            94, 51, new Beat(19, 19, -17), new Beat(17, 20, 15), new Beat(10, 4, 8, true), new Beat(6, 0)),
        new Animal("Durian Rex",
                   "The spiked tail swings as it gathers speed. The first steps track you, but the final " +
                   "sprint goes straight.",
                   135, 0, new Beat(10, 11, 0, true), new Beat(10, 18, 0, true), new Beat(17, 30),
                   new Beat(10, 4), new Beat(11, 0))
    };
    int Passenger(int k)
    {
        int ticket = arrivals[k]++;
        if (ticket % 2 == 0)
            return 0;
        return FirstWild[k] + (ticket / 2 + daysHere - 1) % WildCount(k);
    }
    void WildStep(ref Mob m)
    {
        // Clear the ramp before beginning the first maneuver.
        if (--m.turn > 0 && m.beat < 0)
            return;
        var steps = Wild[m.wild].steps;
        bool next = m.turn <= 0;
        if (next)
        {
            m.beat = (m.beat + 1) % steps.Length;
            m.turn = steps[m.beat].ticks;
            if (m.beat == 0)
                m.hand = -m.hand;
        }
        var b = steps[m.beat];
        if (!next && !b.track)
            return;
        int dx = x - m.x, dz = z - m.z, n = Math.Max(1, Len(dx, dz));
        int tangent = b.side * m.hand;
        m.vx = (dx * b.forward - dz * tangent) / n;
        m.vz = (dz * b.forward + dx * tangent) / n;
    }
}
}
