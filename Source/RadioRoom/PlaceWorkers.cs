using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RadioRoom
{
    /// <summary>Allows one radio tower per map, whichever variant it is.</summary>
    public class PlaceWorker_OneTowerPerMap : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            foreach (ThingDef existing in RadioUtility.TowerDefs.SelectMany(d => new[] { d, d.blueprintDef, d.frameDef }))
            {
                if (map.listerThings.ThingsOfDef(existing).Any(t => t != thingToIgnore && t != thing && t.Faction == Faction.OfPlayer))
                {
                    return new AcceptanceReport("RR_OnlyOnePerMap".Translate(RadioDefOf.RR_RadioTower.label));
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
            GenDraw.DrawRadiusRing(center, RadioConstants.LinkRadius);
            if (RadioUtility.TowerDefs.Contains(def))
            {
                DrawLinks(map, from, RadioUtility.StationDefs.Append(RadioDefOf.RR_RadioShowDatabase));
            }
            else
            {
                DrawLinks(map, from, RadioUtility.TowerDefs);
            }
        }

        private static void DrawLinks(Map map, Vector3 from, IEnumerable<ThingDef> defs)
        {
            foreach (Building building in RadioUtility.ColonistBuildings(map, defs))
            {
                if (RadioUtility.InRadioRange(from, building.TrueCenter()))
                {
                    GenDraw.DrawLineBetween(from, building.TrueCenter());
                }
            }
        }
    }
}
