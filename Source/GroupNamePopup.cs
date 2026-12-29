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
    private const float IconCell = 36f;
    private const float IconSize = 20f;
    private const float IconGap = 4f;
    private const int IconColumns = 8;
    private const string Field = "RRP_GroupName";

    private static readonly Texture2D OkTex = Icons.Get("check");

    private readonly string title;
    private readonly Action<string, string> accept;
    private string name;
    private string icon;

    public GroupNamePopup(string title, string current, string icon, Action<string, string> accept)
    {
        this.title = title;
        this.accept = accept;
        name = current;
        this.icon = icon;
    }

    public override string Title => title;

    public override Texture? Icon => Icons.Get(icon);

    public override Vector2 Size => new Vector2(380f, 340f);

    public override string Part => "Resource Readout+ group name";

    public override void Draw(Rect body)
    {
        Rect field = new Rect(body.x, body.y, body.width, FieldHeight);
        Look.TextBox(field, ref name, Field, "", MaxLength);
        if (Event.current.type == EventType.Repaint && GUI.GetNameOfFocusedControl() != Field && window != null)
        {
            UI.FocusControl(Field, window);
        }

        IconGrid(new Rect(body.x, field.yMax + 10f, body.width, body.yMax - ButtonHeight - field.yMax - 20f));

        bool enter = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
        Rect ok = new Rect(body.xMax - 140f, body.yMax - ButtonHeight, 140f, ButtonHeight);
        bool valid = !name.Trim().NullOrEmpty();
        if ((Look.Button(ok, Translations.Of("OK"), OkTex, enabled: valid) || enter) && valid)
        {
            accept(name.Trim(), icon);
            if (enter)
            {
                Event.current.Use();
            }

            Close();
        }
    }

    private void IconGrid(Rect rect)
    {
        string[] choices = ReadoutGroups.IconChoices;
        int rows = (choices.Length + IconColumns - 1) / IconColumns;
        float step = Mathf.Min(IconCell + IconGap, (rect.width + IconGap) / IconColumns, (rect.height + IconGap) / rows);
        float left = rect.x + Mathf.Round((rect.width + IconGap - step * IconColumns) / 2f);
        for (int i = 0; i < choices.Length; i++)
        {
            Rect cell = new Rect(left + i % IconColumns * step, rect.y + i / IconColumns * step, step - IconGap, step - IconGap);
            bool chosen = choices[i] == icon;
            if (chosen)
            {
                Look.RoundedFill(cell, Look.Fade(Look.HighlightBlue, 0.25f));
                Look.RoundedBorder(cell, Look.HighlightBlue);
            }
            else if (Mouse.IsOver(cell))
            {
                Look.RoundedFill(cell, Look.Fade(Look.HighlightGray, 0.2f));
            }

            Look.DrawIcon(cell, Icons.Get(choices[i]), chosen ? Look.TextBright : Look.TextDim, IconSize);
            if (Widgets.ButtonInvisible(cell))
            {
                icon = choices[i];
            }
        }
    }
}
