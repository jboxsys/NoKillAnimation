using System;
using System.Reflection;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace NoKillAnim;

[BepInPlugin("com.jboxsys.nokillanim", "No Kill Animation", "1.1.0")]
public class NoKillAnimPlugin : BasePlugin
{
    public static bool DisableKillAnimation = true;

    public override void Load()
    {
        var harmony = new Harmony("com.jboxsys.nokillanim");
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
        return !NoKillAnimPlugin.DisableKillAnimation;
    }
}

[HarmonyPatch]
public static class ChatCommandPatch
{
    static MethodBase TargetMethod()
    {
        var type = AccessTools.TypeByName("ChatController");
        return AccessTools.FirstMethod(type, m => m.Name == "SendChat");
    }

    public static bool Prefix(object __instance)
    {
        var chatType = __instance.GetType();

        object freeChatField = AccessTools.Property(chatType, "freeChatField")?.GetValue(__instance)
                            ?? AccessTools.Field(chatType, "freeChatField")?.GetValue(__instance);

        if (freeChatField == null)
            return true;

        var fieldType = freeChatField.GetType();
        string text = (AccessTools.Property(fieldType, "Text")?.GetValue(freeChatField) as string)?.Trim();

        if (!string.IsNullOrEmpty(text) && text.Equals("/killanimationtoggle", StringComparison.OrdinalIgnoreCase))
        {
            NoKillAnimPlugin.DisableKillAnimation = !NoKillAnimPlugin.DisableKillAnimation;

            string state = NoKillAnimPlugin.DisableKillAnimation
                ? "<color=#FF4444>DISABLED</color>"
                : "<color=#44FF44>ENABLED</color>";

            var playerControlType = AccessTools.TypeByName("PlayerControl");
            object localPlayer = AccessTools.Property(playerControlType, "LocalPlayer")?.GetValue(null)
                              ?? AccessTools.Field(playerControlType, "LocalPlayer")?.GetValue(null);

            var addChatMethod = AccessTools.FirstMethod(chatType, m => m.Name == "AddChat");
            if (addChatMethod != null && localPlayer != null)
            {
                var parameters = addChatMethod.GetParameters();
                string message = $"[NoKillAnim] Kill animation is now {state}.";

                if (parameters.Length == 3)
                    addChatMethod.Invoke(__instance, new object[] { localPlayer, message, false });
                else if (parameters.Length == 2)
                    addChatMethod.Invoke(__instance, new object[] { localPlayer, message });
            }

            AccessTools.Method(fieldType, "Clear")?.Invoke(freeChatField, null);
            return false;
        }

        return true;
    }
}

