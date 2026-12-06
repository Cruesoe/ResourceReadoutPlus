using System.Collections.Generic;
using ResourceReadoutPlus;
using ResourceReadoutPlus.Ui;
using UIRethemed.Core;
using UnityEngine;

namespace ResourceReadoutPlusUIRethemed;

/// <summary>Core's list reordered by dragging; window lifetime.</summary>
public sealed class CoreOrderList : IOrderList
{
    private const float Step = OrderList<ReadoutUnit>.RowHeight + OrderList<ReadoutUnit>.RowGap;

    private readonly OrderList<ReadoutUnit> list;

    public CoreOrderList(OrderListSpec spec)
    {
        list = new OrderList<ReadoutUnit>(spec.label, spec.icon)
        {
            Hidden = spec.hidden,
            ToggleHidden = spec.toggleHidden,
            Note = spec.note,
            IconAsIs = unit => true,
        };
    }

    public List<ReadoutUnit>? Draw(Rect rect, List<ReadoutUnit> units, ref Vector2 scroll) => list.Draw(rect, units, ref scroll);

    // Rows sit RowHeight apart with RowGap between, inside the list's Padding.
    public int IndexAt(Rect rect, Vector2 mouse, Vector2 scroll, int count)
    {
        float y = mouse.y - rect.y - OrderList<ReadoutUnit>.Padding + scroll.y;
        int index = Mathf.FloorToInt(y / Step);
        return index >= 0 && index < count && y - index * Step < OrderList<ReadoutUnit>.RowHeight ? index : -1;
    }
}
