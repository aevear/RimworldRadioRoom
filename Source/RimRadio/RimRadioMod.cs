using HarmonyLib;
using UnityEngine;
using Verse;

namespace RimRadio
{
    public class RimRadioMod : Mod
    {
        public RimRadioMod(ModContentPack content) : base(content)
        {
            // Before the defs are made, because DefPatches copies the values onto them.
            GetSettings<RadioSettings>();
            new Harmony("Aevear.RimRadio").PatchAll(typeof(RimRadioMod).Assembly);
        }

        public override string SettingsCategory()
        {
            return "RimRadio";
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            RadioSettingsWindow.Draw(inRect);
        }

        public override void WriteSettings()
        {
            base.WriteSettings();
            DefPatches.ApplyEffects();
        }
    }
}
