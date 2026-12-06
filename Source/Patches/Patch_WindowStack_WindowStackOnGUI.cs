using HarmonyLib;
using Verse;

namespace ResourceReadoutPlus;

[HarmonyPatch(typeof(WindowStack), nameof(WindowStack.WindowStackOnGUI))]
public static class Patch_WindowStack_WindowStackOnGUI
{
    public static void Prefix()
    {
        ReadoutMod.Settings.FlushIfDue();
    }
}
