using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace Fizzlift
{
public partial class Flight
{
    // Static architecture shares a single vertex-colour mesh. Local +Z points toward arrivals.
    const string Iron = "192A31", Purlin = "394A50", Lagoon = "326263", Jade = "458077", Vanilla = "DEDDCB",
                 Honey = "D58B2C", Coral = "8B4434", Metal = "75888D";
    void BuildHall()
    {
        var verts = new List<Vector3>();
        var normals = new List<Vector3>();
        var colors = new List<Color32>();
        var tris = new List<int>();
        Mesh cube = meshes["box"];
        var vs = cube.vertices;
        var ns = cube.normals;
        var ts = cube.triangles;
        void Block(float x, float y, float z, float w, float h, float d, string hex, float yaw = 0,
                   float tilt = 0, float roll = 0)
        {
            Vector3 at = V(x, y, z), size = V(w, h, d);
            var rot = Q(yaw, tilt, roll);
            Color32 color = C(hex);
            foreach (int j in ts)
                tris.Add(verts.Count + j);
            for (int j = 0; j < vs.Length; j++)
            {
                verts.Add(at + rot * Vector3.Scale(vs[j], size));
                normals.Add(rot * ns[j]);
                colors.Add(color);
            }
        }
        // Clear ridge over the spine, with arched transverse frames every eight metres.
        for (int j = -3; j <= 3; j++)
        {
            float z = j * 8;
            Block(0, 21.8f, z, 18.8f, .68f, .56f, Iron);
            Block(0, 21.5f, z, 18.8f, .085f, .65f, Metal);
            for (int k = -2; k <= 2; k++)
                Block(k * 3.75f, 22.1f, z + 3.95f, .155f, .23f, 8.28f, Purlin);
            for (int s = -1; s <= 1; s += 2)
            {
                Block(20 * s, 19.29f, z, 22.58f, .82f, .62f, Iron, 0, 0, -12.5f * s);
                Block(20 * s, 18.87f, z, 22.74f, .132f, .72f, Metal, 0, 0, -12.5f * s);
                Block(26.2f * s, 15.34f, z, 9.2f, .46f, .516f, Purlin, 0, 0, -41 * s);
                Block(29.56f * s, 9.13f, z, 1.01f, 18.42f, .82f, Iron);
                Block(29 * s, 10.2f, z, .19f, 9.7f, .513f, Metal);
                if (j == 3)
                    continue;
                Block(s * 20f, 19.87f, z + 4, 22.37f, .201f, 8.19f, "4A5358", 0, 0, -12.5f * s);
                for (int a = 0; a < 5; a++)
                    Block(s * (10.2f + a * 4), 21.82f - .89f * a, z + 4, .18f, .269f, 8.09f, Purlin);
                Block(s * 30.25f, 3.69f, z + 4, .46f, 7.38f, 8.07f, Lagoon);
                Block(s * 30.25f, 14.8f, z + 4, .46f, 5.62f, 8.07f, Coral);
                Block(s * 30.05f, 7.58f, z + 4, .64f, .43f, 8, Vanilla);
                Block(s * 30.05f, 11.87f, z + 4, .66f, .52f, 8, Honey);
                Block(s * 30, 9.79f, z + 4, .316f, 4.43f, .17f, Iron);
                Block(s * 30, 10.69f, z + 4, .26f, .153f, 8, Iron);
                Block(s * 29.7f, .56f, z + 4, .74f, 1.19f, 8, Iron);
                Block(s * 29.5f, 1.23f, z + 4, .46f, .131f, 8, Honey);
                Block(s * 29.58f, 5.9f, z + 4, .57f, .924f, 8, Vanilla);
                Block(s * 29.19f, 13.114f, z + 4, .45f, .48f, 8.12f, Honey);
            }
        }
        // Two end bulkheads. The main freight doors are framed below the gallery.
        for (int s = -1; s <= 1; s += 2)
        {
            Block(0, 3.37f, 24.25f * s, 60.55f, 6.76f, .46f, Jade);
            Block(0, .461f, 23.92f * s, 60, .92f, .251f, Iron);
            Block(0, 1.066f, 23.92f * s, 60, .274f, .261f, Lagoon);
            Block(0, 5.55f, 23.96f * s, 60, .81f, .295f, Vanilla);
            Block(0, 6.74f, 23.96f * s, 60, 1.6f, .42f, Coral);
            Block(0, 14.95f, 24.25f * s, 60.55f, 6.12f, .46f, "AF592E");
            Block(0, 18.75f, 24.31f * s, 43, 2.46f, .39f, Purlin);
            Block(0, 20.687f, 24.31f * s, 24, 2.27f, .36f, Iron);
            Block(0, 12.13f, 23.88f * s, 60, .484f, .617f, Vanilla);
            Block(0, 11.68f, 23.79f * s, 60, .39f, .756f, Honey);
            Block(0, 7.56f, 23.84f * s, 60, .574f, .589f, Iron);
            Block(0, 10.41f, 24 * s, 60, .161f, .192f, Purlin);
            for (int j = -6; j <= 6; j++)
            {
                Block(4.57f * j, 9.73f, 24 * s, .221f, 4.08f, .32f, Iron);
                if (j % 3 == 0)
                    Block(4.57f * j, 12.1f, 23.72f * s, .429f, 9.4f, .654f, Iron);
            }
            // Catwalk, with alternate plated stair treads and double handrails.
            Block(27 * s, 14.303f, 5.51f, .072f, 7.24f, .072f, Iron);
            Block(27 * s, 10.74f, 5.51f, 4.216f, 1.312f, .28f, Iron);
            Block(27.5f * s, 6.67f, 12.21f, 5.21f, .442f, 13.96f, Purlin);
            Block(27.5f * s, 6.823f, 12.21f, 5.24f, .153f, 13.96f, "799A9C");
            Block(24.98f * s, 6.59f, 12.21f, .313f, .636f, 13.96f, Honey);
            for (int j = 0; j < 36; j++)
            {
                float y = (j + 1) * 6.9f / 36, z = -9.2f + (j + .5f) * 14.5f / 36;
                Block(27.43f * s, y - .134f, z, 5.087f, .268f, .408f, Purlin);
                Block(27.43f * s, y - .052f, z - .163f, 5.087f, .111f, .098f, j % 4 == 0 ? Honey : "A7C0BB");
                if (j % 4 == 0)
                    Block(24.98f * s, y + .46f, z, .124f, 1.24f, .124f, Iron);
            }
            for (int j = 0; j < 3; j++)
                Block(24.97f * s, 3.27f + j * .61f, -1.95f, .172f, .155f, 16.17f, j == 1 ? Iron : Honey, 0,
                      -25.46f);
            for (int j = 0; j <= 7; j++)
                Block(24.98f * s, 7.396f, 5.3f + j * 1.989f, .135f, 1.21f, .135f, Iron);
            for (int j = 0; j < 2; j++)
                Block(24.98f * s, 7.42f + j * .556f, 12.21f, .174f, .128f, 13.94f, j == 0 ? Iron : Honey);
            for (int j = -1; j <= 1; j++)
            {
                float x = s * (j + 2) * 7.02f;
                Block(x, 15.91f, 23.41f * s, .131f, 3.393f, .172f, Lagoon);
            }
            // Cross-floor intake threshold, inset strip lights and warning dashes.
            for (int a = 0; a < 3; a++)
            {
                float x = s * (6.961f + 7 * a);
                Block(x, .046f, 2.798f, 8.741f, .09f, .46f, Iron);
                Block(x, .101f, 2.805f, 8.287f, .04f, .151f, "9CFFEC");
                Block(x, .589f, 2.82f, .371f, 1.178f, .513f, Iron);
                Block(x, 1.152f, 2.819f, .398f, .211f, .523f, Honey);
                Block(x, 1.33f, 2.82f, .242f, .14f, .329f, "BAFFF3");
            }
            // Dispatch apron, service bays and guide stripes.
            Block(3.28f * s, .063f, -21.97f, .293f, .122f, 4.26f, Honey);
            Block(3.32f * s, 3.14f, -23.32f, .761f, 6.25f, .93f, Iron);
            Block(3.32f * s, 3.19f, -22.873f, .293f, 5.714f, .119f, "FFF698");
            for (int j = 0; j < 3; j++)
            {
                float x = s * (7.97f + 6.632f * j);
                Block(x, 2.796f, -23.80f, 5.93f, 4.146f, .393f, Lagoon);
                Block(x, 2.85f, -23.581f, 5.56f, 3.659f, .132f, Purlin);
                for (int a = 0; a < 8; a++)
                    Block(x, 1.434f + .409f * a, -23.456f, 5.21f, .315f, .179f, Metal);
            }
        }
        Block(0, 6.637f, 21.6f, 60, .526f, 4.8f, Purlin);
        Block(0, 6.805f, 21.6f, 60, .191f, 4.8f, "74979B");
        Block(0, 6.648f, 19.18f, 60, .52f, .151f, Iron);
        Block(0, 6.799f, 19.081f, 60, .166f, .091f, Honey);
        for (int i = -12; i <= 12; i++)
            Block(i * 2.057f, 7.381f, 19.27f, .139f, 1.327f, .141f, Iron);
        for (int i = 0; i < 2; i++)
            Block(0, 7.41f + .571f * i, 19.27f, 49.94f, .121f, .159f, i == 0 ? Iron : Honey);
        for (int j = -2; j <= 2; j++)
        {
            Block(10.06f * j, 5.95f, 21.59f, .289f, .836f, 4.79f, Iron);
            Block(10.06f * j, 4.845f, 22.18f, .296f, .3f, 4.251f, Iron, 0, 42);
        }
        Block(0, .066f, -21.86f, 6.41f, .156f, 4.16f, Iron);
        Block(0, .167f, -21.86f, 5.968f, .06f, 3.847f, "3FC1AD");
        for (int j = -6; j <= 6; j++)
            Block(j * .462f, .161f, -19.963f, .252f, .061f, .363f, Honey, -28);
        Block(0, 6.26f, -23.31f, 7.432f, .63f, .928f, Iron);
        Block(0, 2.71f, -23.75f, 6.13f, 5.456f, .352f, "173351");
        for (int j = 0; j < 3; j++)
        {
            Block(0, 2.96f + j * .991f, -23.43f, 5.92f, .122f, .157f, Metal);
            for (int s = -1; s <= 1; s += 2)
                Block(s * .51f, 1.22f + j * .859f, -23.184f, 1.441f, .305f, .173f, Honey, 0, 0, -s * 31);
        }
        // Enamel signs and suspended lamps.
        void Sign(float x, float y, float z, float w, float h, string edge)
        {
            Block(x, y, z, w + .291f, h + .277f, .341f, Iron);
            Block(x, y, z, w, h, .392f, edge);
            Block(x, y, z, w - .176f, h - .189f, .44f, Iron);
            for (int s = -1; s <= 1; s += 2)
                for (int k = -1; k <= 1; k += 2)
                    Block(x + s * (w * .5f - .252f), y + k * (h * .5f - .255f), z, .092f, .09f, .46f, Vanilla);
        }
        Sign(0, 13.97f, 23.186f, 13.38f, 3.37f, Honey);
        Sign(0, 8.781f, -22.65f, 15.83f, 3.5f, Honey);
        Sign(0, 14.58f, -23.341f, 13.25f, 3.843f, Vanilla);
        for (int j = 0; j < 3; j++)
        {
            float x = Run.LaneX[j] * .01f;
            Sign(x, 7.395f, 18.98f, 4.428f, 1.855f, Vanilla);
            for (int k = -2; k <= 2; k++)
                Block(x, 16.59f, k * 8, .081f, 6.82f, .081f, Iron);
        }
        meshes["hall"] =
            new Mesh { indexFormat = IndexFormat.UInt32, vertices = verts.ToArray(), normals = normals.ToArray(),
                       colors32 = colors.ToArray(), triangles = tris.ToArray() };
    }
    void Panel(Vector3 p, Vector3 size, string color, float angle = 0)
    {
        Draw("box", p, Q(angle), size, null, 0, C(color));
    }
    void Mist(Vector3 pos, float width, float height, Color color, float swirl = 0)
    {
        if (Vector3.Dot(pos - transform.position, transform.forward) < .5f)
            return;
        Draw("plane", pos, transform.rotation * Q(0, 90), V(width, 1, height), vapor, swirl, color);
    }
    void Services(int side, float night)
    {
        int yaw = side > 0 ? 0 : 180;
        Prop("freighter",
             V(32 * Mathf.Sin(anim * .091f + side), 10.4f + 1.2f * Mathf.Sin(anim * .17f), side * 43), yaw);
        for (int j = 0; j < 6; j++)
        {
            float along = j * 8 - 20;
            Prop("duct", V(29.47f * side, 4.353f, along), side * 90);
            Prop("gantry", V(11.697f * side, 19.694f, along), side * 90);
            Prop("duct", V(along, 16.61f, 23.32f * side), yaw);
            if (j < 3)
            {
                float x = (7.97f + 6.632f * j) * side;
                Prop("worklight", V(x, 5.156f, -23.39f), 180);
                if (j == 1)
                    Prop("cargo", V(x, 2.788f, -23.278f), 180, 1.055f);
            }
        }
        for (int j = 0; j < 2; j++)
        {
            float x = side * (7.33f + j * 13.91f);
            Prop("sidePipe", V(x - .367f, 0, 23.5f));
            Prop("wheel", V(x, 2.635f, 22.913f));
            x = side * (11.265f + j * 6.638f);
            Prop("sidePipe", V(x + .367f, 0, -23.48f), 180);
            Prop("wheel", V(x, 2.635f, -22.893f), 180);
        }
        Prop("dockLight", V(side * 3.32f, 6.618f, -23.306f), 180, 1.437f);
        Prop("level", V(side * 20.751f, 6.64f, 19.063f), 0, .637f);
        Draw("exit", V(side * 27.28f, .026f, -11.3f), Q(0, 90), U(1.36f));
        for (int j = 0; j < 5; j++)
        {
            var light = V(side * 13.9f, 13.262f, (j - 2) * 8);
            Prop("pendant", light, 0, 1.36f);
            Mist(light - V(0, .576f, 0), 5.62f, 4.51f, new Color(1, .866f, .531f, .246f + night * .35f));
        }
    }
    static readonly string[] Pennants = { "standard0", "standard1", "standard2",
                                          "standard3", "standard4", "standard5" };
    static readonly string[] Placards = { "placard0", "placard1", "placard2",
                                          "placard3", "placard4", "placard5" };
    void Scenery()
    {
        var state = page == Page.Title ? display : r;
        int k = state.stage;
        float night = state.day == 0 ? 0 : Mathf.SmoothStep(0, 1, (Run.LastCall + 38 - state.left) / 45f);
        Shader.SetGlobalFloat("_Night", night);
        Shader.SetGlobalFloat("_PressCount", state.Presses);
        Shader.SetGlobalColor("_Route", FruitColors[k]);
        Shader.SetGlobalColor("_Sky", Color.Lerp(Color.Lerp(C(Sky[k]), C("728B9A"), .78f), C("20396A"), night));
        Shader.SetGlobalColor("_Haze", Color.Lerp(Color.Lerp(C(Fog[k]), C("DFE7DD"), .81f), C("6F7BBB"), night));
        Shader.SetGlobalColor("_Deck", C(Deck[k]));
        Draw("sky", transform.position, Q(), U(274), sky);
        Draw("box", V(0, -.29f, 0), Q(), V(60.1f, .58f, 48.1f), floor);
        StartExposure(state);
        Draw("hall", Vector3.zero, Q(), U(1), surface);
        Prop("skyworks", V(0, 14.74f, -23.067f), 180, 2.627f);
        Prop("dispatch", V(0, 8.949f, -22.387f), 180, 2.89f);
        Prop("arrive", V(0, 14.12f, 22.921f), 0, 2.44f);
        for (int i = 0; i < 10; i++)
        {
            float angle = i * 36 + 14 + k * 3;
            Vector3 p = Q(angle) * V(0, 3 + i % 3 * 3, 57 + (i % 4) * 4);
            Prop("isle", p, angle, 2.36f);
            Prop(Trees[k], p + V(5.28f, 2.84f, 1.41f), angle, 1.57f);
            if (i % 4 == 0)
                Prop("balloon",
                     Q(angle + 18 + anim * .48f) * V(0, 11 + Mathf.Sin(anim + i) * 1.48f + i % 3 * 2, 78), angle,
                     .95f);
            Draw("cloud", Q(angle + anim * .38f) * V(0, 10 + i % 3 * 7, 56), Q(angle), U(3), null, 0,
                 Color.Lerp(Color.white, C("627A9A"), night));
        }
        for (int s = -1; s <= 1; s += 2)
        {
            for (int j = -2; j <= 2; j++)
            {
                float x = s * 29.665f;
                if (j != 0)
                {
                    Vector3 pos = V(9.441f * j, 14.766f, s * 23.59f);
                    Prop("vent", pos, s == 1 ? 0 : 180, 1.038f);
                    Draw("vane", pos - V(0, 0, s * .386f), Q(s == 1 ? 0 : 180, 0, anim * 46), U(1));
                }
                Prop("fern", V(x * .964f, 11.83f, j * 8 + .21f), s * 90, 1.25f);
            }
            for (int j = 0; j < 2; j++)
            {
                Prop("silo", V(s * (25.781f + j * 3.14f), 0, -22.213f), s * 153);
                Prop("fern", V(s * (6.64f + j * 12.593f), 11.722f, 23.25f), s * 57, 1.36f);
                Prop("fern", V(s * (9.12f + j * 10.37f), 11.793f, -23.119f), s * 34, 1.36f);
            }
            Prop("upstairs", V(27 * s, 10.81f, 5.31f), 0, .787f);
            Services(s, night);
            for (int j = 0; j < 2; j++)
            {
                float px = (j == 0 ? 7 : 20.87f) * s;
                Prop(Pennants[k], V(px, 6.29f, 18.87f), 0, 1.176f);
                Prop(Pennants[k], V(s * 23.98f, 6.33f, j == 0 ? 13.31f : 1.03f), s * 90, .98f);
            }
            Prop(Placards[k], V(s * 29.44f, 2.757f, -12), 90 * s, .964f);
            Prop(Placards[k], V(s * 25.531f, 3.046f, 23.531f), 0, .928f);
        }
        for (int j = 0; j < 5; j++)
        {
            Vector3 light = V(0, 13.262f, (j - 2) * 8);
            Prop("pendant", light, 0, 1.36f);
            Mist(light - V(0, .576f, 0), 5.62f, 4.51f, new Color(1, .866f, .531f, .246f + night * .35f));
        }
        for (int i = 0; i < 3; i++)
        {
            float x = Run.LaneX[i] * .01f;
            bool open = i <= k;
            Prop("chute", V(x, 0, 23.299f));
            float sec = state.GateTime * .05f;
            float until = state.FreightPeriod * .05f - sec;
            if (until < 2 && !state.Night && state.left > Run.LastCall + until * 20)
                sec = -until;
            float gate = open && !state.Night ? Mathf.Clamp01(Mathf.Min(8.25f - sec, sec + 2)) : 0;
            float dock = Mathf.Clamp01(Mathf.Min(7.24f - sec, sec + 1));
            if (gate > .97f && dock > .01f)
                Prop("pod", V(x, 0, 24 - 1.02f * dock), 0, dock);
            Draw("shutter", V(x, 4.44f * gate, 23.277f), Q(), V(1, Mathf.Max(.001f, 1 - gate), 1));
            Prop("number" + (i + 1), V(x, 7.434f, 18.73f), 0, 1.659f);
            Panel(V(x, 5.463f, 22.983f), V(3.597f, .264f, .297f), open ? "A9FFE1" : Coral);
            Draw("keepClear", V(x, .022f, 16.72f), Q(0, 90), U(1.113f));
            for (int side = -1; side <= 1; side += 2)
            {
                var lamp = V(x + 3.217f * side, 5.362f, 22.984f);
                Prop("dockLight", lamp, 0, 1.4f);
                if (gate > .01f)
                    Mist(lamp + V(0, .289f, -.288f), 2.41f, 2.38f,
                         new Color(1, .579f, .122f, .6f + .28f * Mathf.Sin(anim * 9)));
            }
            if (i < state.Presses)
                Production(state, i, x);
            else
            {
                // Quieter empty expansion slots in the first shift.
                for (int s = -1; s <= 1; s += 2)
                {
                    Panel(V(x + s * 2.82f, .012f, -5.6f), V(.095f, .023f, 4.88f), "91B8C5");
                    Panel(V(x, .012f, -5.6f + s * 2.397f), V(5.63f, .023f, .094f), "91B8C5");
                }
            }
        }
        Vector3 relay = V(state.RelayX * .01f, Run.Gallery * .01f, Run.RelayZ * .01f);
        Prop("relay", relay);
        if (!state.relayTaken)
        {
            var at = relay + V(0, 1.39f + .176f * Mathf.Sin(anim * 3.65f), 0);
            Prop("star", at, anim * 96, 1.19f);
            Draw("halo", at, Q(anim * 84, 51), U(1.72f));
        }
        for (int i = 0; i < state.rank[7]; i++)
        {
            float angle = anim * 42 + i * 137;
            Vector3 lane = V(Run.LaneX[i % state.Presses] * .01f, 0, 5.37f);
            var drone = lane + Q(angle) * V(0, 3.41f + .31f * Mathf.Sin(anim * 2 + i), 5.84f);
            Prop("bee", drone, angle - 80, 1.26f);
            for (int side = -1; side <= 1; side += 2)
                Prop("beeRotor", drone + Q(angle - 80) * V(side * .548f, .173f, 0) * 1.26f,
                     angle + anim * side * 621, 1.26f);
            Mist(drone + V(0, -.346f, 0), .796f, .51f, new Color(.28f, 1, .921f, .61f));
        }
        if (sale > 0 && page == Page.Play)
        {
            float t = 1 - sale / 1.06f;
            Prop("soda" + saleKind, V(0, .246f + t * t * 5.9f, -21.42f), anim * 118, 1.293f);
            Prop("halo", V(0, .183f + t * t * 5.9f, -21.42f), 0, 2.16f);
        }
        FinishExposure();
        foreach (var lob in state.loose)
        {
            float t = Mathf.Clamp01((lob.age + acc) / lob.life);
            Vector3 p = Vector3.Lerp(V(lob.x, lob.y, lob.z), V(lob.dx, lob.IsCase ? 4 : 36, lob.dz), t) * .01f;
            Shadow(p, 2.25f, 1.71f);
            p.y += 8 * t * (1 - t);
            if (lob.IsCase)
                Basket(p, Q(t * 360), .86f, lob.lot);
            else
                Draw(Cargo(lob.fruit[0]), p, Q(0, t * 360 + 35, 43), U(.53f));
        }
    }
    void Basket(Vector3 p, Quaternion rot, float size, Run.Batch lot, Material material = null)
    {
        Draw("basket", p, rot, U(size), material);
        for (int j = 0; j < Mathf.Min(lot.count, 8); j++)
        {
            float dx = lot.count == 1 ? 0 : ((j % 4) - (Mathf.Min(lot.count, 4) - 1) * .5f) * .427f;
            var d = V(dx, .135f, lot.count > 4 ? (j < 4 ? -.225f : .225f) : 0);
            Draw("soda" + lot.kind, p + rot * d * size, rot, U(size * .925f), material);
        }
    }
    void Conveyor(Vector3 start, Vector3 end)
    {
        Vector3 axis = end - start;
        float length = axis.magnitude;
        var dir = Quaternion.LookRotation(axis);
        var p = (start + end) * .5f;
        Draw("box", p + V(0, .604f, 0), dir, V(1.54f, .483f, length), null, 0, Ink);
        for (int s = -1; s <= 1; s += 2)
            Draw("box", p + dir * V(s * .781f, .785f, 0), dir, V(.148f, .349f, length), null, 0, C(Jade));
        int count = Mathf.CeilToInt(length / .412f);
        for (int j = 0; j < count; j++)
        {
            var a = Vector3.Lerp(start, end, (j + .5f) / count);
            Draw("box", a + V(0, .844f, 0), dir, V(1.4f, .095f, length / count * .894f), null, 0, C("526886"));
            if (j % 6 == 0)
                Draw("box", a + V(0, .255f, 0), dir, V(1.422f, .509f, .356f), null, 0, C(Honey));
        }
    }
    void Production(Run state, int i, float x)
    {
        var bay = state.bays[i];
        var dest = V(x, 0, state.CaseZ * .01f);
        var from = V(x, 0, -7.42f);
        var intake = V(x, 0, .9f);
        var boiler = V(x, 0, -5.51f);
        var lift = V(0, 0, -21.5f);
        Shadow(boiler, 9.18f, 7.72f, .4f);

        Prop("bottleworks", boiler);
        Prop("pressTrim", boiler);
        Draw("line", intake + V(0, .034f, 3.433f), Q(180, 90), U(1.053f));
        Draw("ram", boiler + V(0, 2.128f - Mathf.Sin(bay.progress * Mathf.PI / 240) * .64f, -2.032f), Q(), U(1));
        Draw("dial", boiler + V(0, 4.312f, -1.561f), Q(0, 0, 77 - bay.progress * .664f), U(1));
        Prop("hatch", intake);
        for (int j = 0; j < 6; j++)
            Draw("roller", intake + V(0, -.442f, .436f * (j - 2.5f)), Q(0, anim * (j % 2 == 0 ? 172 : -172)),
                 V(1, .8f, .8f), wound: page == Page.Title ? 0 : rollers[i]);
        Panel(intake - V(0, 1.083f, 0), V(3.682f, .27f, 3.219f), "10192B");
        for (int s = -1; s <= 1; s += 2)
        {
            Panel(intake + V(s * 1.626f, -.365f, 0), V(.241f, 1.226f, 3.186f), Iron);
            Panel(intake + V(0, -.365f, s * 1.41f), V(3.241f, 1.226f, .221f), Purlin);
            Panel(intake + V(s * 1.492f, -.155f, 0), V(.082f, .079f, 2.65f), "82FADF");
            Panel(V(x + s * .698f, .154f, -2.1f), V(.251f, .32f, 2.69f), Honey);
            for (int j = 0; j < 3; j++)
            {
                float t = (anim * .485f + j * .333f + (s + 1) * .131f) % 1;
                float strength = bay.line.Count > 0 ? 1 : .449f;
                var drift = V(s * 1.85f + t * .946f, 6.11f + t * 2.75f, .56f + t * t * .855f);
                Mist(boiler + drift, (.92f + t * 2.6f) * strength, 1.25f + t * 2.11f,
                     new Color(.817f, .915f, .923f, .556f * strength * Mathf.Sin(t * Mathf.PI)), 1 + t + j);
            }
        }
        Panel(boiler + V(0, 2.143f, 1.637f), V(4.146f, 1.556f, .25f), Iron);
        Prop("milltype", boiler + V(0, 2.245f, 1.798f), 180, 1.16f);
        float prog = bay.progress / 240f;
        if (bay.line.Count > 0)
        {
            Panel(boiler + V(1.83f * (1 - prog), 1.581f, 1.783f), V(3.66f * prog, .127f, .048f), Honey);
            var m = bay.line.Peek();
            Draw(dropNames[m.kind], V(x, .594f, -.449f - prog * 3.42f), Q(anim * 127), U(1.24f));
        }
        Conveyor(from, dest);
        if (state.AutoShip)
            Conveyor(dest, lift);
        else
        {
            Shadow(dest, 3.61f, 2.37f);
            Panel(dest + V(0, .409f, 0), V(2.085f, .817f, 1.36f), Iron);
            Panel(dest + V(0, .806f, 0), V(2.117f, .141f, 1.393f), Jade);
            // The crate shelf lights up when it has bottles ready for collection.
            for (int j = -1; j <= 1; j += 2)
            {
                Panel(dest + V(.861f * j, .46f, -.691f), V(.127f, .538f, .041f), Purlin);
                Panel(dest + V(.865f * j, .62f, -.721f), V(.113f, .095f, .029f),
                      bay.output.count > 0 ? "A7FFF3" : Iron);
            }
            Panel(dest + V(0, .462f, -.701f), V(1.505f, .247f, .037f), Purlin);
            if (bay.output.count > 0)
            {
                float filled = Mathf.Clamp01(bay.output.count / (float)state.CaseSize);
                Panel(dest + V(-.668f * (1 - filled), .462f, -.737f), V(1.336f * filled, .133f, .043f),
                      filled == 1 ? "FFF6CA" : "A3FFF0");
            }
            Basket(dest + V(0, .89f, 0), Q(), 1, bay.output);
        }
        float step = state.workDone * .074f % 1;
        for (int j = 0; j <= state.Belt; j++)
        {
            float t = (j + step) / (state.Belt + 1);
            Vector3 pos = Vector3.Lerp(from, dest, t);
            for (int side = -1; side <= 1; side += 2)
                Panel(pos + V(.232f * side, .895f, 0), V(.57f, .028f, .107f), "BDDCCA", -side * 28);
        }
        int ct = 0;
        foreach (var pkg in bay.belt)
        {
            float t = Mathf.Clamp01((state.workDone + acc - pkg.start) / (pkg.finish - pkg.start));
            float first = state.AutoShip ? (i == 0 ? .86f : .65f) : 1;
            var p = t < first ? Vector3.Lerp(from, dest, t / first)
                              : Vector3.Lerp(dest, lift, (t - first) / (1 - first));
            Prop("soda" + pkg.lot.kind, p + V(0, .916f, 0), anim * 57, .97f);
            if (++ct > 22)
                break;
        }
    }
}
}
