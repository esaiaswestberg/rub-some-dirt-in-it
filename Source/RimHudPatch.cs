using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RubSomeDirtInIt;

// RimHUD's mood tooltip reads each thought's own offset instead of the group offset,
// so it needs scaling separately. Skipped when RimHUD isn't loaded.
[HarmonyPatch]
public static class RimHudPatch
{
    private static MethodInfo? Target()
    {
        var type = AccessTools.TypeByName("RimHUD.Interface.Hud.Tooltips.MentalTooltip");
        return type == null ? null : AccessTools.DeclaredMethod(type, "Get");
    }

    public static bool Prepare() => Target() != null;

    public static MethodBase TargetMethod() => Target()!;

    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var original = AccessTools.Method(typeof(Thought), nameof(Thought.MoodOffset));
        var replaced = false;
        foreach (var instruction in instructions)
        {
            yield return instruction;
            if (!instruction.Calls(original))
                continue;
            yield return CodeInstruction.Call(typeof(MoodOffsetPatch), nameof(MoodOffsetPatch.Scale));
            replaced = true;
        }

        if (!replaced)
            Log.Warning("[Rub Some Dirt In It] RimHUD's mood tooltip has changed, so it will show unscaled values.");
    }
}
