using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace NoKillAnim;

[BepInPlugin("com.myfirstmod.nokillanim", "No Kill Animation", "1.0.0")]
public class NoKillAnimPlugin : BasePlugin
{
    public override void Load()
    {
        var harmony = new Harmony("com.myfirstmod.nokillanim");
        harmony.PatchAll();
    }
}

[HarmonyPatch]
public static class KillOverlayPatch
{
    static MethodBase TargetMethod()
    {
        var type = AccessTools.TypeByName("KillOverlay");
        return AccessTools.FirstMethod(type, m => m.Name == "ShowKillAnimation");
    }

    public static bool Prefix()
    {
        return false;
    }
}
