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
    private readonly string empty;

    // The series shown; window lifetime, looked up again when the map or the samples change.
    private TrendSeries? series;
    private Map? seriesMap;
    private int seriesFor = -1;

    public ResourceHistoryPopup(ThingDef def)
    {
        this.def = def;
        title = "RRP_HistoryTitle".Translate(def.LabelCap);
        label = def.LabelCap;
        empty = "RRP_HistoryEmpty".Translate();
    }

    public override string Title => title;

    public override Texture? Icon => def.uiIcon;

    public override Vector2 Size => new Vector2(520f, 300f);

    public override string Part => "Resource Readout+ history";

    public override bool AbsorbInput => false;

    public override void Draw(Rect body)
    {
        Map? map = Find.CurrentMap;
        if (map != seriesMap || seriesFor != ResourceTrends.Version)
        {
            seriesMap = map;
            seriesFor = ResourceTrends.Version;
            series = map == null ? null : ResourceTrends.Current?.SeriesFor(map, def);
        }

        Look.TrendChart(body, label, def.uiIcon, series?.ticks ?? None, series?.values ?? None, empty);
    }
}
