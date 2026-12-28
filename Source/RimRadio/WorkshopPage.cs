using System.IO;
using HarmonyLib;
using Steamworks;
using Verse;
using Verse.Steam;

namespace RimRadio
{
    /// <summary>
    /// Uploading this mod from the game also posts Source/Workshop/steam_page.txt as its Workshop description,
    /// and the animated 01_rimradio.gif as its preview image. The game itself only sends the About.xml description,
    /// and only on the first upload, and always the still About/Preview.png.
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
            string folder = Path.Combine(mod.RootDir.FullName, "Source", "Workshop");
            string preview = Path.Combine(folder, "01_rimradio.gif");
            if (!File.Exists(preview) || !SteamUGC.SetItemPreview(updateHandle, preview))
            {
                Log.Warning("[RimRadio] Animated Workshop preview not set, About/Preview.png is used instead: missing or rejected " + preview);
            }
            string path = Path.Combine(folder, "steam_page.txt");
            if (!File.Exists(path))
            {
                Log.Warning("[RimRadio] Workshop description not updated: missing " + path);
                return;
            }
            string page = File.ReadAllText(path);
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
