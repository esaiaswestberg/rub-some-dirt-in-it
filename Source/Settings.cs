using Verse;

namespace RubSomeDirtInIt;

public class Settings : ModSettings
{
    public const float Default = 1f;
    public const float Min = 0f;
    public const float Max = 5f;
    public const float Step = 0.05f;

    public float positive = Default;
    public float negative = Default;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref positive, "positiveMultiplier", Default);
        Scribe_Values.Look(ref negative, "negativeMultiplier", Default);
    }

    public void Reset()
    {
        positive = Default;
        negative = Default;
    }
}
