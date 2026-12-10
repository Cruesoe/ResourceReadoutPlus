using ResourceReadoutPlus.Ui;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

public static partial class ReadoutPanel
{
    private const float Indent = 10f;
    private const float CaretWidth = 12f;
    private const float IconSize = 20f;
    private const float ArrowWidth = 10f;

    private static Color LowColor => Look.ModColor("Low");
    private static Color RisingColor => Look.ModColor("Rising");
    private static Color FallingColor => Look.ModColor("Falling");
    private static Color NewColor => Look.ModColor("New");

    private static readonly Texture2D NewTex = Icons.Get("sparkle");
    private static readonly Texture2D BackTex = Icons.Get("arrow-counter-clockwise");

    private static void DrawRow(Row row, Rect rect, int index)
    {
        bool faded = dragging && pressRow != null && row.key == pressRow.key;
        if (faded)
        {
            GUI.color = new Color(1f, 1f, 1f, 0.4f);
        }

        Rect inner = rect;
        inner.xMin += row.depth * Indent;
        switch (row.kind)
        {
            case RowKind.Group:
            case RowKind.Category:
                DrawHeader(row, inner);
                break;
            default:
                DrawThing(row, inner, index);
                break;
        }

        GUI.color = Color.white;
        if (row.pinnedEnd)
        {
            Look.Divider(rect.x + 4f, rect.yMax - 1f, rect.width - 8f);
        }

        if (!dragging && interactive && row.tipBody != null)
        {
            if (Settings.hoverChart && Settings.trends)
            {
                ResourceTipCard.Region(rect, row);
            }
            else
            {
                Look.RowTip(rect, row);
            }
        }
    }

    private const int HeaderSalt = 52611;
    private const int ThingSalt = 52612;

    private static void DrawHeader(Row row, Rect rect)
    {
        float opacity = Opacity;
        float hover = Look.Hover(rect, HeaderSalt, interactive && Mouse.IsOver(rect));
        Look.RoundedFill(rect, Look.Fade(Look.BG, opacity));
        Look.RoundedBorder(rect, Look.Fade(Color.Lerp(Color.Lerp(Look.BGDark, Look.HighlightGray, 0.35f), Look.HighlightGray, hover * 0.5f), opacity));
        if (hover > 0f)
        {
            Look.RoundedFill(rect.ContractedBy(2f), new Color(1f, 1f, 1f, 0.06f * hover));
        }

        Look.DrawIcon(new Rect(rect.x + 6f, rect.y, 12f, rect.height), row.open ? Look.ExpandedTex : Look.CollapsedTex, Color.Lerp(Look.TextFaint, Look.TextBright, hover), 12f);
        if (row.low)
        {
            Look.RoundedFill(rect.ContractedBy(1f), Look.Fade(LowColor, 0.18f));
        }

        Rect icon = new Rect(rect.x + 20f, Mathf.Round(rect.center.y - 8f), 16f, 16f);
        if (row.icon != null)
        {
            if (row.kind == RowKind.Group)
            {
                Look.DrawIcon(icon, row.icon, Look.TextDim);
            }
            else
            {
                GUI.DrawTexture(icon, row.icon);
            }
        }

        float countRight = rect.xMax - 4f - (Settings.trends ? ArrowWidth : 0f);
        DrawCount(row, rect, countRight, out float countLeft);
        countLeft = DrawExtras(row, rect, countLeft);
        if (Settings.showNames)
        {
            float nameLeft = icon.xMax + 6f;
            Look.LabelTruncated(new Rect(nameLeft, rect.y, countLeft - 4f - nameLeft, rect.height), row.label, TextAnchor.MiddleLeft, Look.TextBright);
        }
    }

    private static void DrawThing(Row row, Rect rect, int index)
    {
        float opacity = Opacity;
        float hover = Look.Hover(rect, ThingSalt, interactive && Mouse.IsOver(rect));
        Color fill = index % 2 == 1 ? Color.Lerp(Look.BG, Look.BGDark, 0.5f) : Look.BG;
        Look.RoundedFill(rect, Look.Fade(fill, opacity));
        if (hover > 0f)
        {
            Look.RoundedFill(rect, new Color(1f, 1f, 1f, 0.05f * hover));
        }

        if (row.low)
        {
            Look.RoundedFill(rect.ContractedBy(1f), Look.Fade(LowColor, 0.18f));
        }
        else if (row.mark != ResourceDiscoveries.None)
        {
            Look.RoundedFill(rect.ContractedBy(1f), Look.Fade(NewColor, 0.16f));
        }

        if (row.kind == RowKind.Family)
        {
            Rect caret = new Rect(rect.x + 2f, rect.y, CaretWidth, rect.height);
            Look.DrawIcon(caret, row.open ? Look.ExpandedTex : Look.CollapsedTex, Look.TextDim, 10f);
        }

        Rect icon = new Rect(rect.x + 2f + CaretWidth, Mathf.Round(rect.center.y - IconSize / 2f), IconSize, IconSize);
        if (row.def != null)
        {
            Widgets.ThingIcon(icon, row.def);
            GUI.color = Color.white;
        }

        if (row.mark != ResourceDiscoveries.None)
        {
            Rect badge = new Rect(icon.xMax - 8f, icon.y - 3f, 12f, 12f);
            Look.DrawIcon(badge, row.mark == ResourceDiscoveries.New ? NewTex : BackTex, NewColor, 12f);
        }

        float countRight = rect.xMax - 4f - (Settings.trends ? ArrowWidth : 0f);
        DrawCount(row, rect, countRight, out float countLeft);
        countLeft = DrawExtras(row, rect, countLeft);
        if (Settings.showNames)
        {
            float nameLeft = icon.xMax + 5f;
            Look.LabelTruncated(new Rect(nameLeft, rect.y, countLeft - 4f - nameLeft, rect.height), row.label, TextAnchor.MiddleLeft, Look.TextBright);
        }

        if (row.trend != 0)
        {
            Rect marker = new Rect(rect.xMax - 4f - ArrowWidth + 1f, Mathf.Round(rect.center.y - 4f), 8f, 8f);
            Look.TrendArrow(marker, row.trend > 0, row.trend > 0 ? RisingColor : FallingColor);
        }
    }

    // Left of the count: the run-out estimate, and a dot when something inside a header or family is new. Returns the new left edge.
    private static float DrawExtras(Row row, Rect rect, float left)
    {
        if (row.runOutText != null)
        {
            if (row.runOutWidth < 0f)
            {
                row.runOutWidth = Look.Width(row.runOutText) + 2f;
            }

            left -= row.runOutWidth + 4f;
            Look.Line(new Rect(left, rect.y, row.runOutWidth, rect.height), row.runOutText, FallingColor, GameFont.Small, TextAnchor.MiddleRight);
        }

        if (row.marked && row.kind != RowKind.Item)
        {
            left -= 10f;
            Look.Circle(new Vector2(left + 3f, rect.center.y), 3f, NewColor);
        }

        return left;
    }

    // Draws the count right-aligned at countRight; countLeft is where it starts.
    private static void DrawCount(Row row, Rect rect, float countRight, out float countLeft)
    {
        if (row.countWidth < 0f)
        {
            row.countWidth = Look.Width(row.countText) + 2f;
        }

        countLeft = countRight - row.countWidth;
        Look.Line(new Rect(countLeft, rect.y, row.countWidth, rect.height), row.countText, row.low ? LowColor : row.debt > 0 && row.count <= row.debt ? Look.HighlightYellow : Look.TextBright, GameFont.Small, TextAnchor.MiddleRight);
    }
}
