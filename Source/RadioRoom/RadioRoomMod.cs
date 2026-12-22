using HarmonyLib;
using Verse;

namespace RadioRoom
{
    public class RadioRoomMod : Mod
    {
        public RadioRoomMod(ModContentPack content) : base(content)
        {
            new Harmony("Aevear.RadioRoom").PatchAll(typeof(RadioRoomMod).Assembly);
        }
    }
}
