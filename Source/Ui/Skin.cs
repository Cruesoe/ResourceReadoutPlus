using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ResourceReadoutPlus.Ui;

/// <summary>The base game's look; the UI Rethemed add-on replaces Current with its own skin when Core is active.</summary>
public class Skin
{
    private const float FoldedWidth = 34f;
    private const float TitleHeight = 30f;
    private const float ToolSize = 24f;
    private const float TipDelay = 0.3f;

    private static readonly Skin Vanilla = new Skin();

    private static readonly Color PanelColor = new Color(0.11f, 0.12f, 0.13f, 0.9f);
    private static readonly Color PanelEdge = new Color(1f, 1f, 1f, 0.15f);
    private static readonly Color LowColor = new Color(0.9f, 0.35f, 0.3f);
    private static readonly Color RisingColor = new Color(0.5f, 0.85f, 0.5f);
    private static readonly Color FallingColor = new Color(1f, 0.8f, 0.35f);
    private static readonly Color NewColor = new Color(0.45f, 0.7f, 1f);

    public static Skin Current { get; private set; } = Vanilla;

    public static bool Themed => Current != Vanilla;

    public static void Use(Skin skin) => Current = skin;

    public static void FallBack(Exception? cause)
    {
        if (Current == Vanilla)
        {
            return;
        }

        Current = Vanilla;
        Log.Warning("[Resource Readout+] UI Rethemed look failed; using the base game's look for this session." + (cause == null ? "" : " " + cause));
    }

    // Session lifetime: parts that threw, which stay off; actions queued while drawing, run once the outermost draw ends.
    private readonly HashSet<string> failed = new HashSet<string>();
    private readonly List<Action> later = new List<Action>();
    private int running;
    private int scrolls;

    // Session lifetime: truncated labels by text and width, and joined tooltips by title and body.
    private readonly Dictionary<(string, int), string> truncated = new Dictionary<(string, int), string>();
    private readonly Dictionary<(string, string?), string> joinedTips = new Dictionary<(string, string?), string>();

    // The tooltip card hovered, since when, the last frame it was hovered, and what it shows.
    private int cardId;
    private float cardSince;
    private int cardFrame = -10;
    private string cardTitle = "";
    private ITipCard? card;
    private Rect cardWindow;
    private readonly Action drawCard;

    // The chart's value labels, rebuilt when its range changes.
    private int chartLow = int.MinValue;
    private int chartHigh = int.MinValue;
    private string chartLowText = "";
    private string chartHighText = "";

    public Skin()
    {
        drawCard = DrawCard;
    }

    public virtual float SurfaceAlpha { get; set; } = 1f;

    public virtual bool HoldTips => false;

    public virtual Color TextBright => Color.white;
    public virtual Color TextDim => new Color(0.7f, 0.7f, 0.7f);
    public virtual Color TextFaint => new Color(1f, 1f, 1f, 0.4f);
    public virtual Color BG => new Color(0.13f, 0.13f, 0.14f, 0.8f);
    public virtual Color BGDark => new Color(0.08f, 0.08f, 0.09f, 0.85f);
    public virtual Color BGLight => new Color(0.18f, 0.19f, 0.2f, 0.8f);
    public virtual Color HighlightGray => new Color(0.6f, 0.6f, 0.6f);
    public virtual Color HighlightBlue => new Color(0.45f, 0.65f, 1f);
    public virtual Color HighlightYellow => new Color(1f, 0.85f, 0.4f);

    // The readout's own colors: Low, Rising, Falling and New.
    public virtual Color ModColor(string key)
    {
        return key switch
        {
            "Low" => LowColor,
            "Rising" => RisingColor,
            "Falling" => FallingColor,
            _ => NewColor,
        };
    }

    public virtual float FoldedPanelWidth => FoldedWidth;

    public static Color Fade(Color color, float alpha) => new Color(color.r, color.g, color.b, color.a * alpha);

    // True when the draw finished without a problem; a part that threw is off for the session.
    public virtual bool Draw(string part, Action draw)
    {
        running++;
        bool ok = true;
        try
        {
            draw();
        }
        catch (Exception exception)
        {
            ok = false;
            if (failed.Add(part))
            {
                Log.Error($"[Resource Readout+] {part} failed and is off for this session.\n{exception}");
            }
        }
        finally
        {
            CloseScrolls();
            Reset();
            running--;
        }

        if (running == 0)
        {
            RunLater();
        }

        return ok;
    }

    public virtual bool Failed(string part) => failed.Contains(part);

    public virtual void Later(Action action)
    {
        if (running > 0)
        {
            later.Add(action);
        }
        else
        {
            action();
        }
    }

    private void RunLater()
    {
        for (int i = 0; i < later.Count; i++)
        {
            later[i]();
        }

        later.Clear();
    }

    public virtual void Reset()
    {
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.UpperLeft;
        Text.WordWrap = true;
        GUI.color = Color.white;
    }

    public virtual void Fill(Rect rect, Color color) => Widgets.DrawBoxSolid(rect, color);

    public virtual void RoundedFill(Rect rect, Color color) => Widgets.DrawBoxSolid(rect, color);

    public virtual void RoundedBorder(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        Widgets.DrawBox(rect);
        GUI.color = old;
    }

    public virtual void Circle(Vector2 center, float radius, Color color)
    {
        Widgets.DrawBoxSolid(new Rect(center.x - radius, center.y - radius, radius * 2f, radius * 2f), color);
    }

    public virtual void Segment(Vector2 a, Vector2 b, Color color, float width) => Widgets.DrawLine(a, b, color, width);

    public virtual void WindowBackground(Rect rect) => Widgets.DrawWindowBackground(rect);

    public virtual void Divider(float x, float y, float width)
    {
        Widgets.DrawBoxSolid(new Rect(x, y, width, 1f), new Color(1f, 1f, 1f, 0.2f));
    }

    public virtual void Label(Rect rect, string? text, TextAnchor anchor, Color color)
    {
        Text.Font = GameFont.Small;
        Text.Anchor = anchor;
        Color old = GUI.color;
        GUI.color = color;
        Widgets.Label(rect, text ?? "");
        GUI.color = old;
        Text.Anchor = TextAnchor.UpperLeft;
    }

    public virtual void LabelTruncated(Rect rect, string text, TextAnchor anchor, Color color)
    {
        Text.Font = GameFont.Small;
        bool wrap = Text.WordWrap;
        Text.WordWrap = false;
        Label(rect, Truncate(text, rect.width), anchor, color);
        Text.WordWrap = wrap;
    }

    private string Truncate(string text, float width)
    {
        (string, int) key = (text, Mathf.RoundToInt(width));
        if (!truncated.TryGetValue(key, out string? shown))
        {
            shown = text.Truncate(width);
            truncated[key] = shown;
        }

        return shown;
    }

    public virtual void Line(Rect rect, string text, Color color, GameFont font, TextAnchor anchor)
    {
        Text.Font = font;
        bool wrap = Text.WordWrap;
        Text.WordWrap = false;
        Text.Anchor = anchor;
        Color old = GUI.color;
        GUI.color = color;
        Widgets.Label(rect, text);
        GUI.color = old;
        Text.Anchor = TextAnchor.UpperLeft;
        Text.WordWrap = wrap;
        Text.Font = GameFont.Small;
    }

    public virtual float Width(string text)
    {
        Text.Font = GameFont.Small;
        return Text.CalcSize(text).x;
    }

    public virtual void DrawIcon(Rect rect, Texture icon) => GUI.DrawTexture(rect, icon, ScaleMode.ScaleToFit);

    public virtual void DrawIcon(Rect rect, Texture icon, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, icon, ScaleMode.ScaleToFit);
        GUI.color = old;
    }

    public virtual void DrawIcon(Rect rect, Texture icon, Color color, float size)
    {
        DrawIcon(new Rect(Mathf.Round(rect.center.x - size / 2f), Mathf.Round(rect.center.y - size / 2f), size, size), icon, color);
    }

    public virtual Texture2D ExpandedTex => Icons.Get("caret-down");

    public virtual Texture2D CollapsedTex => Icons.Get("caret-right");

    public virtual Texture2D FoldTex => Icons.Get("caret-left");

    public virtual void TrendArrow(Rect rect, bool up, Color color)
    {
        DrawIcon(rect, Icons.Get(up ? "arrow-up" : "arrow-down"), color);
    }

    // How far the mouse is into hovering, 0 to 1.
    public virtual float Hover(Rect rect, int salt, bool over) => over ? 1f : 0f;

    public virtual void ListRow(Rect rect, bool selected, bool odd, Color accent)
    {
        if (odd)
        {
            Widgets.DrawLightHighlight(rect);
        }

        if (selected)
        {
            Widgets.DrawBoxSolid(rect, Fade(accent, 0.25f));
        }

        Widgets.DrawHighlightIfMouseover(rect);
    }

    public virtual void Empty(Rect rect, string? text)
    {
        Text.WordWrap = true;
        Label(rect, text, TextAnchor.MiddleCenter, TextDim);
    }

    public virtual bool IconButton(Rect rect, Texture icon, string tipTitle, string? tip = null, bool on = false, bool enabled = true)
    {
        if (on)
        {
            Widgets.DrawBoxSolid(rect, Fade(HighlightBlue, 0.25f));
        }

        if (Mouse.IsOver(rect))
        {
            TooltipHandler.TipRegion(rect, Join(tipTitle, tip));
            if (enabled)
            {
                Widgets.DrawHighlight(rect);
            }
        }

        DrawIcon(rect, icon, enabled ? Color.white : TextFaint, Mathf.Min(16f, rect.height - 4f));
        return enabled && Widgets.ButtonInvisible(rect);
    }

    public virtual bool Button(Rect rect, string label, Texture? icon = null, bool enabled = true, string? tip = null)
    {
        if (tip != null && Mouse.IsOver(rect))
        {
            TooltipHandler.TipRegion(rect, tip);
        }

        return Widgets.ButtonText(rect, label, active: enabled) && enabled;
    }

    public virtual float ButtonWidth(string label, bool icon) => Width(label) + 24f;

    // A titled box; returns the room inside it.
    public virtual Rect Panel(Rect rect, string title, Texture? icon)
    {
        Widgets.DrawMenuSection(rect);
        Rect bar = new Rect(rect.x, rect.y, rect.width, TitleHeight);
        float x = bar.x + 8f;
        if (icon != null)
        {
            DrawIcon(new Rect(x, Mathf.Round(bar.center.y - 8f), 16f, 16f), icon, TextDim);
            x += 22f;
        }

        LabelTruncated(new Rect(x, bar.y, bar.xMax - x - 6f, bar.height), title, TextAnchor.MiddleLeft, TextBright);
        return new Rect(rect.x + 6f, bar.yMax + 2f, rect.width - 12f, rect.height - TitleHeight - 8f);
    }

    // A window's title with its close button; returns the room left on the bar.
    public virtual Rect TitleBar(Rect rect, Texture? icon, string name, Action close)
    {
        float x = rect.x + 4f;
        if (icon != null)
        {
            DrawIcon(new Rect(x, Mathf.Round(rect.center.y - 12f), 24f, 24f), icon);
            x += 32f;
        }

        Rect closeRect = new Rect(rect.xMax - 26f, Mathf.Round(rect.center.y - 11f), 22f, 22f);
        Text.Font = GameFont.Medium;
        Text.Anchor = TextAnchor.MiddleLeft;
        Widgets.Label(new Rect(x, rect.y, closeRect.x - 8f - x, rect.height), name);
        Reset();
        if (Widgets.ButtonImage(closeRect, TexButton.CloseXSmall))
        {
            Later(close);
        }

        return new Rect(x, rect.y, closeRect.x - 8f - x, rect.height);
    }

    // A button on a title bar, placed leftwards from right.
    public virtual bool TitleTool(Rect titleBar, ref float right, Texture icon, string? title, string? tip, bool on = false)
    {
        Rect rect = new Rect(right - ToolSize, Mathf.Round(titleBar.center.y - ToolSize / 2f), ToolSize, ToolSize);
        right -= ToolSize + 4f;
        return IconButton(rect, icon, title ?? "", tip, on);
    }

    // A panel that folds to a strip on its side; false when folded, with nothing to draw inside.
    public virtual bool SidePanel(Rect rect, string? title, Texture? icon, ref bool folded, out Rect inner, out Rect titleBar, out float toolsRight, float tools)
    {
        Widgets.DrawBoxSolid(rect, Fade(PanelColor, SurfaceAlpha));
        RoundedBorder(rect, Fade(PanelEdge, SurfaceAlpha));
        titleBar = new Rect(rect.x, rect.y, rect.width, TitleHeight);
        if (folded)
        {
            inner = default;
            toolsRight = titleBar.xMax;
            if (icon != null)
            {
                DrawIcon(titleBar, icon, TextDim, 16f);
            }

            DrawIcon(new Rect(rect.x, titleBar.yMax + 6f, rect.width, 20f), CollapsedTex, TextDim, 14f);
            if (Mouse.IsOver(rect))
            {
                Widgets.DrawHighlight(rect);
                if (title != null)
                {
                    TooltipHandler.TipRegion(rect, title);
                }
            }

            if (Widgets.ButtonInvisible(rect))
            {
                SoundDefOf.Tick_Low.PlayOneShotOnCamera();
                folded = false;
            }

            return false;
        }

        float x = titleBar.x + 8f;
        if (icon != null)
        {
            DrawIcon(new Rect(x, Mathf.Round(titleBar.center.y - 8f), 16f, 16f), icon, TextDim);
            x += 22f;
        }

        if (!title.NullOrEmpty())
        {
            LabelTruncated(new Rect(x, titleBar.y, titleBar.xMax - 32f - tools - x, titleBar.height), title!, TextAnchor.MiddleLeft, TextBright);
        }

        Rect fold = new Rect(titleBar.xMax - 28f, titleBar.y + 3f, ToolSize, ToolSize);
        if (IconButton(fold, FoldTex, Translations.Of("RRP_FoldPanel"), Translations.Tip("RRP_FoldPanel")))
        {
            folded = true;
        }

        toolsRight = titleBar.xMax - 28f - 4f;
        inner = new Rect(rect.x + 4f, titleBar.yMax, rect.width - 8f, rect.height - TitleHeight - 4f);
        return true;
    }

    // Keeps clicks on the panel from reaching the map below it.
    public virtual void TakeClicks(Rect rect)
    {
        Event current = Event.current;
        if ((current.type == EventType.MouseDown || current.type == EventType.MouseUp || current.type == EventType.ScrollWheel) && Mouse.IsOver(rect))
        {
            current.Use();
        }
    }

    public virtual Rect BeginScroll(Rect outRect, ref Vector2 scroll, float contentHeight)
    {
        float width = contentHeight > outRect.height ? outRect.width - 16f : outRect.width;
        Rect view = new Rect(0f, 0f, width, contentHeight);
        Widgets.BeginScrollView(outRect, ref scroll, view);
        scrolls++;
        return view;
    }

    public virtual void EndScroll()
    {
        if (scrolls > 0)
        {
            scrolls--;
            Widgets.EndScrollView();
        }
    }

    public virtual void CloseScrolls()
    {
        while (scrolls > 0)
        {
            EndScroll();
        }
    }

    public virtual void SearchField(Rect rect, ref string text, string control, string? hint)
    {
        TextBox(rect, ref text, control, hint, 64);
    }

    // Drops the text field's focus when the player clicks elsewhere.
    public virtual void StopSearchOnClickAway()
    {
        if (Event.current.type == EventType.MouseDown && GUIUtility.keyboardControl != 0)
        {
            UI.UnfocusCurrentControl();
        }
    }

    // True when the text changed.
    public virtual bool TextBox(Rect rect, ref string text, string control, string? hint, int maxLength)
    {
        string before = text ?? "";
        GUI.SetNextControlName(control);
        text = Widgets.TextField(rect, before, maxLength);
        if (text.NullOrEmpty() && !hint.NullOrEmpty() && GUI.GetNameOfFocusedControl() != control)
        {
            Label(new Rect(rect.x + 6f, rect.y, rect.width - 12f, rect.height), hint!, TextAnchor.MiddleLeft, TextFaint);
        }

        return text != before;
    }

    // A row's tooltip, its text built the first time the row is hovered.
    public virtual void RowTip(Rect rect, Row row)
    {
        if (!Mouse.IsOver(rect) || row.tipBody == null)
        {
            return;
        }

        row.tipText ??= row.tipBody();
        row.tipJoined ??= row.label + "\n\n" + row.tipText;
        TooltipHandler.TipRegion(rect, new TipSignal(row.tipJoined, row.key.GetHashCode()));
    }

    // A tooltip with drawn contents, shown after the mouse rests on the rect.
    public virtual void CardTip(Rect rect, int id, string title, ITipCard content, string plainText)
    {
        float now = Time.realtimeSinceStartup;
        if (cardId != id || Time.frameCount - cardFrame > 2)
        {
            cardId = id;
            cardSince = now;
        }

        cardFrame = Time.frameCount;
        if (now - cardSince < TipDelay)
        {
            return;
        }

        card = content;
        cardTitle = title;
        float width = content.Width + 16f;
        float height = CardTitleHeight + content.Height(content.Width) + 16f;
        Vector2 mouse = UI.MousePositionOnUIInverted;
        float x = Mathf.Min(mouse.x + 16f, UI.screenWidth - width - 4f);
        float y = Mathf.Min(mouse.y + 16f, UI.screenHeight - height - 4f);
        cardWindow = new Rect(x, Mathf.Max(4f, y), width, height);
        Find.WindowStack.ImmediateWindow(id, cardWindow, WindowLayer.Super, drawCard, doBackground: false);
    }

    private const float CardTitleHeight = 24f;

    private void DrawCard()
    {
        if (card == null)
        {
            return;
        }

        Rect inside = cardWindow.AtZero();
        Widgets.DrawAtlas(inside, ActiveTip.TooltipBGAtlas);
        Rect body = inside.ContractedBy(8f);
        Label(new Rect(body.x, body.y, body.width, CardTitleHeight), cardTitle, TextAnchor.UpperLeft, TextBright);
        card.Draw(new Rect(body.x, body.y + CardTitleHeight, body.width, body.height - CardTitleHeight), 1f);
        Reset();
    }

    public virtual void TrendChart(Rect rect, string title, Texture? icon, IList<int> ticks, IList<int> values, string none)
    {
        Widgets.DrawMenuSection(rect);
        if (ticks.Count < 2)
        {
            Empty(rect, none);
            return;
        }

        int low = int.MaxValue;
        int high = int.MinValue;
        for (int i = 0; i < values.Count; i++)
        {
            low = Mathf.Min(low, values[i]);
            high = Mathf.Max(high, values[i]);
        }

        if (low != chartLow || high != chartHigh)
        {
            chartLow = low;
            chartHigh = high;
            chartLowText = ReadoutData.Format(low);
            chartHighText = ReadoutData.Format(high);
        }

        Rect plot = new Rect(rect.x + 60f, rect.y + 10f, rect.width - 70f, rect.height - 20f);
        Label(new Rect(rect.x + 4f, plot.y - 10f, 52f, 20f), chartHighText, TextAnchor.MiddleRight, TextDim);
        Label(new Rect(rect.x + 4f, plot.yMax - 10f, 52f, 20f), chartLowText, TextAnchor.MiddleRight, TextDim);
        if (low == high)
        {
            low--;
            high++;
        }

        Divider(plot.x, plot.yMax, plot.width);
        int first = ticks[0];
        int last = ticks[ticks.Count - 1];
        Vector2 previous = default;
        for (int i = 0; i < ticks.Count; i++)
        {
            float px = last > first ? Mathf.Lerp(plot.x, plot.xMax, Mathf.InverseLerp(first, last, ticks[i])) : plot.xMax;
            float py = Mathf.Lerp(plot.yMax, plot.y, Mathf.InverseLerp(low, high, values[i]));
            Vector2 point = new Vector2(px, py);
            if (i > 0)
            {
                Segment(previous, point, HighlightBlue, 2f);
            }

            previous = point;
        }
    }

    public virtual void OpenMenu(string title, Texture? icon, Func<List<MenuSection>> sections)
    {
        List<FloatMenuOption> options = new List<FloatMenuOption>();
        List<MenuSection> built = sections();
        for (int s = 0; s < built.Count; s++)
        {
            MenuSection section = built[s];
            if (!section.title.NullOrEmpty() && built.Count > 1)
            {
                options.Add(new FloatMenuOption(section.title!.CapitalizeFirst(), null));
            }

            foreach (MenuItem item in section.items)
            {
                Action? action = item.enabled ? item.action : null;
                Texture2D? mark = item.tick ? (item.on ? Widgets.CheckboxOnTex : Widgets.CheckboxOffTex) : item.on ? Widgets.CheckboxOnTex : item.icon as Texture2D;
                FloatMenuOption option = mark != null
                    ? new FloatMenuOption(item.label, action, mark, Color.white)
                    : new FloatMenuOption(item.label, action);
                if (!item.tip.NullOrEmpty())
                {
                    option.tooltip = new TipSignal(item.tip);
                }

                options.Add(option);
            }
        }

        if (options.Count > 0)
        {
            Find.WindowStack.Add(new FloatMenu(options, title));
        }
    }

    public virtual bool MenuOpen => Find.WindowStack.IsOpen<FloatMenu>();

    public virtual IOrderList MakeOrderList(OrderListSpec spec) => new VanillaOrderList(spec);

    public virtual void OpenPopup(Popup popup)
    {
        Find.WindowStack.Add(new Window_Popup(popup));
    }

    // A popup that blocks input around it is open.
    public bool PopupOpen
    {
        get
        {
            WindowStack stack = Find.WindowStack;
            for (int i = 0; i < stack.Count; i++)
            {
                if (stack[i] is IPopupHost host && host.Popup.AbsorbInput)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public virtual void SettingsPage(Rect rect) => ResourceReadoutPlus.SettingsPage.Draw(rect);

    private string Join(string title, string? tip)
    {
        if (tip.NullOrEmpty())
        {
            return title;
        }

        if (!joinedTips.TryGetValue((title, tip), out string? joined))
        {
            joined = title + "\n\n" + tip;
            joinedTips[(title, tip)] = joined;
        }

        return joined;
    }
}
