using System.Reflection;
using HarmonyLib;
using Verse;

namespace ExtraButcheringProducts;

[StaticConstructorOnStartup]
internal static class ExtraButcheringProducts
{
    static ExtraButcheringProducts()
    {
        new Harmony("mehni.rimworld.framework.extrabutchering").PatchAll(Assembly.GetExecutingAssembly());
    }
}