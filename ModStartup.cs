using HarmonyLib;
using Verse;


namespace YourName.ShuttleLoader
{
    public class ModStartup : Mod
    {
        public static Harmony Harmony;
        public ModStartup(ModContentPack content) : base(content)
        {
            Harmony = new Harmony("YourName.ShuttleLoaderGizmo");
            Harmony.PatchAll();

            Log.Message("[MyMod] Harmony patch applied");
        }
    }
}