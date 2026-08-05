using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace RockMixtapeTweaker.Patches;

/// <summary>
/// Patch <see cref="PerceivedLoudnessPerLevelModel.GetLoudnessCorrectionByLevelId"/> so it allows loudness correction up to 10 from the default 0.
/// </summary>
[HarmonyPatch(typeof(PerceivedLoudnessPerLevelModel), nameof(PerceivedLoudnessPerLevelModel.GetLoudnessCorrectionByLevelId))]
internal static class PerceivedLoudnessPerLevelModel_GetLoudnessCorrectionByLevelId
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        return new CodeMatcher(instructions)
            .MatchForward(
                false,
                new CodeMatch(OpCodes.Ldc_R4, 0f))
            .RemoveInstruction()
            .MatchForward(
                false,
                new CodeMatch(OpCodes.Call, AccessTools.DeclaredMethod(typeof(Mathf), nameof(Mathf.Min), [typeof(float), typeof(float)])))
            .RemoveInstruction()
            .Instructions();
    }
}
