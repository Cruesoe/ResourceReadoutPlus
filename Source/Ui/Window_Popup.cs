using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus.Ui;

/// <summary>The base game's window around a popup.</summary>
public class Window_Popup : Window, IPopupHost
{
    private const float TitleHeight = 36f;

    private readonly Popup popup;
    private readonly Action draw;
    private Rect inner;

    public Window_Popup(Popup popup)
    {
        this.popup = popup;
        popup.window = this;
        draw = DrawContents;
        doCloseX = true;
        draggable = true;
        forcePause = false;
        preventCameraMotion = false;
        closeOnClickedOutside = true;
        absorbInputAroundWindow = popup.AbsorbInput;
        layer = popup.Dialog ? WindowLayer.Dialog : WindowLayer.Super;
        soundAppear = SoundDefOf.InfoCard_Open;
        soundClose = SoundDefOf.InfoCard_Close;
    }

    public Popup Popup => popup;

    public override Vector2 InitialSize => popup.Size;

    public override void DoWindowContents(Rect inRect)
    {
        inner = inRect;
        if (!Skin.Current.Draw(popup.Part, draw))
        {
            Close(doCloseSound: false);
        }
    }

    private void DrawContents()
    {
        Rect title = new Rect(inner.x, inner.y, inner.width - 30f, TitleHeight);
        float x = title.x;
        if (popup.Icon != null)
        {
            GUI.DrawTexture(new Rect(x, Mathf.Round(title.center.y - 12f), 24f, 24f), popup.Icon, ScaleMode.ScaleToFit);
            x += 32f;
        }

        Text.Font = GameFont.Medium;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(new Rect(x, title.y, title.xMax - x, title.height), popup.Title);
        Skin.Current.Reset();
        popup.Draw(new Rect(inner.x, title.yMax + 8f, inner.width, inner.height - TitleHeight - 8f));
    }
}
