using System.Collections.Generic;
using RimWorld;
using ResourceReadoutPlus.Ui;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

[StaticConstructorOnStartup]
public static class ReadoutMenu
{
    private static readonly Texture2D MenuTex = Icons.Get("dots-three");
    private static readonly Texture2D PinTex = Icons.Get("push-pin");
    private static readonly Texture2D MinimumTex = Icons.Get("warning");
    private static readonly Texture2D HistoryTex = Icons.Get("chart-line-up");
    private static readonly Texture2D CombineTex = Icons.Get("stack");
    private static readonly Texture2D GroupTex = Icons.Get("folder");
    private static readonly Texture2D ReturnTex = Icons.Get("arrow-counter-clockwise");
    private static readonly Texture2D HideTex = Icons.Get("eye-slash");
    private static readonly Texture2D ShowTex = Icons.Get("eye");
    private static readonly Texture2D RenameTex = Icons.Get("pencil");
    private static readonly Texture2D DeleteTex = Icons.Get("trash");
    private static readonly Texture2D NewTex = Icons.Get("plus");
    private static readonly Texture2D ResetTex = Icons.Get("arrow-clockwise");
    private static readonly Texture2D SettingsTex = Icons.Get("gear-six");
    private static readonly Texture2D OrganizeTex = Icons.Get("list-checks");
    private static readonly Texture2D TopTex = Icons.Get("arrow-line-up");
    private static readonly Texture2D PromoteTex = Icons.Get("arrow-left");
    private static readonly Texture2D DemoteTex = Icons.Get("arrow-right");
    private static readonly Texture2D FilterTex = Icons.Get("funnel");
    private static readonly Texture2D SearchTex = Icons.Get("magnifying-glass");
    private static readonly Texture2D SeenTex = Icons.Get("check");

    private static ReadoutSettings Settings => ReadoutMod.Settings;

    public static void Open(Row row)
    {
        Look.OpenMenu(row.label, row.icon ?? MenuTex, () => Sections(row));
    }

    private static List<MenuSection> Sections(Row row)
    {
        List<MenuSection> sections = new List<MenuSection>();
        MenuSection own = new MenuSection { title = row.label };
        switch (row.kind)
        {
            case RowKind.Item:
            case RowKind.Family:
                ThingRows(row, own);
                break;
            case RowKind.Group:
                GroupRows(row, own);
                break;
            case RowKind.Category:
                CategoryRows(row, own);
                break;
        }

        if (own.items.Count > 0)
        {
            sections.Add(own);
        }

        if (!Settings.showTitle)
        {
            sections.Add(TitleRows());
            sections.Add(ModeRows());
        }

        sections.Add(ReadoutRows());
        return sections;
    }

    private static void ThingRows(Row row, MenuSection section)
    {
        string unit = row.key;
        bool pinned = Settings.pinned.Contains(unit);
        section.items.Add(Item(pinned ? "RRP_Unpin" : "RRP_Pin", PinTex, () =>
        {
            if (!Settings.pinned.Remove(unit))
            {
                Settings.pinned.Add(unit);
            }

            Settings.Changed();
        }));

        section.items.Add(Item("RRP_SetMinimum", MinimumTex, () => Look.OpenPopup(new MinimumStockPopup(row.key, row.label))));

        if (row.kind == RowKind.Item && row.def != null && row.mark != ResourceDiscoveries.None)
        {
            ThingDef def = row.def;
            section.items.Add(Item("RRP_MarkSeen", SeenTex, () => MarkSeen(def)));
        }

        if (row.kind == RowKind.Item && row.def != null)
        {
            MenuItem history = Item("RRP_History", HistoryTex, () => Look.OpenPopup(new ResourceHistoryPopup(row.def)));
            history.enabled = Settings.trends;
            history.tip = Settings.trends ? null : "RRP_HistoryOffTip".Translate();
            section.items.Add(history);
        }

        CountAllItem(section, row.kind == RowKind.Family && row.category != null ? Keys.Of(row.category) : row.key, row.def);

        ThingCategoryDef? family = row.kind == RowKind.Family ? row.category : row.def?.FirstThingCategory;
        if (family != null && (row.kind == RowKind.Family || Settings.mode != ReadoutMode.Categorized))
        {
            bool combined = Settings.families.Contains(family.defName);
            MenuItem combine = Item(combined ? "RRP_Separate" : "RRP_Combine", CombineTex, () =>
            {
                if (!Settings.families.Remove(family.defName))
                {
                    Settings.families.Add(family.defName);
                }

                Settings.Changed();
            });
            combine.label = (combined ? "RRP_Separate" : "RRP_Combine").Translate(family.label);
            section.items.Add(combine);
        }

        if (Settings.mode == ReadoutMode.Grouped && row.list != Keys.PinnedList)
        {
            section.items.Add(Item("RRP_MoveToGroup", GroupTex, () => OpenGroupPicker(row)));
        }

        if (IsMoved(row))
        {
            section.items.Add(Item("RRP_ReturnToPlace", ReturnTex, () => ReturnToPlace(row)));
        }

        section.items.Add(Item("RRP_Hide", HideTex, () => Hide(row.key)));
    }

    private static void GroupRows(Row row, MenuSection section)
    {
        string group = Keys.GroupOf(row.key) ?? "";
        GroupInfo? info = ReadoutGroups.Find(group);
        section.items.Add(Item("RRP_Rename", RenameTex, () => Look.OpenPopup(new GroupNamePopup("RRP_RenameGroup".Translate(), info?.label ?? row.label, info?.iconName ?? ReadoutGroups.CustomIcon, (label, icon) => ReadoutGroups.Edit(group, label, icon)))));
        section.items.Add(Item("RRP_NewSubgroup", NewTex, () => Look.OpenPopup(new GroupNamePopup("RRP_NewSubgroupTitle".Translate(info?.label ?? row.label), "", ReadoutGroups.CustomIcon, (label, icon) => ReadoutGroups.NewGroup(label, icon, group)))));
        if (info?.parent?.parent != null)
        {
            section.items.Add(Item("RRP_PromoteGroup", PromoteTex, () => ReadoutPanel.Promote(info)));
        }

        if (info?.parent != null)
        {
            section.items.Add(Item("RRP_MoveToTop", TopTex, () => ReadoutPanel.PlaceGroup(group, null, ReadoutGroups.TopLevel.Count > 0 ? ReadoutGroups.TopLevel[ReadoutGroups.TopLevel.Count - 1].rowKey : null)));
        }

        if (info != null && ReadoutPanel.GroupAbove(info) != null)
        {
            section.items.Add(Item("RRP_DemoteGroup", DemoteTex, () => ReadoutPanel.Demote(info)));
        }

        section.items.Add(Item("RRP_SetMinimum", MinimumTex, () => Look.OpenPopup(new MinimumStockPopup(row.key, row.label))));
        CountAllItem(section, row.key, null);
        section.items.Add(Item("RRP_HideGroup", HideTex, () => Hide(row.key)));
        if (info != null && info.custom)
        {
            section.items.Add(Item("RRP_DeleteGroup", DeleteTex, () => Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                "RRP_DeleteGroupConfirm".Translate(info.label), () => ReadoutGroups.Delete(group), destructive: true))));
        }
    }

    private static void CategoryRows(Row row, MenuSection section)
    {
        section.items.Add(Item("RRP_SetMinimum", MinimumTex, () => Look.OpenPopup(new MinimumStockPopup(row.key, row.label))));
        CountAllItem(section, row.key, null);
        if (IsMoved(row))
        {
            section.items.Add(Item("RRP_ReturnToPlace", ReturnTex, () => ReturnToPlace(row)));
        }

        section.items.Add(Item("RRP_Hide", HideTex, () => Hide(row.key)));
    }

    // A tick for counting all on the map; greyed out when a category or group above it already does.
    private static void CountAllItem(MenuSection section, string key, ThingDef? def)
    {
        bool own = Settings.countAll.Contains(key);
        bool inherited = !own && def != null && ReadoutCounts.IsCountedAll(def);
        MenuItem item = new MenuItem
        {
            label = "RRP_CountAll".Translate(),
            tick = true,
            on = own || inherited,
            enabled = !inherited,
            tip = inherited ? "RRP_CountAllInheritedTip".Translate() : "RRP_CountAllTip".Translate(),
            action = () =>
            {
                if (!Settings.countAll.Remove(key))
                {
                    Settings.countAll.Add(key);
                }

                Settings.Changed();
            },
        };
        section.items.Add(item);
    }

    private static MenuSection ReadoutRows()
    {
        MenuSection section = new MenuSection { title = "RRP_MenuReadout".Translate() };
        section.items.Add(Tick("RRP_ShowTitle", Settings.showTitle, () => Settings.showTitle = !Settings.showTitle));
        section.items.Add(Tick("RRP_AutoFold", Settings.autoFold, () => Settings.autoFold = !Settings.autoFold));
        section.items.Add(Tick("RRP_ShowNames", Settings.showNames, () => Settings.showNames = !Settings.showNames));
        section.items.Add(Tick("RRP_ShowZero", Settings.showZero, () => Settings.showZero = !Settings.showZero));
        section.items.Add(Tick("RRP_ShortNumbers", Settings.shortNumbers, () => Settings.shortNumbers = !Settings.shortNumbers));

        if (Settings.mode == ReadoutMode.Grouped)
        {
            section.items.Add(Item("RRP_NewGroup", NewTex, () => Look.OpenPopup(new GroupNamePopup("RRP_NewGroupTitle".Translate(), "", ReadoutGroups.CustomIcon, (label, icon) => ReadoutGroups.NewGroup(label, icon)))));
        }

        if (AnyMarks())
        {
            section.items.Add(Item("RRP_MarkAllSeen", SeenTex, MarkAllSeen));
        }

        if (Settings.hidden.Count > 0)
        {
            MenuItem unhide = Item("RRP_Unhide", ShowTex, OpenUnhide);
            unhide.label = "RRP_Unhide".Translate(Settings.hidden.Count);
            section.items.Add(unhide);
        }

        if (HasOrder(Settings.mode))
        {
            MenuItem reset = Item("RRP_ResetOrder", ResetTex, () => ResetOrder(Settings.mode));
            reset.label = "RRP_ResetOrder".Translate(ReadoutPanel.ModeLabel(Settings.mode));
            section.items.Add(reset);
        }

        section.items.Add(Item("RRP_Organize", OrganizeTex, () => Find.WindowStack.Add(new Window_OrganizeResources())));
        section.items.Add(Item("RRP_OpenSettings", SettingsTex, () => Find.WindowStack.Add(new Dialog_ModSettings(ReadoutMod.Instance))));
        return section;
    }

    // Whether a list has anything for its reset to undo: a saved order, moved rows or moved groups.
    public static bool HasOrder(ReadoutMode mode)
    {
        return Settings.OrderFor(mode).Count > 0 || (mode == ReadoutMode.Categorized && Settings.parentOf.Count > 0)
            || (mode == ReadoutMode.Grouped && (Settings.groupOrder.Count > 0 || Settings.groupOf.Count > 0 || Settings.groupParents.Count > 0));
    }

    public static void ResetOrder(ReadoutMode mode)
    {
        Settings.OrderFor(mode).Clear();
        if (mode == ReadoutMode.Categorized)
        {
            Settings.parentOf.Clear();
        }
        else if (mode == ReadoutMode.Grouped)
        {
            Settings.groupOrder.Clear();
            Settings.groupOf.Clear();
            Settings.groupParents.Clear();
        }

        Settings.Changed();
    }

    private static void OpenGroupPicker(Row row)
    {
        string current = row.def != null ? ReadoutGroups.GroupOf(row.def) : "";
        OpenGroupPicker("RRP_MoveToGroup".Translate(), current, null, key => MoveToGroup(row, key), (label, icon) => MoveToGroup(row, ReadoutGroups.NewGroup(label, icon)));
    }

    // A menu of every group, indented by nesting; groups inside "except" are left out.
    public static void OpenGroupPicker(string title, string current, string? except, System.Action<string> pick, System.Action<string, string>? makeNew)
    {
        Look.OpenMenu(title, GroupTex, () =>
        {
            MenuSection section = new MenuSection();
            foreach (GroupInfo group in ReadoutGroups.All)
            {
                if (except != null && ReadoutGroups.IsWithin(group.key, except))
                {
                    continue;
                }

                string key = group.key;
                section.items.Add(new MenuItem
                {
                    label = new string(' ', group.depth * 4) + group.label,
                    icon = group.icon,
                    on = key == current,
                    action = () => pick(key),
                });
            }

            if (makeNew != null)
            {
                section.items.Add(Item("RRP_NewGroup", NewTex, () => Look.OpenPopup(new GroupNamePopup("RRP_NewGroupTitle".Translate(), "", ReadoutGroups.CustomIcon, makeNew))));
            }

            return new List<MenuSection> { section };
        });
    }

    public static void MoveToGroup(Row row, string group)
    {
        if (row.kind == RowKind.Family && row.members != null)
        {
            foreach (ThingDef member in row.members)
            {
                ReadoutPanel.SetGroup(member, group);
            }
        }
        else if (row.def != null)
        {
            ReadoutPanel.SetGroup(row.def, group);
        }

        Settings.Changed();
    }

    private static bool IsMoved(Row row)
    {
        if (Settings.mode == ReadoutMode.Categorized)
        {
            return Settings.parentOf.ContainsKey(row.key);
        }

        if (Settings.mode != ReadoutMode.Grouped)
        {
            return false;
        }

        if (row.kind == RowKind.Family && row.members != null)
        {
            foreach (ThingDef member in row.members)
            {
                if (Settings.groupOf.ContainsKey(Keys.Of(member)))
                {
                    return true;
                }
            }

            return false;
        }

        return Settings.groupOf.ContainsKey(row.key);
    }

    private static void ReturnToPlace(Row row)
    {
        if (Settings.mode == ReadoutMode.Categorized)
        {
            Settings.parentOf.Remove(row.key);
        }
        else if (row.kind == RowKind.Family && row.members != null)
        {
            foreach (ThingDef member in row.members)
            {
                Settings.groupOf.Remove(Keys.Of(member));
            }
        }
        else
        {
            Settings.groupOf.Remove(row.key);
        }

        Settings.Changed();
    }

    public static void Hide(string key)
    {
        if (!Settings.hidden.Contains(key))
        {
            Settings.hidden.Add(key);
        }

        Settings.pinned.Remove(key);
        Settings.Changed();
    }

    private static void OpenUnhide()
    {
        Look.OpenMenu("RRP_UnhideTitle".Translate(), ShowTex, () =>
        {
            MenuSection section = new MenuSection();
            foreach (string key in Settings.hidden)
            {
                string captured = key;
                section.items.Add(new MenuItem
                {
                    label = LabelOf(key),
                    action = () =>
                    {
                        Settings.hidden.Remove(captured);
                        Settings.Changed();
                    },
                });
            }

            section.items.SortBy(item => item.label);
            section.items.Add(Item("RRP_ShowAllHidden", ShowTex, () =>
            {
                Settings.hidden.Clear();
                Settings.Changed();
            }));
            return new List<MenuSection> { section };
        });
    }

    public static string LabelOf(string key)
    {
        if (Keys.ThingOf(key) is ThingDef thing)
        {
            return thing.LabelCap;
        }

        if (Keys.CategoryOf(key) is ThingCategoryDef category)
        {
            return category.LabelCap;
        }

        if (Keys.GroupOf(key) is string group && ReadoutGroups.Find(group) is GroupInfo info)
        {
            return info.label;
        }

        return key;
    }

    private static MenuItem Item(string key, Texture icon, System.Action action)
    {
        return new MenuItem { label = key.Translate(), icon = icon, action = action };
    }

    public static void OpenPanel()
    {
        Look.OpenMenu("RRP_PanelMenu".Translate(), SettingsTex, () => Settings.showTitle
            ? new List<MenuSection> { ModeRows(), ReadoutRows() }
            : new List<MenuSection> { TitleRows(), ModeRows(), ReadoutRows() });
    }

    // The title bar's search and filter buttons, for when the title bar is hidden.
    private static MenuSection TitleRows()
    {
        MenuSection section = new MenuSection { title = "RRP_MenuPanel".Translate() };
        section.items.Add(new MenuItem { label = "RRP_SearchHint".Translate(), icon = SearchTex, tick = true, on = ReadoutPanel.Searching, tip = "RRP_SearchTip".Translate(), action = ReadoutPanel.ToggleSearch });
        section.items.Add(Item("RRP_FilterMenu", FilterTex, OpenFilter));
        if (!Settings.autoFold)
        {
            section.items.Add(Item("RRP_FoldPanel", Look.FoldTex, () =>
            {
                Settings.folded = true;
                Settings.Changed();
            }));
        }

        return section;
    }

    private static MenuSection ModeRows()
    {
        MenuSection section = new MenuSection { title = "RRP_Mode".Translate() };
        foreach (ReadoutMode mode in System.Enum.GetValues(typeof(ReadoutMode)))
        {
            ReadoutMode captured = mode;
            section.items.Add(new MenuItem
            {
                label = ReadoutPanel.ModeTitle(mode),
                icon = ReadoutPanel.ModeIcon(mode),
                tip = ReadoutPanel.ModeTip(mode),
                on = Settings.mode == mode,
                action = () => ReadoutPanel.SetMode(captured),
            });
        }

        return section;
    }

    public static void OpenFilter()
    {
        Look.OpenMenu("RRP_FilterTitle".Translate(), FilterTex, FilterSections);
    }

    private static List<MenuSection> FilterSections()
    {
        MenuSection kinds = new MenuSection { title = "RRP_FilterShowOnly".Translate() };
        MenuItem all = Item("RRP_FilterAll", ShowTex, () =>
        {
            Settings.filtering = false;
            Settings.Changed();
        });
        all.on = !Settings.Filtering;
        all.tip = "RRP_FilterAllTip".Translate();
        kinds.items.Add(all);
        kinds.items.Add(FilterTick(ShowFilter.Trending, Settings.trends, "RRP_NeedsTrends"));
        kinds.items.Add(FilterTick(ShowFilter.Falling, Settings.trends, "RRP_NeedsTrends"));
        kinds.items.Add(FilterTick(ShowFilter.Low, true, null));
        kinds.items.Add(FilterTick(ShowFilter.New, Settings.newMarks, "RRP_NeedsNewMarks"));

        MenuSection options = new MenuSection { title = "RRP_FilterOptions".Translate() };
        options.items.Add(Tick("RRP_PinnedIgnoreFilter", Settings.pinnedIgnoreFilter, () => Settings.pinnedIgnoreFilter = !Settings.pinnedIgnoreFilter));
        MenuItem sort = Tick("RRP_SortByChange", Settings.Sorting, () => Settings.sortByChange = !Settings.sortByChange);
        if (!Settings.trends)
        {
            sort.enabled = false;
            sort.tip = "RRP_NeedsTrends".Translate();
        }

        options.items.Add(sort);
        if (AnyMarks())
        {
            options.items.Add(Item("RRP_MarkAllSeen", SeenTex, MarkAllSeen));
        }

        return new List<MenuSection> { kinds, options };
    }

    // One filter kind; ticking it also switches the filter on.
    private static MenuItem FilterTick(ShowFilter kind, bool available, string? needs)
    {
        string key = "RRP_Filter_" + kind;
        return new MenuItem
        {
            label = key.Translate(),
            tick = true,
            on = available && (Settings.filters & kind) != 0,
            enabled = available,
            tip = available || needs == null ? (key + "Tip").Translate() : needs.Translate(),
            action = () => SettingsActions.ToggleFilter(kind),
        };
    }

    private static bool AnyMarks()
    {
        return Find.CurrentMap is Map map && ResourceDiscoveries.Current is ResourceDiscoveries discoveries && discoveries.AnyMarks(map);
    }

    private static void MarkSeen(ThingDef def)
    {
        if (Find.CurrentMap is Map map)
        {
            ResourceDiscoveries.Current?.Clear(map, def);
        }
    }

    private static void MarkAllSeen()
    {
        if (Find.CurrentMap is Map map)
        {
            ResourceDiscoveries.Current?.ClearAll(map);
        }
    }

    private static MenuItem Tick(string key, bool on, System.Action flip)
    {
        return new MenuItem
        {
            label = key.Translate(),
            tick = true,
            on = on,
            tip = (key + "Tip").Translate(),
            action = () =>
            {
                flip();
                Settings.Changed();
            },
        };
    }
}
