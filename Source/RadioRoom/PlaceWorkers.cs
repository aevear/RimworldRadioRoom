using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RadioRoom
{
    public class PlaceWorker_OnePerMap : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            ThingDef def = (ThingDef)checkingDef;
            foreach (ThingDef existing in new[] { def, def.blueprintDef, def.frameDef })
            {
                if (map.listerThings.ThingsOfDef(existing).Any(t => t != thingToIgnore && t != thing && t.Faction == Faction.OfPlayer))
                {
                    return new AcceptanceReport("RR_OnlyOnePerMap".Translate(def.label));
                }
            }
            return true;
        }
    }

    /// <summary>Shows the link radius, and lines to the radio buildings that would be linked.</summary>
    public class PlaceWorker_RadioRange : PlaceWorker
    {
        public override void DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null)
        {
            Map map = Find.CurrentMap;
            Vector3 from = GenThing.TrueCenter(center, rot, def.size, AltitudeLayer.MetaOverlays.AltitudeFor());
            GenDraw.DrawRadiusRing(center, RadioUtility.Tuning.linkRadius);
            if (def == RadioDefOf.RR_RadioTower)
            {
                DrawLinks(map, from, RadioDefOf.RR_RadioShowDatabase);
                DrawLinks(map, from, RadioDefOf.RR_RadioStation);
            }
            else
            {
                DrawLinks(map, from, RadioDefOf.RR_RadioTower);
            }
        }

        private static void DrawLinks(Map map, Vector3 from, ThingDef def)
        {
            foreach (Building building in map.listerBuildings.AllBuildingsColonistOfDef(def))
            {
                if (RadioUtility.InRadioRange(from, building.TrueCenter()))
                {
                    GenDraw.DrawLineBetween(from, building.TrueCenter());
                }
            }
        }
    }
}
