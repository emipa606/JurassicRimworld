using System.Reflection;
using HarmonyLib;
using Verse;

namespace DinoShoo;

[StaticConstructorOnStartup]
public static class HarmonyPatches
{
    static HarmonyPatches()
    {
        new Harmony("mehni.RimWorld.forSerpy.bigdinosleave").PatchAll(Assembly.GetExecutingAssembly());
    }
}