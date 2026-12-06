using System;
using UnityEngine;

namespace ResourceReadoutPlus.Ui;

public sealed class OrderListSpec
{
    public Func<ReadoutUnit, string> label = unit => unit.label;
    public Func<ReadoutUnit, Texture?> icon = _ => null;
    public Func<ReadoutUnit, bool> hidden = _ => false;
    public Action<ReadoutUnit> toggleHidden = _ => { };
    public Func<ReadoutUnit, string> note = unit => unit.note;
}
