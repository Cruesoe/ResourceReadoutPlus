using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace ResourceReadoutPlus.Ui;

/// <summary>Session lifetime: icons by name, loaded on first use.</summary>
public static class Icons
{
    private static readonly Dictionary<string, Texture2D> Loaded = new Dictionary<string, Texture2D>();

    public static Texture2D Get(string name)
    {
        if (!Loaded.TryGetValue(name, out Texture2D? icon))
        {
            icon = ContentFinder<Texture2D>.Get("ResourceReadoutPlus/Icons/" + name, reportFailure: false) ?? BaseContent.BadTex;
            Loaded[name] = icon;
        }

        return icon;
    }
}
