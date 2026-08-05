using HarmonyLib;

namespace RockMixtapeTweaker.Patches;

[HarmonyPatch]
internal class TransitionTime
{
    [HarmonyPatch(typeof(FadeInOutController), nameof(FadeInOutController.Fade))]
    public static void Prefix(ref float duration, ref float startDelay)
    {
        startDelay = 0;
        duration /= 3;
    }
}
