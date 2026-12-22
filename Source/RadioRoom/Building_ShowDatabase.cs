using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using Verse;

namespace RadioRoom
{
    public class Building_ShowDatabase : Building_Storage
    {
        public int Capacity => def.size.Area * def.building.maxItemsInCell * DefDatabase<BroadcastDef>.AllDefsListForReading[0].showDef.stackLimit;

        /// <summary>Stored shows that add to a tower's daily chance.</summary>
        public IEnumerable<CompRadioShow> CountedShows(BroadcastDef broadcast = null)
        {
            if (slotGroup == null)
            {
                yield break;
            }
            foreach (Thing thing in slotGroup.HeldThings)
            {
                CompRadioShow show = thing.TryGetComp<CompRadioShow>();
                if (show != null && (broadcast == null || show.Broadcast == broadcast) && (RadioUtility.Tuning.playedShowsCount || !show.played))
                {
                    yield return show;
                }
            }
        }

        public static float ShowChance(IEnumerable<CompRadioShow> shows)
        {
            float sum = shows.Sum(s => RadioUtility.Tuning.chancePerShow.ForQuality(s.Quality) * s.parent.stackCount);
            return sum < RadioUtility.Tuning.maxShowChance ? sum : RadioUtility.Tuning.maxShowChance;
        }

        public override string GetInspectString()
        {
            StringBuilder sb = new StringBuilder(base.GetInspectString());
            if (!Spawned)
            {
                return sb.ToString();
            }
            List<CompRadioShow> shows = CountedShows().ToList();
            sb.AppendLineIfNotEmpty();
            sb.Append("RR_DatabaseStored".Translate(slotGroup.HeldThings.Sum(t => t.stackCount), Capacity));
            foreach (IGrouping<BroadcastDef, CompRadioShow> group in shows.GroupBy(s => s.Broadcast).OrderBy(g => g.Key.index))
            {
                string qualities = group.GroupBy(s => s.Quality).OrderByDescending(g => (int)g.Key)
                    .Select(g => g.Sum(s => s.parent.stackCount) + " " + g.Key.GetLabel()).ToCommaList();
                sb.AppendInNewLine("RR_DatabaseShows".Translate(group.Key.showDef.LabelCap, qualities, ShowChance(group).ToStringPercent("0.##")));
            }
            CompRadioTower tower = RadioUtility.TowerOn(Map);
            bool linked = tower != null && RadioUtility.InRadioRange(tower.parent.TrueCenter(), this.TrueCenter());
            sb.AppendInNewLine((linked ? "RR_LinkedToTower" : "RR_NotLinkedToTower").Translate());
            return sb.ToString();
        }
    }
}
