using HarmonyLib;
using UnityEngine;
using Verse;

namespace RubSomeDirtInIt;

public class RubSomeDirtInItMod : Mod
{
    public static Settings Settings { get; private set; } = new();

    public RubSomeDirtInItMod(ModContentPack content) : base(content)
    {
        Settings = GetSettings<Settings>();
        new Harmony("EsaiasWestberg.RubSomeDirtInIt").PatchAll();
    }

    public override string SettingsCategory() => "Rub Some Dirt In It";

    public override void DoSettingsWindowContents(Rect inRect)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);
        Settings.positive = MultiplierSlider(listing, "RSDII_PositiveMultiplier", Settings.positive);
        listing.Gap();
        Settings.negative = MultiplierSlider(listing, "RSDII_NegativeMultiplier", Settings.negative);
        listing.Gap();
        if (listing.ButtonText("RSDII_Reset".Translate()))
            Settings.Reset();
        listing.End();
    }

    private static float MultiplierSlider(Listing_Standard listing, string key, float value)
    {
        listing.Label(key.Translate(value.ToStringPercent()), -1f, (key + "Tip").Translate());
        float raw = listing.Slider(value, Settings.Min, Settings.Max);
        return Mathf.Round(raw / Settings.Step) * Settings.Step;
    }
}
