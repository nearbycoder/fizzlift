using UnityEngine;
using UnityEngine.Rendering;

namespace Fizzlift
{
public partial class Flight
{
    // A top-down height atlas projected along the direction of the skylight.
    // Rebuild only after a line extension or a lost graphics context.
    Material caster;
    RenderTexture heightAtlas;
    CommandBuffer exposure;
    int layoutKey = -1;
    void StartExposure(Run state)
    {
        int key = state.stage * 100 + state.Presses * 10 + state.Belt;
        if (key == layoutKey && heightAtlas != null && heightAtlas.IsCreated())
            return;
        layoutKey = key;
        if (!caster)
            caster = new Material(Resources.Load<Shader>("Cast"));
        if (heightAtlas == null)
        {
            int side = Mathf.Min(SystemInfo.maxTextureSize, Application.isMobilePlatform ? 1024 : 2048);
            heightAtlas =
                new RenderTexture(side, side, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            heightAtlas.filterMode = FilterMode.Point;
            heightAtlas.wrapMode = TextureWrapMode.Clamp;
        }
        if (!heightAtlas.IsCreated())
            heightAtlas.Create();
        exposure = new CommandBuffer { name = "Factory daylight" };
        exposure.SetRenderTarget(heightAtlas);
        exposure.ClearRenderTarget(false, true, Color.black);
    }
    void Expose(string key, Matrix4x4 model)
    {
        switch (key)
        {
        case "standard0":
        case "standard1":
        case "standard2":
        case "standard3":
        case "standard4":
        case "standard5":
        case "hall":
        case "bottleworks":
        case "hatch":
        case "chute":
        case "silo":
        case "duct":
        case "worklight":
        case "sidePipe":
        case "fern":
        case "relay":
        case "pressTrim":
        case "gantry":
            exposure.DrawMesh(meshes[key], model, caster);
            break;
        }
    }
    void FinishExposure()
    {
        if (exposure == null)
            return;
        Graphics.ExecuteCommandBuffer(exposure);
        exposure.Release();
        exposure = null;
        Shader.SetGlobalTexture("_CasterAtlas", heightAtlas);
        Shader.SetGlobalFloat("_ShadowStep", 1f / heightAtlas.width);
    }
    void OnDestroy()
    {
        ClearPortraits();
        foreach (var skin in skins)
            if (skin)
                Destroy(skin);
        if (liquid != null)
            Destroy(liquid);
        if (splashes != null)
            Destroy(splashes);
        if (heightAtlas != null)
            heightAtlas.Release();
        if (exposure != null)
            exposure.Release();
    }
}
}
