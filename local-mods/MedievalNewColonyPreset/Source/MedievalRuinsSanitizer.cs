using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace LocalMedievalNewColonyPreset
{
    [HarmonyPatch(typeof(Map), nameof(Map.FinalizeInit))]
    public static class MedievalRuinsSanitizer
    {
        private static readonly HashSet<string> ModernFilthDefs = new HashSet<string>
        {
            "Filth_MachineBits",
            "Filth_OilSmear"
        };

        private static readonly HashSet<string> ModernLooseItemDefs = new HashSet<string>
        {
            "MedicineUltratech",
            "Plasteel",
            "PsychicAnimalPulser",
            "Techprint_VenomSynthesis"
        };

        private static readonly HashSet<string> ModernTerrainDefs = new HashSet<string>
        {
            "AncientTile",
            "AncientConcrete",
            "Concrete",
            "PavedTile",
            "MetalTile",
            "SterileTile"
        };

        public static void Postfix(Map __instance)
        {
            if (__instance == null)
            {
                return;
            }

            int removedThings = RemoveModernRuins(__instance);
            int removedTerrain = RemoveModernTerrain(__instance);
            if (removedThings > 0 || removedTerrain > 0)
            {
                Log.Message($"[中世纪遗迹过滤] 地图 {__instance.uniqueID}: 移除现代遗迹 {removedThings} 个，移除现代地面 {removedTerrain} 格。");
            }
        }

        private static int RemoveModernRuins(Map map)
        {
            List<Thing> things = map.listerThings.AllThings.ToList();
            int removed = 0;
            foreach (Thing thing in things)
            {
                string defName = thing.def?.defName ?? string.Empty;
                bool isAncientTechnology = defName.StartsWith("Ancient", StringComparison.Ordinal)
                    && !string.Equals(defName, "AncientBridge", StringComparison.Ordinal);
                bool isModernDebris = ModernFilthDefs.Contains(defName);
                bool isModernLooseItem = ModernLooseItemDefs.Contains(defName) && thing.Faction == null;

                if (!isAncientTechnology && !isModernDebris && !isModernLooseItem)
                {
                    continue;
                }

                if (!thing.Destroyed)
                {
                    thing.Destroy(DestroyMode.Vanish);
                    removed++;
                }
            }

            return removed;
        }

        private static int RemoveModernTerrain(Map map)
        {
            int removed = 0;

            for (int z = 0; z < map.Size.z; z++)
            {
                for (int x = 0; x < map.Size.x; x++)
                {
                    IntVec3 cell = new IntVec3(x, 0, z);
                    TerrainDef terrain = map.terrainGrid.TerrainAt(cell);
                    if (terrain != null && ModernTerrainDefs.Contains(terrain.defName))
                    {
                        map.terrainGrid.RemoveTopLayer(cell, doLeavings: false);
                        removed++;
                    }
                }
            }

            return removed;
        }
    }
}
