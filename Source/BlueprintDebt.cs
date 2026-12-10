using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace ResourceReadoutPlus;

/// <summary>Materials still needed by placed blueprints and frames, as Blueprint Material Debt counts them for the current map. Inert without that mod.</summary>
[StaticConstructorOnStartup]
public static class BlueprintDebt
{
    private static readonly Dictionary<ThingDef, int>? Needed;
    private static readonly Func<bool>? Subtracting;

    static BlueprintDebt()
    {
        if (!ModsConfig.IsActive("Mlie.BlueprintMaterialDebt"))
        {
            return;
        }

        Type? counter = AccessTools.TypeByName("BlueprintMaterialDebt.ResourceCounter_UpdateResourceCounts");
        Type? main = AccessTools.TypeByName("BlueprintMaterialDebt.BlueprintMaterialDebt");
        FieldInfo? amounts = counter == null ? null : AccessTools.Field(counter, "neededAmounts");
        FieldInfo? toggle = main == null ? null : AccessTools.Field(main, "SubtractResources");
        if (amounts == null || !amounts.IsStatic || amounts.GetValue(null) is not Dictionary<ThingDef, int> needed || toggle == null || !toggle.IsStatic || toggle.FieldType != typeof(bool))
        {
            Log.Warning("[Resource Readout+] Blueprint Material Debt found, but its counts have changed. Rows show stored amounts only.");
            return;
        }

        Needed = needed;
        Subtracting = Expression.Lambda<Func<bool>>(Expression.Field(null, toggle)).Compile();
    }

    // Blueprint Material Debt's own on/off button.
    public static bool Enabled => Subtracting != null && Subtracting();

    public static int Of(Map map, ThingDef def)
    {
        return Enabled && map == Find.CurrentMap && Needed!.TryGetValue(def, out int needed) && needed > 0 ? needed : 0;
    }
}
