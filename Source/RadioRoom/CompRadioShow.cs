using RimWorld;
using Verse;

namespace RadioRoom
{
    public class CompProperties_RadioShow : CompProperties
    {
        public BroadcastDef broadcast;

        public CompProperties_RadioShow()
        {
            compClass = typeof(CompRadioShow);
        }
    }

    public class CompRadioShow : ThingComp
    {
        /// <summary>A show can be played at the comms console once. Afterwards it can still be broadcast.</summary>
        public bool played;

        public BroadcastDef Broadcast => ((CompProperties_RadioShow)props).broadcast;

        public QualityCategory Quality => parent.TryGetQuality(out QualityCategory quality) ? quality : QualityCategory.Normal;

        public override bool AllowStackWith(Thing other)
        {
            return other.TryGetComp<CompRadioShow>()?.played == played;
        }

        public override void PostSplitOff(Thing piece)
        {
            // When the whole stack is taken, the piece is the parent itself.
            CompRadioShow comp = piece.TryGetComp<CompRadioShow>();
            if (comp != null)
            {
                comp.played = played;
            }
        }

        public override string TransformLabel(string label)
        {
            return played ? (string)"RR_PlayedShowLabel".Translate(label) : label;
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref played, "played", false);
        }
    }
}
