using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace Fizzlift
{
public partial class Flight
{
    // The first sixteen positions in the sheet are in workshop order.
    enum Sign
    {
        Glove,
        ChainHit,
        Vortex,
        Flask,
        Rollers,
        Taps,
        Skate,
        Bee,
        Freight,
        Line,
        Watch,
        Hopper,
        Spring,
        Toss,
        Cart,
        Popper,
        Play,
        Book,
        Adjust,
        Exit,
        Route,
        Case,
        Target,
        Crown,
        Coin,
        Bottle,
        Bolt,
        Bag,
        Lock,
        Done,
        Next,
        Prev,
        Day,
        Moon,
        Star,
        Kill,
        Link,
        Back,
        Jump,
        Pause,
        Factory,
        List,
        Cup,
        Load,
        Home,
        Log,
        Turn,
        Flash
    }
    Texture2D marks;
    static readonly Color Frost = C("F5F1DF"), Steel = C("86A7A4"), Dusk = C("1B3338"), Rule = C("CACABF"),
                          Cool = C("A2DACC"), LineColor = C("365156"), Deep = C("09161B"), Warm = C("FFCE75");
    void Icon(Sign id, float x, float y, float side, Color col)
    {
        if (Event.current.type != EventType.Repaint)
            return;
        int k = (int)id;
        Color before = GUI.color;
        GUI.color = col;
        GUI.DrawTextureWithTexCoords(new Rect(x, y, side, side), marks,
                                     new Rect(k % 8 * .125f, 1 - (k / 8 + 1) * .125f, .125f, .125f));
        GUI.color = before;
    }
    void Corners(float x, float y, float w, float h, float d, Color c)
    {
        for (int s = 0; s < 4; s++)
        {
            bool left = (s & 1) == 0, up = s < 2;
            RectFill(x + (left ? 0 : w - d), y + (up ? 0 : h - 2), d, 2, c);
            RectFill(x + (left ? 0 : w - 2), y + (up ? 0 : h - d), 2, d, c);
        }
    }
    void Slashes(float x, float y, int count, Color c, float h = 14)
    {
        var old = GUI.matrix;
        GUI.matrix = old * Matrix4x4.Translate(V(x, y, 0)) * Matrix4x4.Rotate(Q(0, 0, 26)) *
                     Matrix4x4.Translate(V(-x, -y, 0));
        for (int i = 0; i < count; i++)
            RectFill(x + i * 9, y - i * 4.39f, 5, h, c);
        GUI.matrix = old;
    }
    void Wings(float x, float y, float size, Color color)
    {
        Icon(Sign.Bottle, x - size * .5f, y - size * .5f, size, color);
        for (int j = 0; j < 3; j++)
        {
            float w = size * (.843f - j * .203f);
            for (int i = -1; i <= 1; i += 2)
                RectFill(x + (i > 0 ? size * .319f : -size * .319f - w), y + size * (j * .177f - .23f), w,
                         size * .097f, color);
        }
    }
    void Rail(float x, float y, float w, int active, int count, Color color, Color track, float h = 5)
    {
        if (count < 1)
            return;
        float step = (w + 3) / count;
        for (int i = 0; i < count; i++)
            RectFill(x + i * step, y, step - 3, h, i < active ? color : track, 1);
    }
    // The stills use the live Blender meshes, rendered once per species as needed.
    readonly RenderTexture[] portraits = new RenderTexture[6];
    Material portraitInk;
    readonly List<Vector3> silhouette = new List<Vector3>();
    RenderTexture Portrait(int k)
    {
        var target = portraits[k];
        if (target && target.IsCreated())
            return target;
        if (!portraitInk)
            portraitInk = new Material(Resources.Load<Shader>("Portrait"));
        if (!target)
        {
            int n = Application.isMobilePlatform ? 256 : 384;
            target = portraits[k] = new RenderTexture(n, n, 16, RenderTextureFormat.ARGB32) {
                name = "Guide " + Run.Fruit[k], useMipMap = true, autoGenerateMips = true
            };
        }
        target.Create();
        // Fit the projected outline, including off-centre claws and tilted antennae.
        var rot = Q(-17, 9);
        meshes[mobNames[k]].GetVertices(silhouette);
        var bounds = new Bounds(rot * silhouette[0], Vector3.zero);
        foreach (var p in silhouette)
            bounds.Encapsulate(rot * p);
        float fit = 1.88f / Mathf.Max(bounds.size.x, bounds.size.y);
        var pose = Matrix4x4.TRS(-bounds.center * fit, rot, U(fit));
        using (var cmd = new CommandBuffer { name = "Field guide portrait" })
        {
            cmd.SetRenderTarget(target);
            cmd.ClearRenderTarget(true, true, Color.clear);
            cmd.DrawMesh(meshes[mobNames[k]], pose, portraitInk);
            Graphics.ExecuteCommandBuffer(cmd);
        }
        return target;
    }
    void PrintFruit(int k, float x, float y, float size)
    {
        if (Event.current.type != EventType.Repaint)
            return;
        GUI.DrawTexture(new Rect(x, y, size, size), Portrait(k));
    }
    void ClearPortraits()
    {
        foreach (var p in portraits)
            if (p)
            {
                p.Release();
                Destroy(p);
            }
        if (portraitInk)
            Destroy(portraitInk);
    }
    void PaintButton(float x, float y, float w, float h, Color color, bool hover, bool down, bool enabled)
    {
        bool dark = color == Mid || color == Blue || color == Dusk || color == Ink;
        var face = hover ? Color.Lerp(color, White, dark ? .11f : .18f) : color;
        var shadow = dark ? Deep : Color.Lerp(color, Ink, .23f);
        if (enabled && !down)
            RectFill(x, y + 3, w, h, shadow, 5);
        RectFill(x, y, w, h, face, 5);
        if (dark)
            RectFill(x + 5, y, w - 10, 1, new Color(1, 1, 1, .155f));
        if (hover)
            Corners(x + 2, y + 2, w - 4, h - 4, 9, dark ? Mint : Ink);
    }
    bool ActionButton(Sign icon, string label, float x, float y, float w, float h, Color color, int size = 23,
                      bool next = false)
    {
        Rect box = new Rect(x, y, w, h);
        bool hover = !Mobile && box.Contains(Event.current.mousePosition);
        bool down = hover && Input.GetMouseButton(0);
        y += down ? 3 : hover ? -2 : 0;
        PaintButton(x, y, w, h, color, hover, down, true);
        bool dark = color == Mid || color == Blue || color == Dusk || color == Ink || color == Poppy;
        var fg = dark ? Paper : Ink;
        float s = Mathf.Min(size + 3, h * .55f);
        Icon(icon, x + 15, y + (h - s) * .5f, s, dark && color != Poppy ? Cool : fg);
        Txt(label, x + s + 26, y - 1, w - s - (next ? 66 : 32), h, size, fg, L);
        if (next)
            Icon(Sign.Next, x + w - 39 + (hover ? 4 : 0), y + h * .5f - 12, 24, fg);
        return GUI.Button(box, GUIContent.none, GUIStyle.none);
    }
}
}
