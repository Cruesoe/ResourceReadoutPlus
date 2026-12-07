using System.Collections.Generic;
using UnityEngine;

namespace ResourceReadoutPlus.Ui;

/// <summary>A list the player reorders by dragging; Draw returns the new order after a drop, else null.</summary>
public interface IOrderList
{
    List<ReadoutUnit>? Draw(Rect rect, List<ReadoutUnit> units, ref Vector2 scroll);

    // The row under the mouse, or -1.
    int IndexAt(Rect rect, Vector2 mouse, Vector2 scroll, int count);
}
