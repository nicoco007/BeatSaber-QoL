using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using BeatSaber.Init;
using HarmonyLib;

namespace RockMixtapeTweaker.Patches;

[HarmonyPatch(typeof(BeatSaberInit), "PreInitializeAsync")]
internal class AlwaysUseAsymmetricStereoBloomOffsets
{
    private static readonly FieldInfo kAsymmetricStereoBloomOffsetsOption = AccessTools.DeclaredField(typeof(InitArguments), nameof(InitArguments.kAsymmetricStereoBloomOffsetsOption));

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        return new CodeMatcher(instructions)
            .MatchForward(false, new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Ldflda), new CodeMatch(OpCodes.Ldsfld, kAsymmetricStereoBloomOffsetsOption), new CodeMatch(OpCodes.Call))
            .SetOpcodeAndAdvance(OpCodes.Ldc_I4_1)
            .RemoveInstructions(3)
            .Instructions();
    }
}
