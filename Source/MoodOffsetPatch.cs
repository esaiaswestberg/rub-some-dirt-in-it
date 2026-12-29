using HarmonyLib;
using RimWorld;

namespace RubSomeDirtInIt;

// Both the Needs tab and TotalMoodOffset read each thought group through this method,
// so the listed numbers and the pawn's actual mood always agree.
[HarmonyPatch(typeof(ThoughtHandler), nameof(ThoughtHandler.MoodOffsetOfGroup))]
public static class MoodOffsetPatch
{
    public static void Postfix(ref float __result) => __result = Scale(__result);

    public static float Scale(float offset)
    {
        if (offset > 0f)
            return offset * RubSomeDirtInItMod.Settings.positive;
        if (offset < 0f)
            return offset * RubSomeDirtInItMod.Settings.negative;
        return offset;
    }
}
