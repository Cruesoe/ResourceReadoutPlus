using System;
using UnityEngine;

namespace ResourceReadoutPlus.Ui;

public sealed class MenuItem
{
    public string label = "";
    public Texture? icon;

    // A tick shows on and off; otherwise on marks the current choice.
    public bool tick;
    public bool on;
    public bool enabled = true;
    public string? tip;
    public Action? action;
}
