using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace RadioRoom
{
    /// <summary>Holds broadcasts inside itself, like a bookcase holds books, but counts items instead of stacks.</summary>
    [StaticConstructorOnStartup]
    public class Building_ShowDatabase : Building, IThingHolderEvents<Thing>, IHaulEnroute, IStoreSettingsParent, IHaulDestination, IHaulSource, ISearchableContents
    {
        private class ShowOwner : ThingOwner<Thing>
        {
            public ShowOwner(IThingHolder owner) : base(owner, oneStackOnly: false)
            {
            }

            public override int GetCountCanAccept(Thing item, bool canMergeWithExistingStacks = true)
            {
                return Mathf.Min(base.GetCountCanAccept(item, canMergeWithExistingStacks), Mathf.Max(0, RadioConstants.DatabaseCapacity - TotalStackCount));
            }
        }

        private static readonly Texture2D RemoveAllIcon = ContentFinder<Texture2D>.Get("UI/Buttons/Drop");
        private static readonly Texture2D LoadIcon = ContentFinder<Texture2D>.Get("UI/Commands/LoadTransporter");

        private ShowOwner shows;
        private StorageSettings settings;
        private bool allowLoading = true;

        public Building_ShowDatabase()
        {
            shows = new ShowOwner(this);
        }

        public ThingOwner SearchableContents => shows;

        public bool StorageTabVisible => true;

        public bool HaulSourceEnabled => true;

        public bool HaulDestinationEnabled => allowLoading;

        private int SpaceLeft => Mathf.Max(0, RadioConstants.DatabaseCapacity - shows.TotalStackCount);

        /// <summary>The stored broadcasts, or only those of one kind.</summary>
        public IEnumerable<CompRadioShow> StoredShows(BroadcastDef broadcast = null)
        {
            return shows.InnerListForReading.Select(t => t.TryGetComp<CompRadioShow>()).Where(s => s != null && (broadcast == null || s.Broadcast == broadcast));
        }

        public static float StoredBonus(IEnumerable<CompRadioShow> stored)
        {
            return Mathf.Min(RadioConstants.MaxStoredBonus, stored.Sum(s => RadioConstants.StoredBonusPerItem[s.Quality] * s.parent.stackCount));
        }

        public void GetChildHolders(List<IThingHolder> outChildren)
        {
            ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, shows);
        }

        public ThingOwner GetDirectlyHeldThings()
        {
            return shows;
        }

        public StorageSettings GetStoreSettings()
        {
            return settings;
        }

        public StorageSettings GetParentStoreSettings()
        {
            return def.building.fixedStorageSettings;
        }

        public bool Accepts(Thing t)
        {
            // Things already inside are asked about too, to see whether they should be moved elsewhere.
            return settings.AllowedToAccept(t) && (shows.Contains(t) || (allowLoading && SpaceLeft > 0));
        }

        public int SpaceRemainingFor(ThingDef stuff)
        {
            return SpaceLeft;
        }

        public override int HaulToContainerDuration(Thing thing)
        {
            return RadioConstants.DatabaseLoadTicksPerItem * Mathf.Min(thing.stackCount, SpaceLeft);
        }

        public void Notify_SettingsChanged()
        {
            if (Spawned)
            {
                Map.listerHaulables.Notify_HaulSourceChanged(this);
            }
        }

        public void Notify_ItemAdded(Thing item)
        {
            if (Spawned)
            {
                Map.listerHaulables.Notify_AddedThing(item);
            }
        }

        public void Notify_ItemRemoved(Thing item)
        {
            // A copy that merges into another stack never spawns, so the haul list would keep it forever.
            if (Spawned)
            {
                Map.listerHaulables.Notify_DeSpawned(item);
            }
        }

        public override void PostMake()
        {
            base.PostMake();
            MakeSettings();
        }

        private void MakeSettings()
        {
            settings = new StorageSettings(this);
            settings.CopyFrom(def.building.defaultStorageSettings);
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            if (mode != DestroyMode.WillReplace)
            {
                shows.TryDropAll(Position, Map, ThingPlaceMode.Near);
            }
            base.DeSpawn(mode);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref shows, "shows", this);
            Scribe_Deep.Look(ref settings, "settings", this);
            Scribe_Values.Look(ref allowLoading, "allowLoading", true);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                // Saves from before broadcasts were kept inside the database.
                shows ??= new ShowOwner(this);
                if (settings == null)
                {
                    MakeSettings();
                }
            }
        }

        private void RemoveAll()
        {
            // Otherwise haulers would load everything straight back in.
            allowLoading = false;
            shows.TryDropAll(Position, Map, ThingPlaceMode.Near);
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo gizmo in base.GetGizmos())
            {
                yield return gizmo;
            }
            if (!Spawned || Faction != Faction.OfPlayer)
            {
                yield break;
            }
            Command_Action removeAll = new Command_Action
            {
                defaultLabel = "RR_RemoveAll".Translate(),
                defaultDesc = "RR_RemoveAllDesc".Translate(),
                icon = RemoveAllIcon,
                action = RemoveAll
            };
            if (shows.Count == 0)
            {
                removeAll.Disable("RR_DatabaseEmpty".Translate());
            }
            yield return removeAll;
            yield return new Command_Toggle
            {
                defaultLabel = "RR_AllowLoading".Translate(),
                defaultDesc = "RR_AllowLoadingDesc".Translate(),
                icon = LoadIcon,
                isActive = () => allowLoading,
                toggleAction = () => allowLoading = !allowLoading
            };
            foreach (Gizmo gizmo in StorageSettingsClipboard.CopyPasteGizmosFor(settings))
            {
                yield return gizmo;
            }
        }

        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            return HaulSourceUtility.GetFloatMenuOptions(this, selPawn).Concat(base.GetFloatMenuOptions(selPawn));
        }

        public override string GetInspectString()
        {
            StringBuilder sb = new StringBuilder(base.GetInspectString());
            if (!Spawned)
            {
                return sb.ToString();
            }
            sb.AppendLineIfNotEmpty();
            sb.Append("RR_DatabaseStored".Translate(shows.TotalStackCount, RadioConstants.DatabaseCapacity));
            if (!allowLoading)
            {
                sb.Append(" (" + "RR_LoadingOff".Translate() + ")");
            }
            foreach (IGrouping<BroadcastDef, CompRadioShow> group in StoredShows().GroupBy(s => s.Broadcast).OrderBy(g => g.Key.index))
            {
                string qualities = group.GroupBy(s => s.Quality).OrderByDescending(g => (int)g.Key)
                    .Select(g => g.Sum(s => s.parent.stackCount) + " " + g.Key.GetLabel()).ToCommaList();
                sb.AppendInNewLine("RR_DatabaseShows".Translate(group.Key.LabelCap, qualities, StoredBonus(group).ToStringPercent("0.##")));
            }
            CompRadioTower tower = RadioUtility.TowerOn(Map);
            bool linked = tower != null && RadioUtility.InRadioRange(tower.parent.TrueCenter(), this.TrueCenter());
            sb.AppendInNewLine((linked ? "RR_LinkedToTower" : "RR_NotLinkedToTower").Translate());
            return sb.ToString();
        }
    }

    /// <summary>The vanilla contents list, with a button to take out one entry.</summary>
    public class ITab_ShowDatabaseContents : ITab_ContentsBase
    {
        public override IList<Thing> container => ((Building_ShowDatabase)SelThing).GetDirectlyHeldThings().ToList();

        public override bool IsVisible => SelThing is Building_ShowDatabase && base.IsVisible;

        public override bool VisibleInBlueprintMode => false;

        public override bool UseDiscardMessage => false;

        public ITab_ShowDatabaseContents()
        {
            labelKey = "TabCasketContents";
            containedItemsKey = "TabCasketContents";
        }

        protected override void OnDropThing(Thing t, int count)
        {
            // Forbidden like a book taken out of a bookcase, so it isn't loaded straight back in.
            if (((Building_ShowDatabase)SelThing).GetDirectlyHeldThings().TryDrop(t, SelThing.Position, SelThing.Map, ThingPlaceMode.Near, count, out Thing dropped))
            {
                dropped.SetForbidden(true, warnOnFail: false);
            }
        }
    }
}
