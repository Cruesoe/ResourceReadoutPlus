using ResourceReadoutPlus.Ui;
using UIRethemed.Core;
using UnityEngine;

namespace ResourceReadoutPlusUIRethemed;

/// <summary>Hands a tooltip card's contents to Core's hover card.</summary>
public sealed class CoreTipCard : ICardContent
{
    public ITipCard? content;

    public float Width => content?.Width ?? 0f;

    public float Height(float width) => content?.Height(width) ?? 0f;

    public void Draw(Rect rect, float alpha, float age) => content?.Draw(rect, alpha);
}
