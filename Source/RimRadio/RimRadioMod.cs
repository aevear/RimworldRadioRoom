using HarmonyLib;
using Verse;

namespace RimRadio
{
    public class RimRadioMod : Mod
    {
        public RimRadioMod(ModContentPack content) : base(content)
        {
            new Harmony("Aevear.RimRadio").PatchAll(typeof(RimRadioMod).Assembly);
        }
    }
}
