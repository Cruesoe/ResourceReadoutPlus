using ResourceReadoutPlus.Ui;
using UIRethemed.Core;
using UnityEngine;

namespace ResourceReadoutPlusUIRethemed;

/// <summary>Core's window around a popup.</summary>
public sealed class CorePopup : ThemedPopup, IPopupHost
{
    private readonly Popup popup;

    public CorePopup(Popup popup)
    {
        this.popup = popup;
        popup.window = this;
        if (popup.Dialog)
        {
            AsDialog();
            forcePause = false;
            absorbInputAroundWindow = popup.AbsorbInput;
        }
    }

    public Popup Popup => popup;

    public override Vector2 InitialSize => popup.Size;

    protected override string Part => popup.Part;

    protected override void Contents(Rect inRect)
    {
        popup.Draw(TitleBar(inRect, popup.Icon, popup.Title, null, null));
    }
}
