using SiraUtil.Affinity;

namespace QoL.Patches;

internal class SetLightIntensities : IAffinity
{
    private readonly Settings _settings;

    internal SetLightIntensities(Settings settings)
    {
        _settings = settings;
    }

    [AffinityPatch(typeof(LightWithIdMonoBehaviour), "OnEnable")]
    [AffinityPrefix]
    public void LightWithIdMonoBehaviour_OnEnable(LightWithIdMonoBehaviour __instance)
    {
        if (__instance is not SpriteLightWithId spriteLight || __instance.name != "GuitarDot")
        {
            return;
        }

        float intensity = _settings.guitarLightingIntensity;

        if (intensity <= 0)
        {
            __instance.gameObject.SetActive(false);
            return;
        }

        spriteLight._intensity = intensity;
    }

    [AffinityPatch(typeof(TubeBloomPrePassLight), "OnEnable")]
    [AffinityPrefix]
    public void TubeBloomPrePassLight_OnEnable(TubeBloomPrePassLight __instance)
    {
        if (__instance.name == "GuitarFret")
        {
            SetValues(__instance, 2f, 1);
        }

        if (__instance.transform.parent != null && __instance.transform.parent.name == "GuitarStringLaser")
        {
            SetValues(__instance, 0.1f, 1);
        }
    }

    private void SetValues(TubeBloomPrePassLight light, float bloomFogIntensityMultiplier, float colorAlphaMultiplier)
    {
        float intensity = _settings.guitarLightingIntensity;

        if (intensity <= 0)
        {
            light.gameObject.SetActive(false);
            return;
        }

        light.bloomFogIntensityMultiplier = bloomFogIntensityMultiplier * intensity;
        light._colorAlphaMultiplier = colorAlphaMultiplier * intensity;
        light.MarkDirty();
    }
}
