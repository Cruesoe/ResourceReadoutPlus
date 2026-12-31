using System;
using System.Collections.Generic;
using ResourceReadoutPlus;
using ResourceReadoutPlus.Ui;
using UIRethemed.Core;
using UnityEngine;
using Verse;
using CoreSearch = UIRethemed.Core.SearchField;
using CoreSidePanel = UIRethemed.Core.SidePanel;

namespace ResourceReadoutPlusUIRethemed;

[StaticConstructorOnStartup]
public sealed class CoreSkin : Skin
{
    private readonly CoreTipCard tipCard = new CoreTipCard();

    static CoreSkin()
    {
        try
        {
            Use(new CoreSkin());
            SettingsWindow.UseTheme(ReadoutMod.Instance);
        }
        catch (Exception exception)
        {
            FallBack(exception);
        }
    }

    public override float SurfaceAlpha
    {
        get => CoreWidgets.SurfaceAlpha;
        set => CoreWidgets.SurfaceAlpha = value;
    }

    public override bool HoldTips => CoreWidgets.HoldTips;

    public override Color TextBright => Theme.TextBright;
    public override Color TextDim => Theme.TextDim;
    public override Color TextFaint => Theme.TextFaint;
    public override Color BG => Theme.BG;
    public override Color BGDark => Theme.BGDark;
    public override Color BGLight => Theme.BGLight;
    public override Color HighlightGray => Theme.HighlightGray;
    public override Color HighlightBlue => Theme.HighlightBlue;
    public override Color HighlightYellow => Theme.HighlightYellow;

    public override Color ModColor(string key) => Theme.ModColor(ReadoutPanel.PackageId, key);

    public override float FoldedPanelWidth => CoreSidePanel.FoldedWidth;

    public override bool Draw(string part, Action draw)
    {
        Theme.BeginMod(ReadoutMod.Instance);
        try
        {
            return Failsafe.Run(part, draw);
        }
        finally
        {
            Theme.CloseScrolls();
            Theme.Reset();
            Theme.EndMod();
        }
    }

    public override bool Failed(string part) => Failsafe.Failed(part);

    public override void Later(Action action) => Failsafe.Later(action);

    public override void Reset() => Theme.Reset();

    public override void Fill(Rect rect, Color color) => Theme.Fill(rect, color);

    public override void RoundedFill(Rect rect, Color color) => Rounded.Fill(rect, color);

    public override void RoundedBorder(Rect rect, Color color) => Rounded.Border(rect, color);

    public override void Circle(Vector2 center, float radius, Color color) => Rounded.Circle(center, radius, color);

    public override void Segment(Vector2 a, Vector2 b, Color color, float width) => Beams.Stretch(a, b, color, color, width);

    public override void WindowBackground(Rect rect) => Rounded.WindowBackground(rect);

    public override void Divider(float x, float y, float width) => Theme.Divider(x, y, width);

    public override void Label(Rect rect, string? text, TextAnchor anchor, Color color) => Theme.Label(rect, text, anchor, color);

    public override void LabelTruncated(Rect rect, string text, TextAnchor anchor, Color color) => Theme.LabelTruncated(rect, text, anchor, color);

    public override void Line(Rect rect, string text, Color color, GameFont font, TextAnchor anchor) => CoreWidgets.Line(rect, text, color, font, anchor);

    public override float Width(string text) => CoreWidgets.Width(text);

    public override void DrawIcon(Rect rect, Texture icon) => CoreWidgets.DrawIcon(rect, icon);

    public override void DrawIcon(Rect rect, Texture icon, Color color) => CoreWidgets.DrawIcon(rect, icon, color);

    public override void DrawIcon(Rect rect, Texture icon, Color color, float size) => CoreWidgets.DrawIcon(rect, icon, color, size);

    public override Texture2D ExpandedTex => CoreWidgets.ExpandedTex;

    public override Texture2D CollapsedTex => CoreWidgets.CollapsedTex;

    public override Texture2D FoldTex => CoreSidePanel.FoldLeftTex;

    public override void TrendArrow(Rect rect, bool up, Color color) => CoreWidgets.TrendArrow(rect, up, color);

    public override float Hover(Rect rect, int salt, bool over) => ThemeMotion.Hover(rect, salt, over);

    public override void ListRow(Rect rect, bool selected, bool odd, Color accent) => CoreWidgets.ListRow(rect, selected, odd, accent);

    public override void Empty(Rect rect, string? text) => CoreWidgets.Empty(rect, text);

    public override bool IconButton(Rect rect, Texture icon, string tipTitle, string? tip = null, bool on = false, bool enabled = true)
    {
        return CoreWidgets.IconButton(rect, icon, tipTitle, tip, on, null, enabled);
    }

    public override bool Button(Rect rect, string label, Texture? icon = null, bool enabled = true, string? tip = null)
    {
        return CoreWidgets.Button(rect, label, icon, null, enabled, tip);
    }

    public override float ButtonWidth(string label, bool icon) => CoreWidgets.ButtonWidth(label, icon);

    public override Rect Panel(Rect rect, string title, Texture? icon) => CoreWidgets.Panel(rect, title, icon);

    public override Rect TitleBar(Rect rect, Texture? icon, string name, Action close) => CoreWidgets.TitleBar(rect, icon, name, float.MaxValue, close);

    public override bool TitleTool(Rect titleBar, ref float right, Texture icon, string? title, string? tip, bool on = false)
    {
        return CoreWidgets.TitleTool(titleBar, ref right, icon, title, tip, on);
    }

    public override bool SidePanel(Rect rect, string? title, Texture? icon, ref bool folded, out Rect inner, out Rect titleBar, out float toolsRight, float tools)
    {
        return CoreSidePanel.Begin(rect, title, icon, ref folded, CoreSidePanel.Side.Left, out inner, out titleBar, out toolsRight, tools: tools);
    }

    public override void TakeClicks(Rect rect) => CoreWidgets.TakeClicks(rect);

    public override Rect BeginScroll(Rect outRect, ref Vector2 scroll, float contentHeight) => Theme.BeginScroll(outRect, ref scroll, contentHeight);

    public override void EndScroll() => Theme.EndScroll();

    public override void CloseScrolls() => Theme.CloseScrolls();

    public override void SearchField(Rect rect, ref string text, string control, string? hint) => CoreSearch.Draw(rect, ref text, control, hint);

    public override void StopSearchOnClickAway() => CoreSearch.StopOnClickAway();

    public override bool TextBox(Rect rect, ref string text, string control, string? hint, int maxLength) => CoreSearch.TextBox(rect, ref text, control, hint, maxLength);

    public override void RowTip(Rect rect, Row row)
    {
        if (row.tipBody != null)
        {
            CoreWidgets.LazyTip(rect, row.tipTitle, row.tipBody);
        }
    }

    public override void CardTip(Rect rect, int id, string title, ITipCard content, string plainText)
    {
        tipCard.content = content;
        HoverCard.ContentRegion(rect, id, title, tipCard, plainText);
    }

    protected override void ChartBack(Rect rect) => Rounded.Fill(rect, Theme.BGDark);

    // Core's chart can only label whole numbers, so prices use this mod's own.
    public override void TrendChart(Rect rect, string title, Texture? icon, IList<int> ticks, IList<int> values, string none, bool prices)
    {
        if (prices)
        {
            base.TrendChart(rect, title, icon, ticks, values, none, prices);
            return;
        }

        TrendCard.Draw(rect, title, icon, Theme.HighlightBlue, Theme.TextBright, ticks, values, null, false, none);
    }

    public override void OpenMenu(string title, Texture? icon, Func<List<MenuSection>> sections)
    {
        Find.WindowStack.Add(new ChoiceMenu(title, icon, () => Choices(sections())));
    }

    public override bool MenuOpen => Find.WindowStack.IsOpen<ChoiceMenu>();

    public override IOrderList MakeOrderList(OrderListSpec spec) => new CoreOrderList(spec);

    public override void OpenPopup(Popup popup)
    {
        Find.WindowStack.Add(new CorePopup(popup));
    }

    public override void SettingsPage(Rect rect) => CoreSettingsPage.Draw(rect);

    public static List<ChoiceSection> Choices(List<MenuSection> sections)
    {
        List<ChoiceSection> choices = new List<ChoiceSection>(sections.Count);
        foreach (MenuSection section in sections)
        {
            ChoiceSection choice = new ChoiceSection { title = section.title };
            foreach (MenuItem item in section.items)
            {
                choice.items.Add(new ChoiceItem
                {
                    label = item.label,
                    icon = item.icon,
                    tick = item.tick,
                    on = item.on,
                    enabled = item.enabled,
                    tip = item.tip,
                    action = item.action,
                });
            }

            choices.Add(choice);
        }

        return choices;
    }
}
