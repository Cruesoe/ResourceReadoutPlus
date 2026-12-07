using ResourceReadoutPlus.Ui;
using UIRethemed.Core;
using UnityEngine;

namespace ResourceReadoutPlusUIRethemed;

public sealed class CorePopup : ThemedPopup, IPopupHost
{
    private readonly Popup popup;

    public CorePopup(Popup popup)
    {
        this.popup = popup;
        popup.window = this;
        closeOnAccept = false;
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
