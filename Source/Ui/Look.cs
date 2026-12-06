using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus.Ui;

/// <summary>Draws through the current skin.</summary>
public static class Look
{
    private static Skin S => Skin.Current;

    public static Color TextBright => S.TextBright;
    public static Color TextDim => S.TextDim;
    public static Color TextFaint => S.TextFaint;
    public static Color BG => S.BG;
    public static Color BGDark => S.BGDark;
    public static Color BGLight => S.BGLight;
    public static Color HighlightGray => S.HighlightGray;
    public static Color HighlightBlue => S.HighlightBlue;
    public static Color HighlightYellow => S.HighlightYellow;
    public static Texture2D ExpandedTex => S.ExpandedTex;
    public static Texture2D CollapsedTex => S.CollapsedTex;
    public static Texture2D FoldTex => S.FoldTex;
    public static float FoldedPanelWidth => S.FoldedPanelWidth;
    public static bool HoldTips => S.HoldTips;
    public static bool MenuOpen => S.MenuOpen;
    public static bool PopupOpen => S.PopupOpen;

    public static float SurfaceAlpha
    {
        get => S.SurfaceAlpha;
        set => S.SurfaceAlpha = value;
    }

    public static Color ModColor(string key) => S.ModColor(key);

    public static Color Fade(Color color, float alpha) => Skin.Fade(color, alpha);

    // A themed draw that fails switches to the base game's look for the session.
    public static bool Draw(string part, Action draw)
    {
        if (!Skin.Themed)
        {
            return S.Draw(part, draw);
        }

        try
        {
            if (S.Draw(part, draw))
            {
                return true;
            }

            Skin.FallBack(null);
        }
        catch (Exception exception)
        {
            Skin.FallBack(exception);
        }

        return false;
    }

    public static bool Failed(string part)
    {
        if (Skin.Themed)
        {
            try
            {
                if (S.Failed(part))
                {
                    Skin.FallBack(null);
                }
            }
            catch (Exception exception)
            {
                Skin.FallBack(exception);
            }
        }

        return S.Failed(part);
    }

    public static void Later(Action action) => S.Later(action);

    public static void Fill(Rect rect, Color color) => S.Fill(rect, color);

    public static void RoundedFill(Rect rect, Color color) => S.RoundedFill(rect, color);

    public static void RoundedBorder(Rect rect, Color color) => S.RoundedBorder(rect, color);

    public static void Circle(Vector2 center, float radius, Color color) => S.Circle(center, radius, color);

    public static void Segment(Vector2 a, Vector2 b, Color color, float width) => S.Segment(a, b, color, width);

    public static void WindowBackground(Rect rect) => S.WindowBackground(rect);

    public static void Divider(float x, float y, float width) => S.Divider(x, y, width);

    public static void Label(Rect rect, string? text, TextAnchor anchor, Color color) => S.Label(rect, text, anchor, color);

    public static void LabelTruncated(Rect rect, string text, TextAnchor anchor, Color color) => S.LabelTruncated(rect, text, anchor, color);

    public static void Line(Rect rect, string text, Color color, GameFont font = GameFont.Small, TextAnchor anchor = TextAnchor.MiddleLeft) => S.Line(rect, text, color, font, anchor);

    public static float Width(string text) => S.Width(text);

    public static void DrawIcon(Rect rect, Texture icon) => S.DrawIcon(rect, icon);

    public static void DrawIcon(Rect rect, Texture icon, Color color) => S.DrawIcon(rect, icon, color);

    public static void DrawIcon(Rect rect, Texture icon, Color color, float size) => S.DrawIcon(rect, icon, color, size);

    public static void TrendArrow(Rect rect, bool up, Color color) => S.TrendArrow(rect, up, color);

    public static float Hover(Rect rect, int salt, bool over) => S.Hover(rect, salt, over);

    public static void ListRow(Rect rect, bool selected, bool odd, Color accent) => S.ListRow(rect, selected, odd, accent);

    public static void Empty(Rect rect, string? text) => S.Empty(rect, text);

    public static bool IconButton(Rect rect, Texture icon, string tipTitle, string? tip = null, bool on = false, bool enabled = true) => S.IconButton(rect, icon, tipTitle, tip, on, enabled);

    public static bool Button(Rect rect, string label, Texture? icon = null, bool enabled = true, string? tip = null) => S.Button(rect, label, icon, enabled, tip);

    public static float ButtonWidth(string label, bool icon) => S.ButtonWidth(label, icon);

    public static Rect Panel(Rect rect, string title, Texture? icon) => S.Panel(rect, title, icon);

    public static Rect TitleBar(Rect rect, Texture? icon, string name, Action close) => S.TitleBar(rect, icon, name, close);

    public static bool TitleTool(Rect titleBar, ref float right, Texture icon, string? title, string? tip, bool on = false) => S.TitleTool(titleBar, ref right, icon, title, tip, on);

    public static bool SidePanel(Rect rect, string? title, Texture? icon, ref bool folded, out Rect inner, out Rect titleBar, out float toolsRight, float tools) =>
        S.SidePanel(rect, title, icon, ref folded, out inner, out titleBar, out toolsRight, tools);

    public static void TakeClicks(Rect rect) => S.TakeClicks(rect);

    public static Rect BeginScroll(Rect outRect, ref Vector2 scroll, float contentHeight) => S.BeginScroll(outRect, ref scroll, contentHeight);

    public static void EndScroll() => S.EndScroll();

    public static void SearchField(Rect rect, ref string text, string control, string? hint) => S.SearchField(rect, ref text, control, hint);

    public static void StopSearchOnClickAway() => S.StopSearchOnClickAway();

    public static bool TextBox(Rect rect, ref string text, string control, string? hint, int maxLength) => S.TextBox(rect, ref text, control, hint, maxLength);

    public static void RowTip(Rect rect, Row row) => S.RowTip(rect, row);

    public static void CardTip(Rect rect, int id, string title, ITipCard card, string plainText) => S.CardTip(rect, id, title, card, plainText);

    public static void TrendChart(Rect rect, string title, Texture? icon, IList<int> ticks, IList<int> values, string none) => S.TrendChart(rect, title, icon, ticks, values, none);

    public static void OpenMenu(string title, Texture? icon, Func<List<MenuSection>> sections) => S.OpenMenu(title, icon, sections);

    public static IOrderList MakeOrderList(OrderListSpec spec) => S.MakeOrderList(spec);

    public static void OpenPopup(Popup popup) => S.OpenPopup(popup);
}
