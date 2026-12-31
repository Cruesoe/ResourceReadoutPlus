using RimWorld;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

/// <summary>Item prices in hundredths of silver. They only move with Vanilla Trading Expanded, which changes the base game's market value stat.</summary>
[StaticConstructorOnStartup]
public static class MarketPrices
{
    private const float Unit = 100f;
    private const float Most = 10000000f;

    public static readonly bool Active = ModsConfig.IsActive("VanillaExpanded.VanillaTradingExpanded");

    public static int Of(ThingDef def)
    {
        return Mathf.RoundToInt(Mathf.Clamp(def.BaseMarketValue, 0f, Most) * Unit);
    }

    public static string Format(int price)
    {
        return (price / Unit).ToStringMoney();
    }

    public static string FormatChange(int change)
    {
        return (change / Unit).ToStringMoneyOffset();
    }
}
