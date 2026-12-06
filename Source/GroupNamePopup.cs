using System;
using ResourceReadoutPlus.Ui;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

[StaticConstructorOnStartup]
public class GroupNamePopup : Popup
{
    private const int MaxLength = 32;
    private const float ButtonHeight = 32f;
    private const float FieldHeight = 30f;
    private const string Field = "RRP_GroupName";

    private static readonly Texture2D FolderTex = Icons.Get("folder");
    private static readonly Texture2D OkTex = Icons.Get("check");

    private readonly string title;
    private readonly Action<string> accept;
    private string name;

    public GroupNamePopup(string title, string current, Action<string> accept)
    {
        this.title = title;
        this.accept = accept;
        name = current;
    }

    public override string Title => title;

    public override Texture? Icon => FolderTex;

    public override Vector2 Size => new Vector2(380f, 170f);

    public override string Part => "Resource Readout+ group name";

    public override void Draw(Rect body)
    {
        Rect field = new Rect(body.x, body.y, body.width, FieldHeight);
        Look.TextBox(field, ref name, Field, "", MaxLength);
        if (Event.current.type == EventType.Repaint && GUI.GetNameOfFocusedControl() != Field && window != null)
        {
            UI.FocusControl(Field, window);
        }

        bool enter = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
        Rect ok = new Rect(body.xMax - 140f, body.yMax - ButtonHeight, 140f, ButtonHeight);
        bool valid = !name.Trim().NullOrEmpty();
        if ((Look.Button(ok, Translations.Of("OK"), OkTex, enabled: valid) || enter) && valid)
        {
            accept(name.Trim());
            if (enter)
            {
                Event.current.Use();
            }

            Close();
        }
    }
}
