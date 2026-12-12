using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;
namespace Fizzlift
{
public partial class Flight
{
    // Presentation only. These impact effects never consume the campaign RNG or change a pickup.
    static readonly Color[] Juice = { C("C62013"), C("9D2220"), C("690F44"),
                                      C("920C29"), C("D00D42"), C("BC3013") };
    static readonly Color Artery = C("B50D1F"), Dark = C("61081A");
    static readonly float[] LiftSpeed = { 1.02f, 1.31f, .76f, .95f, 1.19f, .87f };
    static readonly float[] Spread = { 1.12f, .85f, 1.36f, .91f, .97f, 1.14f };
    struct Fleck
    {
        public Vector3 p, v;
        public float age, radius, spin, angle, ttl;
        public string model;
        public int bounces;
        public Color tint;
    }
    // Free slots wrap, keeping the newest impacts visible even during a late-game Burst.
    readonly Fleck[] spray = new Fleck[480], chunks = new Fleck[80];
    struct Mark
    {
        public Vector3 at, w, h;
        public Color ink;
        public float age, life, seed;
        public bool pool;
    }
    readonly Mark[] pools = new Mark[64], drops = new Mark[224];
    int sprayIndex, chunkIndex, poolIndex, dropIndex;
    static readonly float[] Pools = { 1.73f, 1.45f, 1.59f, 1.84f, 1.63f, 1.77f };
    void Stain(Vector3 at, Vector3 tangent, Color color, float size, bool pool = false)
    {
        if (gore != 2 || Mathf.Abs(at.x) > 29.82f || Mathf.Abs(at.z) > 23.78f)
            return;
        tangent.y = 0;
        if (tangent.sqrMagnitude < .003f)
            tangent = Vector3.forward;
        Vector3 along = tangent.normalized;
        at.y = pool ? .019f : .023f;
        float radius = pool ? size : size * Between(1.61f, 2.91f);
        var mark = new Mark { at = at,
                              w = Vector3.Cross(Vector3.up, along) * radius,
                              h = along * radius * (pool ? Between(.83f, 1.21f) : Between(1, 2.17f)),
                              ink = color,
                              life = pool ? Between(16, 21) : Between(4.52f, 9f),
                              seed = Random.value,
                              pool = pool };
        if (pool)
            pools[poolIndex++ % (eco ? 28 : pools.Length)] = mark;
        else
            drops[dropIndex++ % (eco ? 78 : drops.Length)] = mark;
    }
    void DrawStains(Mark[] marks, Vector3 camera, float dt)
    {
        for (int i = 0; i < marks.Length; i++)
        {
            ref Mark m = ref marks[i];
            if (m.life <= 0)
                continue;
            m.age += dt;
            if (m.age >= m.life)
            {
                m.life = 0;
                continue;
            }
            if ((m.at - camera).sqrMagnitude > (m.pool ? 1369 : 196))
                continue;
            float t = m.age / m.life;
            float spread =
                m.pool
                    ? (.43f + .44f * (1 - Mathf.Exp(-m.age * 10)) + .15f * Mathf.SmoothStep(0, 1, m.age * .57f))
                    : 1;
            var tint = m.ink * (1 - .343f * t);
            tint.a = (m.pool ? .982f : .91f) * Mathf.Clamp01(4 * (1 - t));
            Quad(m.at, m.w * spread, m.h * spread, tint, m.pool ? 1 : 2, m.seed);
        }
    }
    readonly Fleck[] clouds = new Fleck[20];
    readonly Fleck[] mills = new Fleck[9];
    readonly float[] collapsed = new float[Run.Max];
    readonly float[] rollers = new float[3];
    int puffIndex, millIndex;
    void Puff(Vector3 p, Vector3 v, float radius, Color ink)
    {
        clouds[puffIndex++ % clouds.Length] =
            new Fleck { p = p, v = v, radius = radius, ttl = .362f, tint = ink, spin = Random.value };
    }
    void FeedSplash(int lane, int kind, int count, float delay)
    {
        if (gore != 2)
            return;
        mills[millIndex++ % mills.Length] =
            new Fleck { p = Intake(lane), ttl = delay, angle = lane,
                        radius = Mathf.Min(1.39f, .69f + count * .16f), tint = Fluid(kind) };
    }
    void PressSpray(float dt)
    {
        for (int lane = 0; lane < rollers.Length; lane++)
            rollers[lane] = Mathf.Max(0, rollers[lane] - dt * .212f);
        for (int j = 0; j < mills.Length; j++)
        {
            ref Fleck f = ref mills[j];
            if (f.ttl <= 0)
                continue;
            f.ttl -= dt;
            if (f.ttl > 0)
                continue;
            rollers[(int)f.angle] = 1;
            Vector3 p = f.p - Vector3.up * .338f;
            Puff(p, Vector3.up * 1.8f, 1.15f, f.tint);
            for (int i = 0; i < (eco ? 12 : 26); i++)
            {
                var v = V(Between(-4, 4), Between(2.36f, 6.03f), Between(-3, 3));
                spray[sprayIndex++ % spray.Length] =
                    new Fleck { p = p + Vector3.right * Between(-.75f, .75f), v = v * f.radius,
                                radius = Between(.017f, .055f) * f.radius, ttl = 1.26f, tint = f.tint };
            }
        }
    }
    void Aerosol(float dt)
    {
        for (int j = 0; j < clouds.Length; j++)
        {
            ref Fleck cloud = ref clouds[j];
            if (cloud.ttl <= 0)
                continue;
            cloud.ttl -= dt;
            cloud.age += dt;
            cloud.p += cloud.v * dt;
            float t = cloud.age / .362f;
            float radius = cloud.radius * (.42f + t * .95f);
            var c = cloud.tint;
            c.a = .399f * Mathf.Clamp01(1 - t) *
                  Mathf.InverseLerp(.45f, 1.2f, (cloud.p - transform.position).magnitude);
            Quad(cloud.p, transform.right * radius, transform.up * radius * .84f, c, 5, cloud.spin + t * .046f);
        }
    }
    static Vector3 Pattern(int k, int j, Vector3 v, Vector3 dir)
    {
        Vector3 across = Vector3.Cross(Vector3.up, dir);
        float side = (j % 2 == 0 ? 1 : -1);
        switch (k)
        {
        case 0: // Segments shear outward in a low crescent.
            if (j % 3 != 1)
                return v * .39f + across * side * Between(3.24f, 5.171f) + Vector3.up * Between(1.12f, 3.314f);
            break;
        case 1: // Two jets break over the folded haunches.
            if (j % 3 == 0)
                return v * .26f + Vector3.up * Between(4.32f, 7.42f) + across * side * 1.731f;
            break;
        case 2: // Wing tips fling a streak on either side before the body lands.
            if (j % 3 != 2)
                return v * .474f + across * side * Between(3.78f, 6.336f) + Vector3.down * Between(.325f, 1.2f);
            break;
        case 3: // The heavy stone pushes a second wave forward.
            if (j % 2 == 0)
                return v * .635f + dir * Between(1.785f, 5.419f) + Vector3.up * 1.86f;
            break;
        case 4: // Seed clusters travel in radial groups between the bracts.
            if (j % 4 != 2)
                return v * .31f + Q((j % 7) * 360f / 7) * dir * Between(2.656f, 4.77f) +
                       Vector3.up * Between(1.41f, 4.43f);
            break;
        case 5: // A strong central column leaks through the hard scales.
            if (j % 3 == 1)
                return v * .229f + Vector3.up * Between(3.91f, 6.12f);
            break;
        }
        return v;
    }
    readonly Fleck[] glass = new Fleck[24];
    int glassIndex;
    float leftStain, rightStain;
    void SplashBack(int kind, float strength)
    {
        if (strength <= .02f || gore != 2)
            return;
        bool right = r.HasPopper || swing > 0;
        leftStain = Mathf.Min(1, leftStain + strength * (right ? .46f : 1.312f));
        rightStain = Mathf.Min(1, rightStain + strength * (right ? 1.312f : .46f));
        if (!motion || strength < .18f)
            return;
        for (int j = 0; j < Mathf.CeilToInt(strength * 7); j++)
        {
            float a = Between(-Mathf.PI, Mathf.PI);
            float x = Mathf.Cos(a), y = Mathf.Sin(a);
            float t = Between(.697f, 1.014f) / Mathf.Max(Mathf.Abs(x), Mathf.Abs(y));
            glass[glassIndex++ % glass.Length] =
                new Fleck { p = V(x * t, y * t, 0),
                            radius = Between(.028f, .153f) * Mathf.Min(1, strength + .27f),
                            spin = Between(.05f, .197f), ttl = Between(.423f, 1.247f), tint = Fluid(kind) };
        }
    }
    void DrawGlass(float dt)
    {
        for (int i = 0; i < glass.Length; i++)
        {
            ref var bead = ref glass[i];
            if (bead.ttl <= 0)
                continue;
            bead.age += dt;
            bead.ttl -= dt;
            if (!motion || page != Page.Play || hideHud)
                continue;
            bead.p.y -= dt * bead.age * bead.spin;
            float wide = bead.radius / eye.aspect;
            var c = bead.tint;
            c.a = .74f * Mathf.Clamp01(bead.ttl * 2.71f);
            Quad(bead.p, Vector3.right * wide, Vector3.up * (bead.radius * (1 + bead.age * .48f)), c, 4,
                 i * .194f);
        }
    }
    Material liquid;
    Mesh splashes;
    // Up to two quads per spray bead, one per cloud, mark or visor droplet.
    readonly List<Vector3> quadPos = new List<Vector3>(5376);
    readonly List<Vector4> quadUV = new List<Vector4>(5376);
    readonly List<Color32> quadInk = new List<Color32>(5376);
    readonly List<int> quadTris = new List<int>(8064);
    void InitPulp()
    {
        liquid = new Material(Resources.Load<Shader>("Juice"));
        splashes = new Mesh { name = "Juice and fragments" };
        splashes.MarkDynamic();
    }
    void ClearPulp()
    {
        System.Array.Clear(spray, 0, spray.Length);
        System.Array.Clear(chunks, 0, chunks.Length);
        System.Array.Clear(pools, 0, pools.Length);
        System.Array.Clear(drops, 0, drops.Length);
        leftStain = rightStain = 0;
        System.Array.Clear(rollers, 0, rollers.Length);
        System.Array.Clear(clouds, 0, clouds.Length);
        System.Array.Clear(mills, 0, mills.Length);
        System.Array.Clear(collapsed, 0, collapsed.Length);
        puffIndex = millIndex = 0;
        System.Array.Clear(glass, 0, glass.Length);
        glassIndex = 0;
        sprayIndex = chunkIndex = poolIndex = dropIndex = 0;
    }
    static float Between(float lo, float hi) => Random.Range(lo, hi);
    static Color Fluid(int kind) => Color.Lerp(Juice[kind], Random.value < .52f ? Artery : Dark,
                                               Between(.11f, .91f));
    void Spurt(int i, bool lethal)
    {
        if (gore == 0)
            return;
        var m = r.mobs[i];
        int k = m.kind;
        bool large = m.boss || m.ace;
        float power = lethal ? (m.boss ? 1.78f : m.ace ? 1.34f : m.rare ? 1.14f : 1) : .47f;
        Vector3 at = Place(m);
        at.y = sizes[i] > 0 ? positions[i].y : m.boss ? 1.57f : k == 2 ? 1.04f : .624f;
        Vector3 dir = at - transform.position;
        dir.y = 0;
        float distance = dir.magnitude;
        dir = distance < .01f ? transform.forward : dir / distance;
        bool reduced = eco || Application.isMobilePlatform || distance > 10;
        if (!lethal)
            at -= dir * .28f;
        if (lethal && gore == 2)
        {
            collapsed[i] = .381f;
            Puff(at, dir * 1.051f + Vector3.up * 1.191f, power * 1.182f, Juice[k]);
            if (large)
                for (int q = 0; q < 4; q++)
                    Puff(at, Q(q * 90) * dir * 3.621f + Vector3.up, 1.25f, Artery);
        }
        int count = lethal ? (large ? 90 : 44) : 7;
        if (reduced)
            count = count * 2 / 3;
        if (gore == 1)
            count = lethal ? 9 : 2;
        for (int j = 0; j < count; j++)
        {
            float a = Between(0, Mathf.PI * 2);
            var ray = V(Mathf.Cos(a), 0, Mathf.Sin(a));
            Vector3 speed = ray * Between(.76f, 5.58f) * Spread[k] + dir * (lethal ? 1.24f : -1.13f);
            speed.y = Between(-1.93f, 6.196f) * LiftSpeed[k];
            float radius = Between(.017f, .066f);
            if (j % 3 == 0)
                radius *= .47f;
            if (gore == 2 && lethal)
            {
                speed = Pattern(k, j, speed, dir);
                if (k == 5 && j % 2 == 1)
                    radius *= 1.19f;
                if (j % 5 == 0)
                    radius *= .44f;
            }
            var ink = gore == 1 ? FruitColors[k] : Fluid(k);
            ref var f = ref spray[sprayIndex++ % (eco ? 240 : spray.Length)];
            f = new Fleck { p = at + ray * .131f * power, v = speed * Mathf.Sqrt(power), radius = radius * power,
                            ttl = 1.52f, tint = ink };
        }
        if (!lethal || gore != 2)
            return;
        SplashBack(k, Mathf.Clamp01((4.08f - distance) * .452f) * power);
        Stain(at + dir * .096f, Q(Between(-36, 36)) * dir, Color.Lerp(Juice[k], Dark, .27f), power * Pools[k],
              true);
        int debris = large ? 18 : reduced ? 6 : 11;
        for (int j = 0; j < debris; j++)
        {
            var ray = Q(j * 137.5f + Between(-21, 21)) * Vector3.right;
            var speed = ray * Between(1.2f, 4.28f) * Spread[k] + dir * .83f;
            speed.y = Between(1.51f, 5.31f) * LiftSpeed[k];
            string part = j == 0 || j == 9 && large ? (m.wild != 0 ? wildParts[m.wild] : remnants[k])
                          : j % 4 == 1              ? rinds[k]
                          : j % 4 == 2              ? "pit"
                                                    : "pulp";
            if (k == 4 && j % 3 == 0 && j != 0)
                part = "pit";
            if (k == 5 && j % 2 == 0 && j != 0)
                part = rinds[k];
            if (j == 0)
            {
                speed = Vector3.Cross(Vector3.up, dir) * Between(2.33f, 3.44f) * (swing == 1 ? 1 : -1);
                speed.y = 3.61f;
            }
            chunks[chunkIndex++ % (eco ? 36 : chunks.Length)] =
                new Fleck { p = at + ray * .12f * power,
                            v = speed * Mathf.Sqrt(power),
                            model = part,
                            tint = Color.white,
                            radius = power * Between(.57f, 1.21f),
                            spin = Between(313, 667) * (j % 2 == 0 ? 1 : -1),
                            angle = Between(0, 360),
                            ttl = j == 0 ? 3.62f : Between(1.428f, 2.923f) };
        }
    }
    void Quad(Vector3 p, Vector3 w, Vector3 h, Color32 ink, float mode, float phase)
    {
        int n = quadPos.Count;
        quadPos.Add(p - w - h);
        quadPos.Add(p - w + h);
        quadPos.Add(p + w + h);
        quadPos.Add(p + w - h);
        quadUV.Add(new Vector4(-1, -1, mode, phase));
        quadUV.Add(new Vector4(-1, 1, mode, phase));
        quadUV.Add(new Vector4(1, 1, mode, phase));
        quadUV.Add(new Vector4(1, -1, mode, phase));
        for (int j = 0; j < 4; j++)
            quadInk.Add(ink);
        quadTris.Add(n);
        quadTris.Add(n + 1);
        quadTris.Add(n + 2);
        quadTris.Add(n);
        quadTris.Add(n + 2);
        quadTris.Add(n + 3);
    }
    void RenderPulp(float dt)
    {
        if (gore == 0 || page == Page.Title || page == Page.Guide)
            return;
        dt = Mathf.Min(dt, .0833f);
        quadPos.Clear();
        quadTris.Clear();
        quadUV.Clear();
        quadInk.Clear();
        Vector3 cam = transform.position, normal = transform.forward;
        PressSpray(dt);
        DrawStains(pools, cam, dt);
        DrawStains(drops, cam, dt);
        void Fly(Fleck[] particles, bool solid)
        {
            for (int j = 0; j < particles.Length; j++)
            {
                ref Fleck f = ref particles[j];
                if (f.ttl <= 0)
                    continue;
                f.ttl -= dt;
                f.age += dt;
                if (f.bounces < 2)
                {
                    f.p += f.v * dt;
                    f.v.y -= 16.9f * dt;
                    if (f.p.z > 23.68f || Mathf.Abs(f.p.x) > 29.68f || f.p.z < -23.68f)
                    {
                        f.ttl = 0;
                        continue;
                    }
                    float floorY = solid ? f.radius * (f.model == "pit" ? .036f : .111f) : .026f;
                    if (f.p.y < floorY)
                    {
                        f.p.y = floorY;
                        if (!solid)
                        {
                            if (f.radius > .034f)
                                Stain(f.p, f.v, f.tint, f.radius);
                            f.ttl = 0;
                            continue;
                        }
                        if (f.bounces == 0 && f.model != "pit")
                            Stain(f.p, f.v, Dark, .111f * f.radius);
                        f.bounces++;
                        f.v = Vector3.Scale(f.v, V(.51f, -.364f, .51f));
                        f.spin *= -.531f;
                    }
                    f.angle += dt * f.spin;
                }
                var to = f.p - cam;
                if (to.sqrMagnitude < .152f || Vector3.Dot(to, normal) <= 0)
                    continue;
                if (solid)
                {
                    float size = f.radius * Mathf.Clamp01(f.ttl * 2.84f);
                    if (f.bounces > 0 && !eco)
                        Shadow(f.p, size * .452f, size * .31f, .38f);
                    Draw(f.model, f.p, Q(f.angle, f.angle * .816f, f.angle * .427f), U(size));
                }
                else
                {
                    var vertical = f.v - normal * Vector3.Dot(f.v, normal);
                    float stretch = Mathf.Clamp(vertical.magnitude * (.297f + .056f * (j % 4)), 1, 4.11f);
                    Vector3 up = vertical.sqrMagnitude < .001f ? transform.up : vertical.normalized;
                    float size = f.radius * Mathf.Clamp01(to.magnitude * 1.25f - .392f);
                    if (f.radius > .042f && f.age < .342f && gore == 2)
                    {
                        // A tail trails the leading bead along its parabolic path.
                        float t = Mathf.Min(f.age * .923f, .069f + .023f * (j % 4));
                        Vector3 delta = f.v * t + Vector3.up * (8.45f * t * t);
                        var side = Vector3.Cross(up, normal) * size * Mathf.Clamp01(2.172f - 6.32f * f.age);
                        Quad(f.p - delta * .5f, side, delta * .5f, f.tint, 3, j * .127f);
                    }
                    Quad(f.p, Vector3.Cross(up, normal) * size, up * size * stretch, f.tint, 0, 0);
                }
            }
        }
        Aerosol(dt);
        Fly(chunks, true);
        Fly(spray, false);
        DrawGlass(dt);
        leftStain = Mathf.Max(0, leftStain - dt * .122f);
        rightStain = Mathf.Max(0, rightStain - dt * .122f);
        if (quadPos.Count == 0)
            return;
        splashes.Clear();
        splashes.SetVertices(quadPos);
        splashes.SetUVs(0, quadUV);
        splashes.SetColors(quadInk);
        splashes.SetTriangles(quadTris, 0, false);
        splashes.bounds = new Bounds(Vector3.zero, V(70, 50, 70));
        Graphics.DrawMesh(splashes, Matrix4x4.identity, liquid, 0, eye, 0, null, ShadowCastingMode.Off, false,
                          null, LightProbeUsage.Off);
    }
}
}
