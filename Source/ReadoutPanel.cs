using System;
using System.Collections.Generic;
using RimWorld;
using ResourceReadoutPlus.Ui;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

[StaticConstructorOnStartup]
public static partial class ReadoutPanel
{
    public const string PackageId = "cruesoe.resourcereadoutplus";
    private const string Part = "Resource Readout+";
    private const string SearchControl = "RRP_Search";

    private const float BottomRoom = 200f;
    private const float LeastHeight = 120f;
    private const float NarrowWidth = 150f;

    // Title bar room: three 32 px tools, the fold button and the title icon with its margin.
    private const float ToolsWidth = 96f;
    private const float FoldRoom = 32f;
    private const float IconRoom = 32f;
    private const float FoldedHeight = 70f;
    private const float TitleHeight = 30f;
    private const float SearchHeight = 28f;
    private const float Gap = 4f;
    public const float RowHeight = 24f;

    private static readonly Texture2D TitleTex = Icons.Get("stack");
    private static readonly Texture2D SearchTex = Icons.Get("magnifying-glass");
    private static readonly Texture2D FilterTex = Icons.Get("funnel");
    private static readonly Texture2D SettingsTex = Icons.Get("gear-six");
    private static readonly Texture2D GroupedTex = Icons.Get("squares-four");
    private static readonly Texture2D SimpleTex = Icons.Get("list");
    private static readonly Texture2D CategorizedTex = Icons.Get("tree-structure");

    private static Vector2 scroll;
    private static bool searching;
    private static Rect panelRect;
    private static Rect outRect;
    private static float contentHeight;
    private static bool interactive;

    // Unfold on hover: open now, kept folded until the mouse leaves after a manual fold, and when the panel was last in use.
    private const float HoverFoldDelay = 0.4f;
    private static bool hoverOpen;
    private static bool hoverRearm;
    private static float lastBusy;

    // Where the panel ended on the last frame it was drawn, for placing the top-left messages beside it.
    private const float MessageGap = 8f;
    private static float drawnRight;
    private static int drawnFrame = -10;
    private static readonly Action Draw = DrawPanel;

    // Translated once per language.
    private static string? title;
    private static string? searchHint;
    private static string? searchTip;
    private static string? empty;
    private static string? settingsTitle;
    private static string? settingsTip;
    private static string? filterTitle;
    private static string? filterEmpty;
    private static string? filterTip;
    private static KeyCode filterTipFor;
    private static LoadedLanguage? textLanguage;

    private static ReadoutSettings Settings => ReadoutMod.Settings;

    public static void Forget()
    {
        scroll = Vector2.zero;
        searching = false;
        hoverOpen = false;
        hoverRearm = false;
        ResetPress();
    }

    // True when this drew the readout (or nothing was due); false hands over to the base game's readout.
    public static bool OnGUI()
    {
        if (Event.current.type == EventType.Layout || Current.ProgramState != ProgramState.Playing || Find.MainTabsRoot.OpenTab == MainButtonDefOf.Menu)
        {
            return true;
        }

        if (Find.CurrentMap == null)
        {
            return true;
        }

        if (Look.Failed(Part))
        {
            return false;
        }

        Text.Font = GameFont.Small;
        Look.Draw(Part, Draw);
        return true;
    }

    private static void Translate()
    {
        if (textLanguage == LanguageDatabase.activeLanguage && title != null)
        {
            return;
        }

        textLanguage = LanguageDatabase.activeLanguage;
        title = "RRP_Title".Translate();
        searchHint = "RRP_SearchHint".Translate();
        searchTip = "RRP_SearchTip".Translate();
        empty = "RRP_Empty".Translate();
        settingsTitle = "RRP_PanelMenu".Translate();
        settingsTip = "RRP_PanelMenuTip".Translate();
        filterTitle = "RRP_FilterTitle".Translate();
        filterEmpty = "RRP_FilterEmpty".Translate();
        filterTip = null;
    }

    private static readonly string[] ModeKeys = { "RRP_Mode_Grouped", "RRP_Mode_Simple", "RRP_Mode_Categorized" };

    public static string ModeLabel(ReadoutMode mode)
    {
        return Translations.Of(ModeKeys[(int)mode]);
    }

    public static string ModeTitle(ReadoutMode mode)
    {
        return Translations.Capital(ModeKeys[(int)mode]);
    }

    public static string ModeTip(ReadoutMode mode)
    {
        return Translations.Tip(ModeKeys[(int)mode]);
    }

    public static void SetMode(ReadoutMode mode)
    {
        Settings.mode = mode;
        scroll = Vector2.zero;
        Settings.Changed();
    }

    public static Texture2D ModeIcon(ReadoutMode mode)
    {
        return mode switch
        {
            ReadoutMode.Simple => SimpleTex,
            ReadoutMode.Categorized => CategorizedTex,
            _ => GroupedTex,
        };
    }

    private static void DrawPanel()
    {
        Translate();
        FilterKey();
        Map map = Find.CurrentMap;
        ReadoutData.Ensure(map);
        interactive = !Find.WindowStack.MouseObscuredNow && !OverInspectTabs();

        List<Row> rows = ReadoutData.Rows;
        contentHeight = Mathf.Max(RowHeight, rows.Count * RowHeight);
        bool titled = Settings.showTitle;
        float openWidth = Settings.showNames ? Settings.width : NarrowWidth;
        float left = Settings.fromLeft;
        // Kept high enough to leave the list some height on a small screen.
        float top = Mathf.Min(Settings.fromTop, UI.screenHeight - BottomRoom - LeastHeight);
        float most = UI.screenHeight - top - BottomRoom;
        float openHeight = (titled ? TitleHeight : 0f) + Gap * 2f + (searching ? SearchHeight + Gap : 0f) + contentHeight;
        Rect openRect = new Rect(left, top, openWidth, Mathf.Min(openHeight, most));
        Rect foldedRect = new Rect(left, top, Look.FoldedPanelWidth, FoldedHeight);
        bool wasFolded = Settings.autoFold ? HoverFolded(openRect, foldedRect) : Settings.folded;
        panelRect = wasFolded ? foldedRect : openRect;
        drawnRight = panelRect.xMax;
        drawnFrame = Time.frameCount;

        bool folded = wasFolded;
        float surface = Look.SurfaceAlpha;
        Look.SurfaceAlpha = Opacity;
        try
        {
            bool open;
            Rect inner;
            if (folded || titled)
            {
                // The title icon only when the tools leave room for it; the folded strip always has it. The open panel has no title text, only the folded strip's tooltip names it.
                Texture2D? icon = folded || openWidth - FoldRoom - ToolsWidth >= IconRoom ? TitleTex : null;
                open = Look.SidePanel(panelRect, folded ? title : null, icon, ref folded, out inner, out Rect titleBar, out float right, ToolsWidth);
                if (open)
                {
                    TitleTools(titleBar, right);
                }
            }
            else
            {
                Look.RoundedFill(panelRect, Look.Fade(Look.BGLight, Opacity));
                inner = panelRect.ContractedBy(Gap);
                open = true;
            }

            if (folded != wasFolded)
            {
                FoldChanged(folded);
            }

            if (open)
            {
                DrawBody(inner, rows);
            }
        }
        finally
        {
            Look.SurfaceAlpha = surface;
        }

        if (interactive)
        {
            // Without the title bar, right-clicking the panel away from a row opens the panel menu.
            if (!folded && !titled && Event.current.type == EventType.MouseDown && Event.current.button == 1 && Mouse.IsOver(panelRect))
            {
                Event.current.Use();
                ReadoutMenu.OpenPanel();
            }

            Look.TakeClicks(panelRect);
        }
    }

    // Folded unless the mouse is over the panel or the panel is in use; folds again a moment after the mouse leaves.
    private static bool HoverFolded(Rect openRect, Rect foldedRect)
    {
        float now = Time.realtimeSinceStartup;
        bool over = interactive && Mouse.IsOver(hoverOpen ? openRect : foldedRect);
        if (!over && !hoverOpen)
        {
            hoverRearm = false;
        }

        bool busy = hoverOpen && (over || dragging || searching && GUIUtility.keyboardControl != 0 || PanelWindowOpen());
        if (busy)
        {
            lastBusy = now;
        }
        else if (over && !hoverRearm)
        {
            hoverOpen = true;
            lastBusy = now;
        }
        else if (hoverOpen && now - lastBusy > HoverFoldDelay)
        {
            hoverOpen = false;
        }

        return !hoverOpen;
    }

    private static bool PanelWindowOpen()
    {
        return Look.MenuOpen || Look.PopupOpen;
    }

    // The fold button or folded strip was clicked: saved when folding is manual, a temporary state when it follows the mouse.
    private static void FoldChanged(bool folded)
    {
        if (Settings.autoFold)
        {
            hoverOpen = !folded;
            hoverRearm = folded;
            lastBusy = Time.realtimeSinceStartup;
            return;
        }

        Settings.folded = folded;
        Settings.Changed();
    }

    // True when the mouse is over the inspect pane's tab row, which is drawn later and can overlap the panel's foot (more so when a mod raises the pane).
    private static bool OverInspectTabs()
    {
        if (Find.MainTabsRoot.OpenTab?.TabWindow is not IInspectPane pane)
        {
            return false;
        }

        Vector2 mouse = UI.MousePositionOnUIInverted;
        return mouse.y >= pane.PaneTopY - InspectPaneUtility.TabHeight && mouse.x < InspectPaneUtility.PaneWidthFor(pane);
    }

    // The messages' left edge: right of the panel when it was drawn this frame or the last, else the base game's.
    public static int MessagesX(int usual)
    {
        return Time.frameCount - drawnFrame <= 1 ? Mathf.Max(usual, Mathf.CeilToInt(drawnRight + MessageGap)) : usual;
    }

    public static float Opacity => Mathf.Clamp(Settings.opacity, ReadoutSettings.MinOpacity, 1f);

    private static void TitleTools(Rect titleBar, float right)
    {
        if (Look.TitleTool(titleBar, ref right, SettingsTex, settingsTitle, settingsTip))
        {
            ReadoutMenu.OpenPanel();
        }

        if (Look.TitleTool(titleBar, ref right, FilterTex, filterTitle, FilterTip(), on: Settings.Filtering))
        {
            ReadoutMenu.OpenFilter();
        }

        if (Look.TitleTool(titleBar, ref right, SearchTex, searchHint, searchTip, on: searching))
        {
            ToggleSearch();
        }
    }

    public static bool Searching => searching;

    public static void ToggleSearch()
    {
        searching = !searching;
        if (!searching)
        {
            ReadoutData.search = "";
        }
        else
        {
            Look.Later(() => GUI.FocusControl(SearchControl));
        }
    }

    // The filter button's tooltip, naming the hotkey; rebuilt when the binding changes.
    private static string FilterTip()
    {
        KeyCode key = ReadoutDefOf.RRP_ToggleFilter.MainKey;
        if (filterTip == null || filterTipFor != key)
        {
            filterTipFor = key;
            filterTip = key == KeyCode.None ? "RRP_FilterTip".Translate() : "RRP_FilterTipKey".Translate(ReadoutDefOf.RRP_ToggleFilter.MainKeyLabel);
        }

        return filterTip;
    }

    // The hotkey switches between the full list and the chosen filter; with no filter chosen it opens the filter menu.
    private static void FilterKey()
    {
        if (Event.current.type != EventType.KeyDown || GUIUtility.keyboardControl != 0 || !ReadoutDefOf.RRP_ToggleFilter.KeyDownEvent)
        {
            return;
        }

        Event.current.Use();
        if (Settings.filters == ShowFilter.None)
        {
            ReadoutMenu.OpenFilter();
            return;
        }

        Settings.filtering = !Settings.filtering;
        scroll = Vector2.zero;
        Settings.Changed();
    }

    private static void DrawBody(Rect inner, List<Row> rows)
    {
        Rect body = inner;
        if (searching)
        {
            Rect line = new Rect(inner.x, inner.y, inner.width, SearchHeight);
            Look.SearchField(line, ref ReadoutData.search, SearchControl, searchHint);
            body.yMin = line.yMax + Gap;
        }

        outRect = body;
        if (rows.Count == 0)
        {
            Look.Empty(body, Settings.Filtering ? filterEmpty : empty);
            return;
        }

        if (dragging)
        {
            ScrollNearEdges(outRect, ref scroll, contentHeight);
        }

        Rect view = Look.BeginScroll(outRect, ref scroll, contentHeight);
        try
        {
            float top = scroll.y - RowHeight;
            float bottom = scroll.y + outRect.height;
            for (int i = 0; i < rows.Count; i++)
            {
                float y = i * RowHeight;
                if (y < top || y > bottom)
                {
                    continue;
                }

                Rect rect = new Rect(0f, y, view.width, RowHeight);
                DrawRow(rows[i], rect, i);
                if (interactive)
                {
                    RowInput(rows[i], rect);
                }
            }

            DragInput(rows, view.width);
        }
        finally
        {
            Look.EndScroll();
        }
    }
}
