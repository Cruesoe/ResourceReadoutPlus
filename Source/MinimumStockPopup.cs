using ResourceReadoutPlus.Ui;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus;

[StaticConstructorOnStartup]
public class MinimumStockPopup : Popup
{
    private const float ButtonHeight = 32f;
    private const float FieldHeight = 30f;
    private const float HintHeight = 44f;
    private const int MostDigits = 7;
    private const string Field = "RRP_Minimum";

    private static readonly Texture2D MinimumTex = Icons.Get("warning");
    private static readonly Texture2D SetTex = Icons.Get("check");
    private static readonly Texture2D ClearTex = Icons.Get("x");

    private readonly string key;
    private readonly string title;
    private string buffer;

    public MinimumStockPopup(string key, string label)
    {
        this.key = key;
        title = "RRP_MinimumTitle".Translate(label);
        int current = ReadoutMod.Settings.minimums.TryGetValue(key, out int saved) ? saved : 0;
        buffer = current > 0 ? current.ToString() : "";
    }

    public override string Title => title;

    public override Texture? Icon => MinimumTex;

    public override Vector2 Size => new Vector2(380f, 220f);

    public override string Part => "Resource Readout+ minimum stock";

    public override void Draw(Rect body)
    {
        Rect hint = new Rect(body.x, body.y, body.width, HintHeight);
        Look.Label(hint, Translations.Of("RRP_MinimumHint"), TextAnchor.UpperLeft, Look.TextDim);

        Rect field = new Rect(body.x, hint.yMax + 4f, body.width, FieldHeight);
        if (Look.TextBox(field, ref buffer, Field, "0", MostDigits))
        {
            buffer = Digits(buffer);
        }

        if (Event.current.type == EventType.Repaint && GUI.GetNameOfFocusedControl() != Field && window != null)
        {
            UI.FocusControl(Field, window);
        }

        bool enter = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
        float half = (body.width - 10f) / 2f;
        Rect clear = new Rect(body.x, body.yMax - ButtonHeight, half, ButtonHeight);
        Rect set = new Rect(clear.xMax + 10f, clear.y, half, ButtonHeight);
        if (Look.Button(clear, Translations.Of("RRP_MinimumClear"), ClearTex, enabled: ReadoutMod.Settings.minimums.ContainsKey(key), tip: Translations.Of("RRP_MinimumClearTip")))
        {
            ReadoutMod.Settings.minimums.Remove(key);
            ReadoutMod.Settings.Changed();
            Close();
        }

        if (Look.Button(set, Translations.Of("RRP_MinimumSet"), SetTex) || enter)
        {
            int value = int.TryParse(buffer, out int typed) ? typed : 0;
            if (value > 0)
            {
                ReadoutMod.Settings.minimums[key] = value;
            }
            else
            {
                ReadoutMod.Settings.minimums.Remove(key);
            }

            ReadoutMod.Settings.Changed();
            if (enter)
            {
                Event.current.Use();
            }

            Close();
        }
    }

    private static string Digits(string text)
    {
        System.Text.StringBuilder digits = new System.Text.StringBuilder(text.Length);
        foreach (char c in text)
        {
            if (c >= '0' && c <= '9')
            {
                digits.Append(c);
            }
        }

        return digits.ToString();
    }
}
