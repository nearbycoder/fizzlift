using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Fizzlift
{
public partial class Flight : MonoBehaviour
{
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
    static Vector3 U(float n) => Vector3.one * n;
    static Quaternion Q(float yaw = 0, float pitch = 0, float roll = 0) => Quaternion.Euler(pitch, yaw, roll);
    static Color C(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
    static readonly Color[] FruitColors = { C("FF702F"), C("8BDD3A"), C("51ACFF"),
                                            C("BA78F6"), C("FF5884"), C("FFCB37") };
    static readonly string[] Trees = { "palm", "limeTree", "shard", "cap", "cactus", "solar" };
    static readonly string[] Sky = { "29B1F5", "12C6CD", "528DEC", "8363C0", "FF8094", "429EDD" };
    static readonly string[] Fog = { "FFF2CB", "FFFACA", "FFEBD9", "FFCFAF", "FFE984", "FFF2B3" };
    static readonly string[] Deck = { "F7BB79", "FFCF8D", "EAB08C", "ED987B", "FFBF80", "FFCF75" };
    Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
    Material candy, sky, floor, pool;
    MaterialPropertyBlock block;
    Camera eye;
    class Effect
    {
        public string name;
        public Vector3 start, speed, goal;
        public float t, duration, scale, spin;
        public int type;
    }
    readonly List<Effect> effects = new List<Effect>();
    readonly Vector3[] positions = new Vector3[Run.Max];
    readonly float[] sizes = new float[Run.Max];
    readonly string[] mobNames = new string[6], dropNames = new string[6];
    float anim, recoil, shake, whiteHit, sale, blast, bob;
    int saleKind, lastBlend;
    static readonly Vector3 inlet = new Vector3(0, 1.32f, 4.1f);
    void LoadArt()
    {
        eye = gameObject.AddComponent<Camera>();
        eye.nearClipPlane = .045f;
        eye.farClipPlane = 180;
        eye.clearFlags = CameraClearFlags.SolidColor;
        eye.backgroundColor = C("EBFFFA");
        var shader = Resources.Load<Shader>("Sherbet");
        candy = new Material(shader);
        sky = new Material(shader);
        sky.SetFloat("_Mode", 1);
        floor = new Material(shader);
        floor.SetFloat("_Mode", 2);
        pool = new Material(Resources.Load<Shader>("Pool"));
        block = new MaterialPropertyBlock();
        using (var br = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Fizz").bytes)))
        {
            while (br.BaseStream.Position < br.BaseStream.Length)
            {
                string key = br.ReadString();
                int n = br.ReadInt32(), num = br.ReadInt32();
                var vs = new Vector3[n];
                var ns = new Vector3[n];
                var cs = new Color32[n];
                for (int i = 0; i < n; i++)
                {
                    vs[i] = V(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                    ns[i] = V(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
                    cs[i] = new Color32(br.ReadByte(), br.ReadByte(), br.ReadByte(), 255);
                }
                var ix = new int[num];
                for (int i = 0; i < num; i++)
                    ix[i] = br.ReadInt32();
                var m = new Mesh { name = key, vertices = vs, normals = ns, colors32 = cs, triangles = ix };
                m.RecalculateBounds();
                meshes[key] = m;
            }
        }
        // Draw the sky sphere from the inside.
        var dome = meshes["sky"];
        var ts = dome.triangles;
        Array.Reverse(ts);
        dome.triangles = ts;
        var plane =
            new Mesh { vertices = new[] { V(-.5f, 0, -.5f), V(-.5f, 0, .5f), V(.5f, 0, .5f), V(.5f, 0, -.5f) },
                       triangles = new[] { 0, 1, 2, 0, 2, 3 } };
        meshes["plane"] = plane;
        for (int k = 0; k < 6; k++)
        {
            mobNames[k] = "mob" + k;
            dropNames[k] = "core" + k;
        }
        BuildRail();
    }
    void BuildRail()
    {
        // Batch the painted rail, light bulbs and stripe panels into one mesh.
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var c = new List<Color32>();
        var t = new List<int>();
        var box = meshes["box"];
        var vs = box.vertices;
        var ns = box.normals;
        var ts = box.triangles;
        void Piece(float yaw, float d, float y, float w, float h, float depth, string color, float lean = 0)
        {
            var rot = Q(yaw);
            var pos = rot * V(0, y, d);
            var rgb = C(color);
            rot *= Q(0, 0, lean);
            foreach (int i in ts)
                t.Add(i + v.Count);
            for (int j = 0; j < vs.Length; j++)
            {
                v.Add(pos + rot * Vector3.Scale(vs[j], V(w, h, depth)));
                n.Add(rot * ns[j]);
                c.Add(rgb);
            }
        }
        for (int i = 0; i < 48; i++)
        {
            float a = i * 7.5f;
            Piece(a, 13.11f, .177f, 1.76f, .354f, .44f, i % 2 == 0 ? "FFF1CE" : "FA5244");
            Piece(a, 13.11f, .865f, 1.77f, .112f, .158f, "FFB536");
            Piece(a, 13.11f, .59f, 1.77f, .055f, .077f, "455076");
            Piece(a + 3.75f, 13.1f, .56f, .164f, 1.126f, .19f, "107B91");
            Piece(a + 3.75f, 13.1f, 1.13f, .227f, .14f, .25f, "FFF7C6");
            if (i % 12 == 6)
            {
                Piece(a, 13.44f, 3.18f, .182f, 6.62f, .182f, "9E503D");
                Piece(a, 13.44f, 6.397f, .26f, .36f, .26f, "FFC535");
            }
            float phase = ((i + 6) % 12) / 12f;
            float y = 4.37f + 1.84f * Mathf.Pow(2 * phase - 1, 2);
            Piece(a, 13.46f, y, 1.88f, .048f, .065f, "6E4958", -18 * (phase * 2 - 1));
            Piece(a, 13.46f, y - .295f, .60f, .61f, .065f,
                  i % 3 == 0   ? "FC4B48"
                  : i % 3 == 1 ? "FFF4CC"
                               : "FFC032",
                  10);
        }
        meshes["rail"] = new Mesh { vertices = v.ToArray(), normals = n.ToArray(), colors32 = c.ToArray(),
                                    triangles = t.ToArray() };
    }
    void Draw(string model, Vector3 pos, Quaternion rot, Vector3 scale, Material mat = null, float flash = 0,
              Color? tint = null)
    {
        block.Clear();
        if (flash > 0)
            block.SetFloat("_Flash", flash);
        if (tint.HasValue)
            block.SetColor("_Tint", tint.Value);
        Graphics.DrawMesh(meshes[model], Matrix4x4.TRS(pos, rot, scale), mat ?? candy, 0, eye, 0, block,
                          ShadowCastingMode.Off, false, null, LightProbeUsage.Off);
    }
    void Shadow(Vector3 pos, float w, float d, float alpha = .33f)
    {
        Draw("plane", V(pos.x, .021f, pos.z), Quaternion.identity, V(w, 1, d), pool, 0,
             new Color(.267f, .106f, .225f, alpha));
    }
    void Prop(string key, Vector3 pos, float yaw = 0, float scale = 1) => Draw(key, pos, Q(yaw), U(scale));
    void Scenery()
    {
        int k = r.stage;
        Shader.SetGlobalColor("_Sky", C(Sky[k]));
        Shader.SetGlobalColor("_Haze", C(Fog[k]));
        Shader.SetGlobalColor("_Deck", C(Deck[k]));
        Draw("sky", eye.transform.position, Q(), U(263), sky);
        Draw("pad", V(0, -.4f, 0), Q(), V(26.62f, .4f, 26.62f), floor);
        Prop("rail", Vector3.zero);
        for (int i = 0; i < 26; i++)
        {
            float a = i * 137.5f + anim * .48f;
            Prop("cloud", Q(a) * V(0, i % 3 == 0 ? -9 : 1 + (i * 7) % 16, 37 + i % 7 * 5), a,
                 1.1f + i % 4 * .47f);
        }
        for (int i = 0; i < 10; i++)
        {
            float a = i * 36 + 21 + k * 5;
            Prop("isle", Q(a) * V(0, -7 + (i * 3 + k * 3) % 12, 31 + (i * 17) % 23), a + 10 * i,
                 1 + (i % 4) * .24f);
        }
        for (int i = 0; i < 6; i++)
        {
            float a = 60 * i - 27 + anim * 1.2f + k * 8;
            Prop("balloon", Q(a) * V(0, 8 + Mathf.Sin(anim * .87f + i) * 1.2f + (i * 7) % 5, 23 + (i % 3) * 5), a,
                 .83f + i % 2 * .43f);
        }
        for (int i = 0; i < 9; i++)
        {
            float a = 40 * i - 36;
            if (i == 1)
                continue;
            Vector3 center = Q(a) * V(0, -.42f, 15.63f);
            if (i % 4 == 2)
            {
                Prop("mill", center, a, 1.36f);
                Draw("fan", center + Q(a) * V(0, 5.54f, -1.92f), Q(a, 0, anim * 43), U(1.36f));
            }
            else
                Prop(Trees[k], center, k == 0 ? a + 50 * i : a, 1 + (i % 3) * .2f);
        }
        Shadow(V(2.7f, 0, 5.7f), 16, 6.7f, .48f);
        Shadow(V(0, 0, 5.7f), 7.9f, 6.6f, .45f);
        Prop("bottleworks", V(0, 0, 5.75f));
        for (int j = 0; j < 2; j++)
            Draw("roller", V(0, 1.16f + .603f * j, 3.89f), Q(0, anim * (j == 0 ? -235 : 235)), U(1));
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < 3; i++)
            {
                float t = (anim * .49f + i * .333f + j * .14f) % 1;
                Draw("cloud", V((j == 0 ? -1.85f : 1.85f) + t * .91f, 5.556f + t * 2.69f, 6.31f), Q(0),
                     U(.104f * Mathf.Sin(t * 3.14f)));
            }
        }
        for (int i = 0; i < r.rank[5]; i++)
        {
            Prop("soda" + i, V(2.82f + .695f * i, 1.29f, 5.315f), -25, .92f);
        }
        for (int i = 0; i < r.rank[7]; i++)
        {
            float angle = anim * 74 + i * 137;
            Prop("bee", Q(angle) * V(0, 2.7f + .3f * Mathf.Sin(anim * 2 + i), 3.64f + i), angle - 80);
        }
    }
    static Vector3 Place(Run.Mob m) => V(m.x * .01f, .79f, m.z * .01f);
    void Monsters(float dt)
    {
        var r = page == Page.Title ? display : this.r;
        for (int i = 0; i < Run.Max; i++)
        {
            var m = r.mobs[i];
            if (m.wait != 0)
            {
                sizes[i] = 0;
                continue;
            }
            float hop = Mathf.Abs(Mathf.Sin(anim * (4 + m.kind * .6f) + i * 92.61f));
            float h = m.Core ? .46f : m.boss ? 2.23f : m.ace ? 1.51f : m.rare ? 1.18f : 1;
            float y = m.Core ? .43f + .17f * hop : .678f * h + hop * (m.kind == 2 ? .69f : .31f);
            Vector3 target = V(m.x * .01f, y, m.z * .01f);
            if (sizes[i] == 0 || !r.Playing)
                positions[i] = target;
            else
                positions[i] = Vector3.Lerp(positions[i], target, 1 - Mathf.Exp(-dt * 24));
            sizes[i] = h;
            Vector3 pos = positions[i];
            Shadow(pos, 2.27f * h, 1.51f * h, .39f - .087f * hop);
            if (m.Core)
            {
                Prop(dropNames[m.kind], pos, anim * 153);
                Prop("star", pos + V(.18f, .36f, 0), anim * 94, .19f);
                if (m.rare || m.ace || m.boss)
                    Prop("halo", pos, 0, .89f);
                continue;
            }
            Vector3 face = pos - transform.position;
            float yaw = Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg;
            float squish = 1 + .05f * Mathf.Cos(anim * 10 + i) - (m.flash > 0 ? .108f : 0);
            var roll = Q(yaw, 0, Mathf.Sin(anim * 5 + i) * 6);
            Draw(mobNames[m.kind], pos, roll, V(h / squish, h * squish, h), null, m.flash > 0 ? .68f : 0);
            if (m.boss && r.guard > 0)
                for (int g = 0; g < 3; g++)
                    Draw("halo", pos + V(0, g - .7f, 0), Q(0, Mathf.Sin(anim * 5) * 19), U(4.33f));
            if (m.boss)
                Draw("crown", pos + V(0, h * 1.006f, 0), roll, U(h * 1.32f));
            if (m.rare || m.ace)
                Prop("halo", pos + V(0, h * 1.289f, 0), 0, h * (m.ace ? 1.46f : 1));
            if (m.ace || m.boss)
                for (int j = 0; j < 3; j++)
                    Prop("star", pos + Q(anim * 102 + j * 120) * V(0, h * .7f, h * 1.11f), anim * 90, .47f);
        }
    }
    void FX(string key, Vector3 p, Vector3 v, float time, float size, int type = 0)
    {
        if (effects.Count < 480)
            effects.Add(new Effect { name = key, start = p, speed = v, duration = time, scale = size,
                                     spin = Random.value * 360, type = type });
    }
    void Respond(int ev, int i, int k)
    {
        Vector3 at = i < Run.Max ? Place(r.mobs[i]) : Vector3.zero;
        switch (ev)
        {
        case Run.Hit:
            whiteHit = .118f;
            recoil = 1;
            FX("star", at + V(0, .34f, 0), Random.insideUnitSphere * 2, .186f, .52f);
            FX("bit5", at, Vector3.zero, .11f, .15f, 4);
            break;
        case Run.Kill:
            bool big = r.mobs[i].ace || r.mobs[i].boss;
            if (big)
            {
                Banner(r.mobs[i].boss ? "CROWN WON!" : "ACE DOWN   " + r.stamps + "/3");
                shake = .18f;
            }
            FX("splat" + k, V(at.x, .011f + Random.value * .009f, at.z), Vector3.zero, 7, big ? 2.9f : 1.48f, 1);
            for (int j = 0; j < (big ? 30 : 10); j++)
                FX(j % 4 == 0 ? "star" : "bit" + k, at, Random.insideUnitSphere * 5 + Vector3.up * 4,
                   .39f + Random.value * .39f, .123f + Random.value * .266f);
            break;
        case Run.Grab:
            FX(dropNames[r.mobs[i].kind], at, k < 0 ? inlet : transform.position, .27f, .8f, 2);
            break;
        case Run.Empty:
            for (int j = 0; j < Math.Min(8, i); j++)
                FX(dropNames[r.stage], transform.position + transform.forward * .74f - transform.up * .34f, inlet,
                   .37f + .037f * j, 1, 2);
            break;
        case Run.Sale:
            sale = .4f;
            saleKind = i;
            lastBlend = k;
            FX("soda" + i, V(2.43f, 1.287f, 5.69f), Vector3.zero, 2.03f, 1, 3);
            break;
        case Run.Surge:
            blast = .52f;
            shake = .117f;
            break;
        case Run.Boss:
            Banner(i == r.BossSlot ? Run.Kings[r.stage] + " HAS LANDED"
                                   : Run.Aces[r.AceKind].ToUpper() + " ACE INBOUND");
            break;
        case Run.Shield:
            Banner("SHIELD UP!");
            break;
        case Run.Bump:
            shake = .076f;
            break;
        }
    }
    void Particles(float dt)
    {
        for (int j = effects.Count - 1; j >= 0; j--)
        {
            var e = effects[j];
            e.t += dt;
            float t = e.t / e.duration;
            if (t >= 1)
            {
                effects[j] = effects[effects.Count - 1];
                effects.RemoveAt(effects.Count - 1);
                continue;
            }
            var p = e.start;
            float h = e.scale * (1 - t * t);
            switch (e.type)
            {
            case 0:
                p += e.speed * e.t - Vector3.up * (10 * e.t * e.t);
                break;
            case 1:
                h = e.scale * Mathf.Min(1, (1 - t) * 6);
                break;
            case 2:
                p = Vector3.Lerp(p, e.speed, t) + Vector3.up * (Mathf.Sin(t * Mathf.PI) * 1.42f);
                break;
            case 3:
                p.x += Mathf.Min(1, t * 1.49f) * 5.29f;
                if (t > .67f)
                    p.y = 3.49f + Mathf.Pow((t - .67f) * 3, 2) * 11;
                h = 1.228f;
                break;
            case 4:
                var start = transform.TransformPoint(V(.253f, -.123f, .899f));
                var d = p - start;
                Draw(e.name, (p + start) / 2, Quaternion.LookRotation(d), V(h, h, d.magnitude));
                continue;
            }
            Prop(e.name, p, e.type == 1 ? e.spin : anim * 126 + e.spin, h);
        }
        if (blast > 0)
            Prop("halo", V(r.x * .01f, .391f, r.z * .01f), 0, (.56f - blast) * 34);
    }
    void View(float dt)
    {
        anim += dt;
        shake = Mathf.Max(0, shake - dt);
        whiteHit -= dt;
        sale -= dt;
        blast -= dt;
        recoil = Mathf.Max(0, recoil - 7 * dt);
        bool title = page == Page.Title;
        eye.fieldOfView = title ? 57 : fov + (r.rush > 0 && motion ? 4 : 0);
        if (showcase != "")
        {
            ShowcaseArt();
            return;
        }
        if (title)
        {
            transform.position = V(-1.66f, 2.07f, -6.72f);
            transform.rotation = Q(-6 + Mathf.Sin(anim * .42f) * 1.61f, 6);
        }
        else
        {
            var target = V(r.x * .01f, 1.82f + (motion ? .035f * Mathf.Sin(bob) : 0), r.z * .01f);
            transform.position = Vector3.Lerp(transform.position, target, 1 - Mathf.Exp(-dt * 25));
            transform.rotation = Q(yaw, pitch + (motion ? shake * 8 * Mathf.Sin(anim * 170) : 0));
        }
        Scenery();
        Monsters(dt);
        Particles(dt);
        if (!title && page != Page.Finale)
        {
            var shift = V(.385f, -.309f, .519f) - V(0, 0, .049f) * recoil;
            if (motion)
                shift += V(.014f * Mathf.Sin(bob * .5f), .011f * Mathf.Cos(bob), 0);
            Draw("nozzle", transform.TransformPoint(shift), transform.rotation * Q(-16, -8 - recoil * 7, 4),
                 U(.56f), null, r.rush > 0 ? .126f : 0);
        }
    }
}
}
