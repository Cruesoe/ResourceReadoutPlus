using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace ResourceReadoutPlus;

/// <summary>Hourly counts of every resource on each player home map, and prices with Vanilla Trading Expanded, saved with the game.</summary>
public class ResourceTrends : GameComponent
{
    private const string Counts = "count";
    private const string Prices = "price";

    private const int MostSamples = GenDate.HoursPerDay * 10;

    public static ResourceTrends? Current;

    // Bumped after each sample; the readout rebuilds its arrows.
    public static int Version;

    // Per sample: count-all totals of the map being sampled.
    private static readonly Dictionary<ThingDef, int> Tallied = new Dictionary<ThingDef, int>();

    private List<TrendRecord> records = new List<TrendRecord>();

    // Maps sampled so far, so a removed map's records can be dropped.
    private List<int> mapIds = new List<int>();

    // Set when sampling threw; no more samples this session.
    private bool failed;

    public ResourceTrends(Game game)
    {
        Current = this;
    }

    public static string Id(Map map, ThingDef def)
    {
        return map.uniqueID + "/" + def.defName;
    }

    public TrendSeries? SeriesFor(Map map, ThingDef def, bool prices)
    {
        return RecordOf(Id(map, def))?.Series(prices ? Prices : Counts);
    }

    private TrendRecord? RecordOf(string id)
    {
        for (int i = 0; i < records.Count; i++)
        {
            if (records[i].id == id)
            {
                return records[i];
            }
        }

        return null;
    }

    // Change from the sample at the start of the window to now, and the ticks between them; false without enough history.
    public bool Change(Map map, ThingDef def, bool prices, int current, int window, out int change, out int elapsed)
    {
        change = 0;
        elapsed = 0;
        TrendSeries? series = SeriesFor(map, def, prices);
        if (series == null || series.Count == 0)
        {
            return false;
        }

        int ticks = Find.TickManager.TicksGame;
        int start = ticks - window;
        if (series.ticks[0] > start + window / 2)
        {
            return false;
        }

        for (int i = 0; i < series.Count; i++)
        {
            if (series.ticks[i] >= start)
            {
                change = current - series.values[i];
                elapsed = ticks - series.ticks[i];
                return true;
            }
        }

        change = current - series.Last;
        elapsed = ticks - series.LastTick;
        return true;
    }

    // A new game initializes off the main thread, where the group icons can't load.
    public override void FinalizeInit()
    {
        LongEventHandler.ExecuteWhenFinished(SafeSample);
    }

    public override void GameComponentTick()
    {
        if (Find.TickManager.TicksGame % GenDate.TicksPerHour == 0)
        {
            SafeSample();
        }
    }

    private void SafeSample()
    {
        if (failed)
        {
            return;
        }

        try
        {
            Sample(Find.TickManager.TicksGame);
        }
        catch (Exception exception)
        {
            failed = true;
            Log.Warning("[Resource Readout+] Stopped recording trends for this session.\n" + exception);
        }
    }

    private void Sample(int now)
    {
        if (!ReadoutMod.Settings.trends)
        {
            return;
        }

        List<Map> maps = Find.Maps;
        HashSet<int> present = new HashSet<int>();
        for (int i = 0; i < maps.Count; i++)
        {
            Map map = maps[i];
            present.Add(map.uniqueID);
            if (!map.IsPlayerHome)
            {
                continue;
            }

            if (!mapIds.Contains(map.uniqueID))
            {
                mapIds.Add(map.uniqueID);
            }

            ReadoutCounts.Tally(map, Tallied);
            foreach (ThingDef def in map.resourceCounter.AllCountedAmounts.Keys)
            {
                int count = ReadoutCounts.CountFresh(map, def, Tallied);
                string id = Id(map, def);
                TrendRecord? record = RecordOf(id);
                if (count > 0 || record != null)
                {
                    Add(record, id, now, count, def);
                }
            }
        }

        for (int i = mapIds.Count - 1; i >= 0; i--)
        {
            if (present.Contains(mapIds[i]))
            {
                continue;
            }

            string prefix = mapIds[i] + "/";
            records.RemoveAll(record => record.id.StartsWith(prefix, StringComparison.Ordinal));
            mapIds.RemoveAt(i);
        }

        Version++;
    }

    private void Add(TrendRecord? record, string id, int tick, int count, ThingDef def)
    {
        if (record == null)
        {
            record = new TrendRecord { id = id };
            records.Add(record);
        }

        Add(record, Counts, tick, count);
        if (MarketPrices.Active)
        {
            Add(record, Prices, tick, MarketPrices.Of(def));
        }
        else
        {
            record.series.RemoveAll(series => series.name == Prices);
        }
    }

    private static void Add(TrendRecord record, string name, int tick, int value)
    {
        TrendSeries? series = record.Series(name);
        if (series == null)
        {
            series = new TrendSeries { name = name };
            record.series.Add(series);
        }

        if (tick > series.LastTick)
        {
            series.Add(tick, value);
            series.Trim(MostSamples);
        }
    }

    // Records keep the key and layout of earlier versions, so saves keep their history.
    public override void ExposeData()
    {
        Scribe_Collections.Look(ref records, "trends", LookMode.Deep);
        Scribe_Collections.Look(ref mapIds, "mapIds", LookMode.Value);
        records ??= new List<TrendRecord>();
        mapIds ??= new List<int>();
    }
}
