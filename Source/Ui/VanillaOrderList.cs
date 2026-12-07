using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus.Ui;

/// <summary>The base game's look for a list reordered by dragging; window lifetime.</summary>
public sealed class VanillaOrderList : IOrderList
{
    private const float RowHeight = 30f;
    private const float StartDistance = 6f;

    private readonly OrderListSpec spec;
    private int pressed = -1;
    private Vector2 pressedAt;
    private bool dragging;

    public VanillaOrderList(OrderListSpec spec)
    {
        this.spec = spec;
    }

    public int IndexAt(Rect rect, Vector2 mouse, Vector2 scroll, int count)
    {
        int index = Mathf.FloorToInt((mouse.y - rect.y + scroll.y) / RowHeight);
        return index >= 0 && index < count ? index : -1;
    }

    public List<ReadoutUnit>? Draw(Rect rect, List<ReadoutUnit> units, ref Vector2 scroll)
    {
        Skin skin = Skin.Current;
        List<ReadoutUnit>? moved = null;
        Rect view = skin.BeginScroll(rect, ref scroll, units.Count * RowHeight);
        try
        {
            Event current = Event.current;
            for (int i = 0; i < units.Count; i++)
            {
                Rect row = new Rect(0f, i * RowHeight, view.width, RowHeight);
                if (row.yMax < scroll.y || row.y > scroll.y + rect.height)
                {
                    continue;
                }

                DrawRow(skin, row, i, units[i]);
                if (current.type == EventType.MouseDown && current.button == 0 && Mouse.IsOver(row))
                {
                    pressed = i;
                    pressedAt = current.mousePosition;
                    dragging = false;
                    current.Use();
                }
            }

            if (pressed >= 0)
            {
                if (current.type == EventType.MouseDrag)
                {
                    dragging |= (current.mousePosition - pressedAt).sqrMagnitude >= StartDistance * StartDistance;
                    current.Use();
                }
                else if (current.rawType == EventType.MouseUp)
                {
                    if (dragging && pressed < units.Count)
                    {
                        moved = Moved(units, pressed, Slot(units, current.mousePosition.y));
                    }

                    pressed = -1;
                    dragging = false;
                }
                else if (current.type == EventType.Repaint && dragging)
                {
                    skin.Fill(new Rect(0f, Slot(units, current.mousePosition.y) * RowHeight - 1f, view.width, 2f), skin.HighlightYellow);
                }
            }
        }
        finally
        {
            skin.EndScroll();
        }

        return moved;
    }

    private void DrawRow(Skin skin, Rect row, int index, ReadoutUnit unit)
    {
        skin.ListRow(row, dragging && index == pressed, index % 2 == 1, skin.HighlightGray);
        bool hidden = spec.hidden(unit);
        float alpha = hidden ? 0.45f : 1f;
        skin.DrawIcon(new Rect(row.x + 4f, row.y, 14f, row.height), TexButton.DragHash, skin.TextFaint, 14f);
        if (spec.icon(unit) is Texture icon)
        {
            GUI.color = new Color(1f, 1f, 1f, alpha);
            skin.DrawIcon(new Rect(row.x + 22f, Mathf.Round(row.center.y - 11f), 22f, 22f), icon);
            GUI.color = Color.white;
        }

        Rect eye = new Rect(row.xMax - 28f, Mathf.Round(row.center.y - 13f), 26f, 26f);
        string label = spec.label(unit);
        float labelWidth = Mathf.Min(skin.Width(label) + 4f, (row.width - 80f) * 0.6f);
        skin.Line(new Rect(row.x + 50f, row.y, labelWidth, row.height), label, Skin.Fade(skin.TextBright, alpha), GameFont.Small, TextAnchor.MiddleLeft);
        skin.Line(new Rect(row.x + 58f + labelWidth, row.y, eye.x - row.x - 66f - labelWidth, row.height), spec.note(unit), skin.TextFaint, GameFont.Small, TextAnchor.MiddleLeft);
        if (skin.IconButton(eye, Icons.Get(hidden ? "eye-slash" : "eye"), Translations.Of(hidden ? "RRP_Show" : "RRP_Hide"), Translations.Of("RRP_ShowHideTip")))
        {
            spec.toggleHidden(unit);
        }
    }

    private static int Slot(List<ReadoutUnit> units, float y)
    {
        return Mathf.Clamp(Mathf.RoundToInt(y / RowHeight), 0, units.Count);
    }

    private static List<ReadoutUnit>? Moved(List<ReadoutUnit> units, int from, int slot)
    {
        if (slot == from || slot == from + 1)
        {
            return null;
        }

        List<ReadoutUnit> order = new List<ReadoutUnit>(units);
        ReadoutUnit unit = order[from];
        order.RemoveAt(from);
        order.Insert(slot > from ? slot - 1 : slot, unit);
        return order;
    }
}
