using UnityEngine;

namespace ResourceReadoutPlus.Ui;

/// <summary>Tooltip contents drawn by hand, such as a chart.</summary>
public interface ITipCard
{
    float Width { get; }

    float Height(float width);

    void Draw(Rect rect, float alpha);
}
