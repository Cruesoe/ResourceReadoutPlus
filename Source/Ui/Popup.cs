using UnityEngine;
using Verse;

namespace ResourceReadoutPlus.Ui;

/// <summary>A small titled window's contents; the look supplies the window around them.</summary>
public abstract class Popup
{
    // The window drawing this popup, set when it opens.
    public Window? window;

    public abstract string Title { get; }

    public abstract Texture? Icon { get; }

    public abstract Vector2 Size { get; }

    public abstract string Part { get; }

    // Dialogs sit above other windows and, unless AbsorbInput is false, block input around them.
    public virtual bool Dialog => true;

    public virtual bool AbsorbInput => Dialog;

    public abstract void Draw(Rect body);

    public void Close()
    {
        window?.Close();
    }
}
