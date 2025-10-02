using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using Verse;

// C:\Program Files (x86)\Steam\steamapps\common\RimWorld
namespace YourName.ShuttleLoader
{
    // No-XML variant: we patch existing gizmo providers and append our command.
    public static class NoXmlGizmoPatches
    {
        // 1) Vanilla/Royalty shuttles
        [HarmonyPatch(typeof(CompShuttle), nameof(CompShuttle.CompGetGizmosExtra))]
        public static class Patch_CompShuttle_Gizmos
        {
            public static void Postfix(CompShuttle __instance, ref IEnumerable<Gizmo> __result)
            {
                __result = AppendShuttleGizmo(__result, __instance.parent);
            }
        }

        // 2) Transporter-based shuttles
        [HarmonyPatch(typeof(CompTransporter), nameof(CompTransporter.CompGetGizmosExtra))]
        public static class Patch_CompTransporter_Gizmos
        {
            public static void Postfix(CompTransporter __instance, ref IEnumerable<Gizmo> __result)
            {
                __result = AppendShuttleGizmo(__result, __instance.parent);
            }
        }

        private static IEnumerable<Gizmo> AppendShuttleGizmo(IEnumerable<Gizmo> baseGizmos, Thing shuttle)
        {
            foreach (var g in baseGizmos) yield return g;
            if (!(shuttle?.Faction?.IsPlayer ?? false)) yield break;
            if (!shuttle.Spawned) yield break;

            yield return new Command_Action
            {
                defaultLabel = "Load item into shuttle using designator",
                defaultDesc = "Click, then choose an item on the map to queue hauling into this shuttle.",
                icon = ContentFinder<Texture2D>.Get("UI/Commands/LoadTransporter"),
                action = () => ShuttleTargeter.BeginSelectAndQueue(shuttle)
            };
        }
    }
}