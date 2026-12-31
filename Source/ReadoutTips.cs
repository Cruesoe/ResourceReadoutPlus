using System.Text;
using RimWorld;
using Verse;

namespace ResourceReadoutPlus;

/// <summary>Built only when a tooltip shows.</summary>
public static class ReadoutTips
{
    private static readonly StringBuilder Text = new StringBuilder();

    public static string Body(Row row)
    {
        Map? map = Find.CurrentMap;
        Text.Clear();
        switch (row.kind)
        {
            case RowKind.Item:
                ItemBody(row, map);
                break;
            case RowKind.Family:
                Line("RRP_TipFamily".Translate(row.members?.Count ?? 0));
                Line("RRP_TipTotal".Translate(row.debt > 0 ? ReadoutData.Format(row.count) : row.countText));
                if (row.debt > 0)
                {
                    Line("RRP_TipBlueprintDebt".Translate(row.debt.ToStringCached()));
                }

                break;
            case RowKind.Group:
            case RowKind.Category:
                Line("RRP_TipTotal".Translate(row.countText));
                break;
        }

        if (row.minimum >= 0)
        {
            Line((row.low ? "RRP_TipBelowMinimum" : row.near ? "RRP_TipNearMinimum" : "RRP_TipMinimum").Translate(row.minimum.ToStringCached()));
        }

        if (row.marked && row.kind != RowKind.Item)
        {
            Line("RRP_TipNewInside".Translate());
        }

        Text.AppendLine();
        Text.Append(row.kind == RowKind.Item ? "RRP_TipItemHelp".Translate() : row.expandable ? "RRP_TipGroupHelp".Translate() : "RRP_TipMenuHelp".Translate());
        return Text.ToString();
    }

    private static void ItemBody(Row row, Map? map)
    {
        ThingDef def = row.def!;
        if (!def.description.NullOrEmpty())
        {
            Text.AppendLine(FirstParagraph(def.description.CapitalizeFirst()));
            Text.AppendLine();
        }

        bool all = ReadoutCounts.IsCountedAll(def);
        Line((all ? "RRP_TipOnMap" : "RRP_TipInStorage").Translate(row.count.ToStringCached()));
        if (map != null && !all)
        {
            int outside = ReadoutCounts.OutsideStorage(map, def);
            if (outside > 0)
            {
                Line("RRP_TipOutsideStorage".Translate(outside.ToStringCached()));
            }
        }

        if (row.debt > 0)
        {
            Line("RRP_TipBlueprintDebt".Translate(row.debt.ToStringCached()));
        }

        if (row.count > 0)
        {
            Line("RRP_TipValue".Translate((row.count * def.BaseMarketValue).ToStringMoney()));
        }

        if (row.hasChange)
        {
            string hours = ReadoutMod.Settings.trendHours.ToStringCached();
            Line(ReadoutMod.Settings.FollowPrices
                ? "RRP_TipPriceChange".Translate(MarketPrices.FormatChange(row.change), hours, MarketPrices.Format(MarketPrices.Of(def)))
                : "RRP_TipChange".Translate(row.change.ToStringWithSign(), hours));
        }

        if (ReadoutMod.Settings.runOutTip && row.ticksLeft >= 0)
        {
            Line("RRP_TipRunOut".Translate(ReadoutData.RunOutShort(row.ticksLeft)));
        }

        if (row.mark != ResourceDiscoveries.None)
        {
            Line((row.mark == ResourceDiscoveries.New ? "RRP_TipNew" : "RRP_TipBack").Translate());
        }
    }

    private static void Line(string text)
    {
        Text.AppendLine(text);
    }

    private static string FirstParagraph(string text)
    {
        int end = text.IndexOf("\n\n", System.StringComparison.Ordinal);
        return (end > 0 ? text.Substring(0, end) : text).Trim();
    }
}
