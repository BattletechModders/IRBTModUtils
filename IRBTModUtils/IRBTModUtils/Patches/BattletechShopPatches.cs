using System;
using System.Collections.Generic;
using static BattleTech.Shop;

namespace IRBTModUtils.Patches
{

    // Initialize(List<string> collections, ShopType shopType, RefreshType refreshShop = RefreshType.None)
    [HarmonyPatch(typeof(Shop), "Initialize")]
    [HarmonyPatch([typeof(List<string>), typeof(ShopType), typeof(RefreshType)])]
    public static class Battletech_Shop_Initialize
    {

        [HarmonyPrefix]
        public static void Prefix(List<string> collections, ShopType shopType, RefreshType refreshShop, ref bool __runOriginal)
        {
            if (!__runOriginal) return;

            Mod.Log.Info?.Log($"Loading shopType: {shopType} refreshType: {refreshShop}:");

            if (collections != null)
            {
                foreach (string c in collections)
                {
                    Mod.Log.Info?.Log($"  '{c}'");
                }
            }
            else
            {
                Mod.Log.Error?.Log("Collections is null for shop!");
            }

            return;

        }
    }


    [HarmonyPatch(typeof(Shop), "OnItemCollectionRetrieved")]
    [HarmonyPatch([typeof(ItemCollectionDef)])]
    public static class Battletech_Shop_OnItemCollectionRetrieved
    {

        [HarmonyPrefix]
        public static void Prefix(ItemCollectionDef def, ref bool __runOriginal)
        {
            if (!__runOriginal) return;

            if (def == null)
            {
                Mod.Log.Warning?.Log("  ItemCollectionDef is null, will cause an NRE - skipping!");
                __runOriginal = false;
                return;
            }

            Mod.Log.Info?.Log($"Loading itemCollectionDef ID: '{def?.ID}'");
            return;
        }
    }

}
