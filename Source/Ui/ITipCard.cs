using UnityEngine;

namespace ResourceReadoutPlus.Ui;

public interface ITipCard
{
    float Width { get; }

    float Height(float width);

    void Draw(Rect rect, float alpha);
}
