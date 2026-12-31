using System.Collections.Generic;
using ResourceReadoutPlus.Ui;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

public class ResourceHistoryPopup : Popup
{
    private static readonly List<int> None = new List<int>();

    private readonly ThingDef def;
    private readonly string title;
    private readonly string label;
    private readonly string emptyCounts;
    private readonly string emptyPrices;

    // The series shown; window lifetime, looked up again when the map, the samples or what trends follow change.
    private TrendSeries? series;
    private Map? seriesMap;
    private int seriesFor = -1;
    private bool seriesPrices;

    public ResourceHistoryPopup(ThingDef def)
    {
        this.def = def;
        title = "RRP_HistoryTitle".Translate(def.LabelCap);
        label = def.LabelCap;
        emptyCounts = "RRP_HistoryEmpty".Translate();
        emptyPrices = "RRP_HistoryEmptyPrices".Translate();
    }

    public override string Title => title;

    public override Texture? Icon => def.uiIcon;

    public override Vector2 Size => new Vector2(520f, 300f);

    public override string Part => "Resource Readout+ history";

    public override bool AbsorbInput => false;

    public override void Draw(Rect body)
    {
        Map? map = Find.CurrentMap;
        bool prices = ReadoutMod.Settings.FollowPrices;
        if (map != seriesMap || seriesFor != ResourceTrends.Version || seriesPrices != prices)
        {
            seriesMap = map;
            seriesFor = ResourceTrends.Version;
            seriesPrices = prices;
            series = map == null ? null : ResourceTrends.Current?.SeriesFor(map, def, prices);
        }

        Look.TrendChart(body, label, def.uiIcon, series?.ticks ?? None, series?.values ?? None, prices ? emptyPrices : emptyCounts, prices);
    }
}
