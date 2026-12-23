using System.IO;
using HarmonyLib;
using Steamworks;
using Verse;
using Verse.Steam;

namespace RimRadio
{
    /// <summary>
    /// Uploading this mod from the game also posts Source/Workshop/steam_page.txt as its Workshop description.
    /// The game itself only sends the About.xml description, and only on the first upload.
    /// </summary>
    [HarmonyPatch(typeof(Workshop), "SetWorkshopItemDataFrom")]
    public static class Workshop_SetWorkshopItemDataFrom_Patch
    {
        private static readonly AccessTools.FieldRef<WorkshopItemHook, WorkshopUploadable> Owner =
            AccessTools.FieldRefAccess<WorkshopItemHook, WorkshopUploadable>("owner");

        public static void Postfix(UGCUpdateHandle_t updateHandle, WorkshopItemHook hook)
        {
            if (!(Owner(hook) is ModMetaData mod) || !mod.SamePackageId("Aevear.RimRadio", ignorePostfix: true))
            {
                return;
            }
            string path = Path.Combine(mod.RootDir.FullName, "Source", "Workshop", "steam_page.txt");
            if (!File.Exists(path))
            {
                Log.Warning("[RimRadio] Workshop description not updated: missing " + path);
                return;
            }
            string page = File.ReadAllText(path);
            if (page.Contains("IMAGE_BASE"))
            {
                Log.Warning("[RimRadio] Workshop description not updated: steam_page.txt still has IMAGE_BASE in place of the image links.");
                return;
            }
            if (SteamUGC.SetItemDescription(updateHandle, page))
            {
                Log.Message("[RimRadio] Sending steam_page.txt as the Workshop description.");
            }
            else
            {
                Log.Warning("[RimRadio] Steam rejected steam_page.txt as the Workshop description. The limit is " + Constants.k_cchPublishedDocumentDescriptionMax + " bytes.");
            }
        }
    }
}
