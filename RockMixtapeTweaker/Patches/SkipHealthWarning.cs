using BeatSaber.Destinations;
using HarmonyLib;

namespace RockMixtapeTweaker.Patches;

[HarmonyPatch]
internal class SkipHealthWarning
{
    [HarmonyPatch(typeof(BeatSaberInit), nameof(BeatSaberInit.EvaluateTargetDestination))]
    [HarmonyPriority(Priority.First)]
    public static void Postfix(ref Destination __result)
    {
        __result ??= new Destination(DestinationTarget.MainMenu);
    }
}
