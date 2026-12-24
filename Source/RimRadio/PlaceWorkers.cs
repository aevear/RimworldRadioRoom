using System.Linq;
using RimWorld;
using Verse;

namespace RimRadio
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
}
