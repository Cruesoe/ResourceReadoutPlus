using System;
using System.Collections.Generic;
using ResourceReadoutPlus.Ui;
using Verse;

namespace ResourceReadoutPlus;

/// <summary>What the settings page's controls do, whichever look draws it.</summary>
public static class SettingsActions
{
    public static readonly ShowFilter[] FilterKinds = { ShowFilter.Trending, ShowFilter.Falling, ShowFilter.Low, ShowFilter.New };
    public static readonly string[] FilterKeys = { "RRP_Filter_Trending", "RRP_Filter_Falling", "RRP_Filter_Low", "RRP_Filter_New" };
    public static readonly ReadoutMode[] Modes = (ReadoutMode[])Enum.GetValues(typeof(ReadoutMode));

    private static ReadoutSettings Settings => ReadoutMod.Settings;

    public static void OpenOrganizer()
    {
        Find.WindowStack.Add(new Window_OrganizeResources());
    }

    public static void OpenHidden()
    {
        Find.WindowStack.Add(new Window_OrganizeResources(Window_OrganizeResources.ShowHidden));
    }

    public static List<MenuSection> ModeChoices()
    {
        MenuSection section = new MenuSection();
        foreach (ReadoutMode mode in Modes)
        {
            ReadoutMode captured = mode;
            section.items.Add(new MenuItem
            {
                label = ReadoutPanel.ModeTitle(mode),
                tip = ReadoutPanel.ModeTip(mode),
                on = Settings.mode == mode,
                action = () =>
                {
                    Settings.mode = captured;
                    Settings.Changed();
                },
            });
        }

        return new List<MenuSection> { section };
    }

    public static bool FilterAvailable(ShowFilter kind)
    {
        return kind == ShowFilter.Low || (kind == ShowFilter.New ? Settings.newMarks : Settings.trends);
    }

    public static string FilterNeeds(ShowFilter kind)
    {
        return Translations.Of(kind == ShowFilter.New ? "RRP_NeedsNewMarks" : "RRP_NeedsTrends");
    }

    public static void ToggleFilter(ShowFilter kind)
    {
        Settings.filters ^= kind;
        Settings.filtering = Settings.filters != ShowFilter.None;
        Settings.Changed();
    }

    public static void ClearCountAll()
    {
        Settings.countAll.Clear();
        Settings.Changed();
    }

    public static void ClearMinimums()
    {
        Settings.minimums.Clear();
        Settings.Changed();
    }

    public static bool HasGroups => Settings.customGroups.Count > 0 || Settings.groupLabels.Count > 0 || Settings.groupParents.Count > 0;

    public static void ResetGroups()
    {
        foreach (CustomGroup group in Settings.customGroups.ToArray())
        {
            ReadoutGroups.Delete(group.key);
        }

        Settings.groupLabels.Clear();
        Settings.groupParents.Clear();
        Settings.Changed();
    }

    public static void ShowAllHidden()
    {
        Settings.hidden.Clear();
        Settings.Changed();
    }

    public static void UnpinAll()
    {
        Settings.pinned.Clear();
        Settings.Changed();
    }

    // The combined categories differ from the usual set.
    public static bool FamiliesChanged()
    {
        List<string> families = Settings.families;
        if (families.Count != ReadoutMod.UsualFamilies.Length)
        {
            return true;
        }

        foreach (string family in ReadoutMod.UsualFamilies)
        {
            if (!families.Contains(family))
            {
                return true;
            }
        }

        return false;
    }

    public static void ResetFamilies()
    {
        Settings.families.Clear();
        Settings.families.AddRange(ReadoutMod.UsualFamilies);
        Settings.Changed();
    }
}
