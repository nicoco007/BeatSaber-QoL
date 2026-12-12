using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

namespace QoL.Patches;

/// <summary>
/// My brain is weird and doesn't like the skull opening up in the Rock Mixtape 2 environment.
/// </summary>
[HarmonyPatch(typeof(FloatFxGroupEffectManager), nameof(FloatFxGroupEffectManager.Start))]
internal class PreventSkullOpening
{
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator generator)
    {
        return new CodeMatcher(instructions, generator)
            .MatchForward(false, new CodeMatch(OpCodes.Ldloc_2), new CodeMatch(OpCodes.Ldc_I4_1), new CodeMatch(OpCodes.Add), new CodeMatch(OpCodes.Stloc_2)) // the increment for the inner loop
            .ThrowIfInvalid("Failed to match inner loop increment")
            .CreateLabel(out Label loopLabel)
            .MatchBack(false, new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Ldfld), new CodeMatch(OpCodes.Ldarg_0), new CodeMatch(OpCodes.Ldfld)) // right at the beginning of the 2nd loop
            .ThrowIfInvalid("Failed to match beginning of loop")
            .SetOpcodeAndAdvance(OpCodes.Ldloc_1) // first instruction is the target of the loop start label
            .InsertAndAdvance(
                new CodeInstruction(OpCodes.Ldloc_2),
                new CodeInstruction(OpCodes.Call, AccessTools.DeclaredMethod(typeof(PreventSkullOpening), nameof(FilterGroupTargets))),
                new CodeInstruction(OpCodes.Brfalse, loopLabel),
                new CodeInstruction(OpCodes.Ldarg_0))
            .Instructions();
    }

    private static bool FilterGroupTargets(FloatFxGroup i, int j)
    {
        FloatFxGroupEffectTarget target = i.targets[j];
        return target.name is not "Left" and not "Right" || target.transform.parent.parent.name is not "SkullWrapper";
    }
}
