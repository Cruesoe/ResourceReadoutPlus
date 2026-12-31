using System;
using ResourceReadoutPlus.Ui;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

[StaticConstructorOnStartup]
public static class SettingsPage
{
    private const float ColumnGap = 20f;
    private const float HeaderHeight = 30f;
    private const float ButtonHeight = 30f;
    private const float SliderLine = 24f;

    private static readonly Texture2D DisplayTex = Icons.Get("eye");
    private static readonly Texture2D CountingTex = Icons.Get("hash");
    private static readonly Texture2D TrendsTex = Icons.Get("chart-line-up");
    private static readonly Texture2D StockTex = Icons.Get("warning");
    private static readonly Texture2D ResetTex = Icons.Get("arrow-clockwise");
    private static readonly Texture2D UsualTex = Icons.Get("arrow-counter-clockwise");
    private static readonly Texture2D ModeTex = Icons.Get("rows");
    private static readonly Texture2D OrganizeTex = Icons.Get("list-checks");
    private static readonly Texture2D FilterTex = Icons.Get("funnel");
    private static readonly Texture2D NewTex = Icons.Get("sparkle");

    private static readonly Listing_Standard LeftListing = new Listing_Standard();
    private static readonly Listing_Standard RightListing = new Listing_Standard();
    private static readonly Func<System.Collections.Generic.List<MenuSection>> ModeChoices = SettingsActions.ModeChoices;
    private static readonly Action OpenOrganizer = SettingsActions.OpenOrganizer;
    private static readonly Action OpenHidden = SettingsActions.OpenHidden;

    // Session lifetime: scroll positions and each column's height on the last frame.
    private static Vector2 leftScroll;
    private static Vector2 rightScroll;
    private static float leftHeight;
    private static float rightHeight;

    // Runs after the page is drawn, so windows open outside the settings window's draw.
    private static Action? later;

    private static ReadoutSettings Settings => ReadoutMod.Settings;

    public static void Draw(Rect inRect)
    {
        float columnWidth = Mathf.Floor((inRect.width - ColumnGap) / 2f);
        leftHeight = Column(new Rect(inRect.x, inRect.y, columnWidth, inRect.height), LeftListing, ref leftScroll, leftHeight, true);
        rightHeight = Column(new Rect(inRect.xMax - columnWidth, inRect.y, columnWidth, inRect.height), RightListing, ref rightScroll, rightHeight, false);
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.UpperLeft;
        GUI.color = Color.white;
        if (later != null)
        {
            Action run = later;
            later = null;
            run();
        }
    }

    private static float Column(Rect rect, Listing_Standard listing, ref Vector2 scroll, float height, bool left)
    {
        float width = height > rect.height ? rect.width - 16f : rect.width;
        Rect view = new Rect(0f, 0f, width, Mathf.Max(height, rect.height));
        Widgets.BeginScrollView(rect, ref scroll, view);
        listing.Begin(view);
        try
        {
            if (left)
            {
                Organize(listing);
                Display(listing);
                Filter(listing);
                Counting(listing);
            }
            else
            {
                Trends(listing);
                NewResources(listing);
                Stock(listing);
                Reset(listing);
            }

            return listing.CurHeight;
        }
        finally
        {
            listing.End();
            Widgets.EndScrollView();
        }
    }

    private static void Header(Listing_Standard listing, Texture icon, string key)
    {
        if (listing.CurHeight > 0f)
        {
            listing.Gap(16f);
        }

        Rect line = listing.GetRect(HeaderHeight);
        GUI.DrawTexture(new Rect(line.x, Mathf.Round(line.center.y - 10f), 20f, 20f), icon, ScaleMode.ScaleToFit);
        Text.Font = GameFont.Medium;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(new Rect(line.x + 28f, line.y, line.width - 28f, line.height), Translations.Of(key));
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.UpperLeft;
        listing.GapLine(8f);
    }

    private static void Hint(Listing_Standard listing, string key)
    {
        GUI.color = ColoredText.SubtleGrayColor;
        listing.Label(Translations.Of(key));
        GUI.color = Color.white;
    }

    private static void Organize(Listing_Standard listing)
    {
        Header(listing, OrganizeTex, "RRP_SectionOrganize");
        Hint(listing, "RRP_OrganizeHint");
        if (Widgets.ButtonText(listing.GetRect(ButtonHeight), Translations.Of("RRP_Organize")))
        {
            later = OpenOrganizer;
        }

        listing.Gap(4f);
        if (Widgets.ButtonText(listing.GetRect(ButtonHeight), Translations.Of("RRP_ShowHiddenList", Settings.hidden.Count)))
        {
            later = OpenHidden;
        }
    }

    private static void Display(Listing_Standard listing)
    {
        Header(listing, DisplayTex, "RRP_SectionDisplay");
        Rect line = listing.GetRect(ButtonHeight);
        Rect name = new Rect(line.x, line.y, Mathf.Floor(line.width * 0.4f), line.height);
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(name, Translations.Of("RRP_Mode"));
        Text.Anchor = TextAnchor.UpperLeft;
        TooltipHandler.TipRegion(line, Translations.Of("RRP_ModeSettingTip"));
        if (Widgets.ButtonText(new Rect(name.xMax, line.y, line.xMax - name.xMax, line.height), ReadoutPanel.ModeTitle(Settings.mode)))
        {
            Look.OpenMenu(Translations.Of("RRP_Mode"), ModeTex, ModeChoices);
        }

        listing.Gap(4f);
        Tick(listing, "RRP_ShowTitle", ref Settings.showTitle);
        Tick(listing, "RRP_AutoFold", ref Settings.autoFold);
        Tick(listing, "RRP_ShowNames", ref Settings.showNames);
        float width = Slider(listing, "RRP_Width", Settings.width, ReadoutSettings.MinWidth, ReadoutSettings.MaxWidth, 10f,
            Mathf.RoundToInt(Settings.width).ToStringCached(), ReadoutSettings.UsualWidth, Mathf.RoundToInt(ReadoutSettings.UsualWidth).ToStringCached(), null);
        if (width != Settings.width)
        {
            Settings.width = width;
            Settings.Changed();
        }

        float fromLeft = Slider(listing, "RRP_FromLeft", Settings.fromLeft, 0f, ReadoutSettings.MaxFromEdge, 1f,
            Mathf.RoundToInt(Settings.fromLeft).ToStringCached(), ReadoutSettings.UsualFromLeft, Mathf.RoundToInt(ReadoutSettings.UsualFromLeft).ToStringCached(), null);
        if (fromLeft != Settings.fromLeft)
        {
            Settings.fromLeft = fromLeft;
            Settings.Changed();
        }

        float fromTop = Slider(listing, "RRP_FromTop", Settings.fromTop, 0f, ReadoutSettings.MaxFromEdge, 1f,
            Mathf.RoundToInt(Settings.fromTop).ToStringCached(), ReadoutSettings.UsualFromTop, Mathf.RoundToInt(ReadoutSettings.UsualFromTop).ToStringCached(), null);
        if (fromTop != Settings.fromTop)
        {
            Settings.fromTop = fromTop;
            Settings.Changed();
        }

        float opacity = Slider(listing, "RRP_Opacity", Settings.opacity, ReadoutSettings.MinOpacity, 1f, 0.05f,
            Percent(Settings.opacity * 100f), ReadoutSettings.DefaultOpacity, Percent(ReadoutSettings.DefaultOpacity * 100f), null);
        if (opacity != Settings.opacity)
        {
            Settings.opacity = opacity;
            Settings.Changed();
        }

        Tick(listing, "RRP_ShortNumbers", ref Settings.shortNumbers);
        Tick(listing, "RRP_ShowZero", ref Settings.showZero);
    }

    private static void Filter(Listing_Standard listing)
    {
        Header(listing, FilterTex, "RRP_SectionFilter");
        Hint(listing, "RRP_FilterHint");
        for (int i = 0; i < SettingsActions.FilterKinds.Length; i++)
        {
            ShowFilter kind = SettingsActions.FilterKinds[i];
            string key = SettingsActions.FilterKeys[i];
            bool on = (Settings.filters & kind) != 0;
            if (!SettingsActions.FilterAvailable(kind))
            {
                Greyed(listing, key, on, SettingsActions.FilterNeeds(kind));
                continue;
            }

            bool before = on;
            listing.CheckboxLabeled(Translations.Of(key), ref on, Translations.Tip(key));
            if (on != before)
            {
                SettingsActions.ToggleFilter(kind);
            }
        }

        Tick(listing, "RRP_Filtering", ref Settings.filtering);
        Tick(listing, "RRP_PinnedIgnoreFilter", ref Settings.pinnedIgnoreFilter);
        int near = IntSlider(listing, "RRP_NearPercent", Settings.nearPercent, 0, ReadoutSettings.MaxNearPercent, 5,
            Percent(Settings.nearPercent), ReadoutSettings.UsualNearPercent, Percent(ReadoutSettings.UsualNearPercent), null);
        if (near != Settings.nearPercent)
        {
            Settings.nearPercent = near;
            Settings.Changed();
        }
    }

    private static void Counting(Listing_Standard listing)
    {
        Header(listing, CountingTex, "RRP_SectionCounting");
        Tick(listing, "RRP_CountHiddenInTotals", ref Settings.countHiddenInTotals);
        Tick(listing, "RRP_CountCarried", ref Settings.countCarried);
        if (ResetButton(listing, Translations.Of("RRP_ClearCountAll", Settings.countAll.Count), Settings.countAll.Count > 0, "RRP_ClearCountAllTip", "RRP_NothingToClear"))
        {
            SettingsActions.ClearCountAll();
        }
    }

    private static void Trends(Listing_Standard listing)
    {
        Header(listing, TrendsTex, "RRP_SectionTrends");
        Tick(listing, "RRP_Trends", ref Settings.trends);
        TrendShows(listing);
        int hours = IntSlider(listing, "RRP_TrendHours", Settings.trendHours, ReadoutSettings.MinTrendHours, ReadoutSettings.MaxTrendHours, 6,
            Translations.Of("RRP_Hours", Settings.trendHours), ReadoutSettings.UsualTrendHours, Translations.Of("RRP_Hours", ReadoutSettings.UsualTrendHours), null);
        if (hours != Settings.trendHours)
        {
            Settings.trendHours = hours;
            Settings.Changed();
        }

        bool trends = Settings.trends;
        TickIf(listing, "RRP_HoverChart", ref Settings.hoverChart, trends, "RRP_NeedsTrends");
        int days = IntSlider(listing, "RRP_ChartDays", Settings.chartDays, ReadoutSettings.MinChartDays, ReadoutSettings.MaxChartDays, 1,
            Translations.Of("RRP_Days", Settings.chartDays), ReadoutSettings.UsualChartDays, Translations.Of("RRP_Days", ReadoutSettings.UsualChartDays), !trends ? "RRP_NeedsTrends" : Settings.hoverChart ? null : "RRP_NeedsHoverChart");
        if (days != Settings.chartDays)
        {
            Settings.chartDays = days;
            Settings.Changed();
        }

        TickIf(listing, "RRP_RunOutInTooltip", ref Settings.runOutTip, trends, "RRP_NeedsTrends");
        TickIf(listing, "RRP_RunOutRow", ref Settings.runOutRow, trends, "RRP_NeedsTrends");
        TickIf(listing, "RRP_SortByChange", ref Settings.sortByChange, trends, "RRP_NeedsTrends");
    }

    private static void TrendShows(Listing_Standard listing)
    {
        string? needs = SettingsActions.TrendShowsNeeds;
        Rect line = listing.GetRect(ButtonHeight);
        Rect name = new Rect(line.x, line.y, Mathf.Floor(line.width * 0.4f), line.height);
        GUI.color = needs == null ? Color.white : Color.gray;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(name, Translations.Of("RRP_TrendShows"));
        Text.Anchor = TextAnchor.UpperLeft;
        TooltipHandler.TipRegion(line, needs == null ? Translations.Tip("RRP_TrendShows") : Translations.Of(needs));
        if (Widgets.ButtonText(new Rect(name.xMax, line.y, line.xMax - name.xMax, line.height), SettingsActions.TrendShows, active: needs == null) && needs == null)
        {
            Look.OpenMenu(Translations.Of("RRP_TrendShows"), TrendsTex, SettingsActions.TrendChoices);
        }

        GUI.color = Color.white;
        listing.Gap(4f);
    }

    private static void NewResources(Listing_Standard listing)
    {
        Header(listing, NewTex, "RRP_SectionNew");
        Tick(listing, "RRP_NewMarks", ref Settings.newMarks);
        TickIf(listing, "RRP_BackInStock", ref Settings.backInStock, Settings.newMarks, "RRP_NeedsNewMarks");
        int hours = IntSlider(listing, "RRP_NewHours", Settings.newHours, ReadoutSettings.MinNewHours, ReadoutSettings.MaxNewHours, 1,
            Translations.Of("RRP_Hours", Settings.newHours), ReadoutSettings.UsualNewHours, Translations.Of("RRP_Hours", ReadoutSettings.UsualNewHours), Settings.newMarks ? null : "RRP_NeedsNewMarks");
        if (hours != Settings.newHours)
        {
            Settings.newHours = hours;
            Settings.Changed();
        }
    }

    private static void Stock(Listing_Standard listing)
    {
        Header(listing, StockTex, "RRP_SectionStock");
        Tick(listing, "RRP_LowStockAlertSetting", ref Settings.lowStockAlert);
        if (ResetButton(listing, Translations.Of("RRP_ClearMinimums", Settings.minimums.Count), Settings.minimums.Count > 0, "RRP_ClearMinimumsTip", "RRP_NothingToClear"))
        {
            Confirm("RRP_ClearMinimumsConfirm", SettingsActions.ClearMinimums);
        }
    }

    private static void Reset(Listing_Standard listing)
    {
        Header(listing, ResetTex, "RRP_SectionReset");
        foreach (ReadoutMode mode in SettingsActions.Modes)
        {
            if (ResetButton(listing, Translations.Of("RRP_ResetOrder", ReadoutPanel.ModeLabel(mode)), ReadoutMenu.HasOrder(mode), "RRP_ResetOrderTip", "RRP_NothingToReset"))
            {
                ReadoutMenu.ResetOrder(mode);
            }
        }

        if (ResetButton(listing, Translations.Of("RRP_ResetGroups"), SettingsActions.HasGroups, "RRP_ResetGroupsTip", "RRP_NothingToReset"))
        {
            Confirm("RRP_ResetGroupsConfirm", SettingsActions.ResetGroups);
        }

        if (ResetButton(listing, Translations.Of("RRP_ShowAllHiddenCount", Settings.hidden.Count), Settings.hidden.Count > 0, "RRP_ShowAllHiddenTip", "RRP_NothingToReset"))
        {
            SettingsActions.ShowAllHidden();
        }

        if (ResetButton(listing, Translations.Of("RRP_UnpinAll", Settings.pinned.Count), Settings.pinned.Count > 0, "RRP_UnpinAllTip", "RRP_NothingToReset"))
        {
            SettingsActions.UnpinAll();
        }

        if (ResetButton(listing, Translations.Of("RRP_ResetFamilies"), SettingsActions.FamiliesChanged(), "RRP_ResetFamiliesTip", "RRP_NothingToReset"))
        {
            SettingsActions.ResetFamilies();
        }
    }

    private static void Tick(Listing_Standard listing, string key, ref bool value)
    {
        bool before = value;
        listing.CheckboxLabeled(Translations.Of(key), ref value, Translations.Tip(key));
        if (before != value)
        {
            Settings.Changed();
        }
    }

    // A tick that needs another setting: greyed out and inert with a tooltip naming it when that is off.
    private static void TickIf(Listing_Standard listing, string key, ref bool value, bool enabled, string needs)
    {
        if (enabled)
        {
            Tick(listing, key, ref value);
            return;
        }

        Greyed(listing, key, value, Translations.Of(needs));
    }

    private static void Greyed(Listing_Standard listing, string key, bool value, string tip)
    {
        string label = Translations.Of(key);
        Rect line = listing.GetRect(Text.CalcHeight(label, listing.ColumnWidth));
        GUI.color = Color.gray;
        Widgets.CheckboxLabeled(line, label, ref value, disabled: true);
        GUI.color = Color.white;
        TooltipHandler.TipRegion(line, tip);
        listing.Gap(listing.verticalSpacing);
    }

    private static int IntSlider(Listing_Standard listing, string key, int value, int min, int max, int step, string text, int usual, string usualText, string? needs)
    {
        return Mathf.RoundToInt(Slider(listing, key, value, min, max, step, text, usual, usualText, needs));
    }

    // Name and value on one line with a reset to the usual value, the bar below; greyed out and inert while the setting named by needs is off.
    private static float Slider(Listing_Standard listing, string key, float value, float min, float max, float step, string text, float usual, string usualText, string? needs)
    {
        bool enabled = needs == null;
        Rect line = listing.GetRect(SliderLine);
        Rect reset = new Rect(line.xMax - SliderLine, line.y, SliderLine, SliderLine);
        Rect label = new Rect(line.x, line.y, reset.x - 6f - line.x, line.height);
        Rect bar = listing.GetRect(22f);
        listing.Gap(listing.verticalSpacing);
        GUI.color = enabled ? Color.white : Color.gray;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(label, Translations.Of(key));
        Text.Anchor = TextAnchor.MiddleRight;
        Widgets.Label(label, text);
        Text.Anchor = TextAnchor.UpperLeft;
        TooltipHandler.TipRegion(label, needs == null ? Translations.Tip(key) : Translations.Of(needs));
        float result = value;
        bool canReset = enabled && !Mathf.Approximately(value, usual);
        if (!canReset)
        {
            GUI.color = Color.gray;
            GUI.DrawTexture(reset.ContractedBy(4f), UsualTex);
            TooltipHandler.TipRegion(reset, Translations.Of("RRP_NothingToReset"));
        }
        else if (Widgets.ButtonImage(reset.ContractedBy(4f), UsualTex, true, Translations.Of("RRP_ResetToUsual", usualText)))
        {
            result = usual;
        }

        float slid = Widgets.HorizontalSlider(bar, Mathf.Clamp(value, min, max), min, max, middleAlignment: true);
        GUI.color = Color.white;
        if (enabled && slid != Mathf.Clamp(value, min, max))
        {
            result = Mathf.Clamp(Mathf.Round(slid / step) * step, min, max);
        }

        return result;
    }

    private static bool ResetButton(Listing_Standard listing, string label, bool any, string tipKey, string nothingKey)
    {
        Rect line = listing.GetRect(ButtonHeight);
        listing.Gap(4f);
        bool clicked = Widgets.ButtonText(line, label, active: any);
        TooltipHandler.TipRegion(line, Translations.Of(any ? tipKey : nothingKey));
        return clicked && any;
    }

    private static void Confirm(string key, Action act)
    {
        Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(Translations.Of(key), act, destructive: true));
    }

    private static string Percent(float value)
    {
        return Translations.Of("RRP_Percent", Mathf.RoundToInt(value));
    }
}
