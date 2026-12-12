using UnityEngine;

namespace Fizzlift
{
public partial class Flight
{
    // Four tileable scales of surface wear. Generate once so all targets use the same
    // material maps, with hardware mipmaps for far panels and the floor seen at grazing angles.
    Texture2D WearMap()
    {
        const int N = 256;
        var map = new Texture2D(N, N, TextureFormat.RGBA32, true, true);
        map.wrapMode = TextureWrapMode.Repeat;
        map.filterMode = FilterMode.Trilinear;
        map.anisoLevel = 4;
        var rng = new System.Random(9342);
        var values = new float[N * N];
        for (int i = 0; i < values.Length; i++)
            values[i] = (float)rng.NextDouble();
        float Sample(int x, int y, int scale)
        {
            int w = N / scale;
            int ix = x / scale, iy = y / scale;
            float tx = Mathf.SmoothStep(0, 1, (x % scale) / (float)scale),
                  ty = Mathf.SmoothStep(0, 1, (y % scale) / (float)scale);
            int low = iy * N, high = (iy + 1) % w * N;
            return Mathf.Lerp(Mathf.Lerp(values[low + ix], values[low + (ix + 1) % w], tx),
                              Mathf.Lerp(values[high + ix], values[high + (ix + 1) % w], tx), ty);
        }
        var pixels = new Color32[N * N];
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                int i = x + N * y;
                float mottling = Sample(x, y, 32) * .43f + Sample(x, y, 16) * .24f + Sample(x, y, 8) * .15f +
                                 Sample(x, y, 4) * .11f + Sample(x, y, 2) * .07f;
                float streak = Sample(x, y / 8, 4) * .44f + Sample(x, y, 8) * .38f + values[i] * .18f;
                pixels[i] = new Color(mottling, values[i], streak, Sample(x, y, 4));
            }
        map.SetPixels32(pixels);
        map.Apply(true, true);
        return map;
    }
}
}
