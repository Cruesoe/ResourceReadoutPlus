using System.Collections.Generic;
using Verse;

namespace ResourceReadoutPlus;

/// <summary>The series kept for one resource on one map.</summary>
public sealed class TrendRecord : IExposable
{
    public string id = "";
    public List<TrendSeries> series = new List<TrendSeries>();

    public TrendSeries? Series(string name)
    {
        for (int i = 0; i < series.Count; i++)
        {
            if (series[i].name == name)
            {
                return series[i];
            }
        }

        return null;
    }

    public void ExposeData()
    {
        string? read = id;
        Scribe_Values.Look(ref read, "id");
        id = read ?? "";
        Scribe_Collections.Look(ref series, "series", LookMode.Deep);
        series ??= new List<TrendSeries>();
    }
}
