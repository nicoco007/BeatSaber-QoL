#if DEBUG
using HarmonyLib;

namespace RockMixtapeTweaker.Patches;

[HarmonyPatch(typeof(AudioManager), nameof(AudioManager.musicVolume), MethodType.Setter)]
internal static class AudioManager_musicVolume
{
    public static void Postfix(float value)
    {
        Plugin.log.Info("Music volume set to: " + value);
    }
}
#endif // DEBUG
