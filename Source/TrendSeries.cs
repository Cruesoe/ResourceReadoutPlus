using System.Collections.Generic;
using Verse;

namespace ResourceReadoutPlus;

/// <summary>One series of samples, oldest first.</summary>
public sealed class TrendSeries : IExposable
{
    public string name = "";
    public List<int> ticks = new List<int>();
    public List<int> values = new List<int>();

    public int Count => ticks.Count;

    public int LastTick => ticks.Count > 0 ? ticks[ticks.Count - 1] : int.MinValue;

    public int Last => values.Count > 0 ? values[values.Count - 1] : 0;

    public void Add(int tick, int value)
    {
        ticks.Add(tick);
        values.Add(value);
    }

    public void Trim(int most)
    {
        int extra = Count - most;
        if (extra > 0)
        {
            ticks.RemoveRange(0, extra);
            values.RemoveRange(0, extra);
        }
    }

    public void ExposeData()
    {
        string? read = name;
        Scribe_Values.Look(ref read, "name");
        name = read ?? "";
        Scribe_Collections.Look(ref ticks, "ticks", LookMode.Value);
        Scribe_Collections.Look(ref values, "values", LookMode.Value);
        ticks ??= new List<int>();
        values ??= new List<int>();
    }
}
