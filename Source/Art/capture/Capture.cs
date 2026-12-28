using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HarmonyLib;
using RimRadio;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using UnityEngine.InputSystem;
using Verse;
using Verse.AI;
using Waylith.UnityCompat;

namespace RimRadioCapture
{
    /// <summary>
    /// Plays the steps of the Steam page's animation in the running game, with a real mouse, and saves a screenshot for each frame.
    /// Only the waiting is shortened: work that takes days is done in seconds, and the results come when the scene needs them.
    /// </summary>
    [StaticConstructorOnStartup]
    public static class Capture
    {
        private const float Fps = 20f;
        private const int TicksPerFrame = 3;
        private const float CameraSize = 7.5f;
        private const string Seed = "RimRadio";

        private static readonly string Folder = GenCommandLine.TryGetCommandLineArg("rimradiocapture", out string folder) ? folder : null;
        // How often the lamps, brackets and letters have moved on. Set by hand, because rendering is slower than real time.
        private static double clock = 1000;
        private static bool ticking;
        private static IEnumerator scene;
        private static int frame;
        private static Map map;
        private static IntVec3 origin;
        private static Vector2 mouse = new Vector2(500f, 330f);
        private static bool pressed;
        private static bool pressedBefore;
        private static readonly Dictionary<string, Rect> buttons = new Dictionary<string, Rect>();
        private static readonly HashSet<string> radioButtons = new HashSet<string>();
        private static readonly List<string> log = new List<string>();

        static Capture()
        {
            if (Folder == null)
            {
                return;
            }
            Directory.CreateDirectory(Folder);
            Harmony harmony = new Harmony("aevear.rimradio.capture");
            void Patch(Type type, string method, string prefix = null, string postfix = null)
            {
                harmony.Patch(AccessTools.Method(type, method) ?? throw new Exception(type + "." + method), prefix == null ? null : new HarmonyMethod(typeof(Capture), prefix), postfix == null ? null : new HarmonyMethod(typeof(Capture), postfix));
            }
            Patch(typeof(UnityTimeState), "BeginFrame", nameof(FixedStep));
            Patch(typeof(UnityTimeState), "get_RealtimeSinceStartup", nameof(Clock));
            Patch(typeof(Time), "get_realtimeSinceStartup", nameof(Clock));
            Patch(typeof(InputSystem), "BeginFrame", postfix: nameof(MoveMouse));
            // The picture is halved for the page, so the interface is larger than the game would allow.
            Patch(typeof(ResolutionUtility), "Update", nameof(Skip));
            Patch(typeof(Root_Play), "SetupForQuickTestPlay", nameof(Setup));
            Patch(typeof(Root_Play), "Update", nameof(Step));
            Patch(typeof(TickManager), "TickManagerUpdate", nameof(Tick));
            Patch(typeof(Storyteller), "StorytellerTick", nameof(Skip));
            Patch(typeof(AlertsReadout), "AlertsReadoutOnGUI", nameof(Skip));
            // Tooltips and the buttons every building has would cover half of a picture this small.
            Patch(typeof(TooltipHandler), "DoTooltipGUI", nameof(Skip));
            Patch(typeof(GizmoGridDrawer), "DrawGizmoGrid", nameof(OnlyRadioButtons));
            Patch(typeof(Command), "GizmoOnGUI", postfix: nameof(NoteCommand));
            Patch(typeof(FloatMenuOption), "DoGUI", postfix: nameof(NoteOption));
        }

        private static void FixedStep(ref float deltaTime)
        {
            deltaTime = 1f / Fps;
            clock += deltaTime;
        }

        private static bool Clock(ref float __result)
        {
            __result = (float)clock;
            return false;
        }

        private static bool Skip() => false;

        private static void MoveMouse()
        {
            Vector2 position = new Vector2(mouse.x * Prefs.UIScale, Screen.height - mouse.y * Prefs.UIScale);
            InputSystem.QueueMouseMove(position);
            if (pressed != pressedBefore)
            {
                InputSystem.QueueMouseButton(0, pressed, position);
                pressedBefore = pressed;
            }
        }

        private static bool Tick()
        {
            Find.TickManager.CurTimeSpeed = TimeSpeed.Normal;
            for (int i = 0; ticking && i < TicksPerFrame; i++)
            {
                Find.TickManager.DoSingleTick();
            }
            return false;
        }

        private static void OnlyRadioButtons(ref IEnumerable<Gizmo> gizmos)
        {
            gizmos = gizmos.Where(g => g is Command c && c.icon != null && radioButtons.Contains(c.Label)).ToList();
        }

        private static void NoteCommand(Command __instance, Vector2 topLeft)
        {
            buttons[__instance.Label] = new Rect(topLeft, new Vector2(75f, 75f));
        }

        private static void NoteOption(FloatMenuOption __instance, Rect rect)
        {
            buttons["> " + __instance.Label] = new Rect(Find.WindowStack.FloatMenu.windowRect.position + rect.position, rect.size);
        }

        /// <summary>The same map every time: flat temperate forest in spring.</summary>
        private static bool Setup()
        {
            Rand.PushState(7);
            Current.ProgramState = ProgramState.Entry;
            Game.ClearCaches();
            Current.Game = new Game { InitData = new GameInitData(), Scenario = ScenarioDefOf.Crashlanded.scenario };
            Find.Scenario.PreConfigure();
            Current.Game.storyteller = new Storyteller(StorytellerDefOf.Cassandra, DifficultyDefOf.Rough);
            Current.Game.World = WorldGenerator.GenerateWorld(0.3f, Seed, OverallRainfall.Normal, OverallTemperature.Normal, OverallPopulation.Normal, LandmarkDensity.Normal);
            for (int i = 0; i < 3000; i++)
            {
                Find.GameInitData.ChooseRandomStartingTile();
                Tile tile = Find.WorldGrid[Find.GameInitData.startingTile];
                if (tile.PrimaryBiome == BiomeDefOf.TemperateForest && tile.hilliness == Hilliness.Flat)
                {
                    break;
                }
            }
            Find.GameInitData.mapSize = 150;
            Find.Scenario.PostIdeoChosen();
            return false;
        }

        private static void Step()
        {
            if (Current.ProgramState != ProgramState.Playing || LongEventHandler.AnyEventNowOrWaiting || Find.CurrentMap == null)
            {
                return;
            }
            try
            {
                scene ??= Flatten(Play());
                if (!scene.MoveNext())
                {
                    Quit();
                }
            }
            catch (Exception e)
            {
                Log.Error("Capture failed: " + e);
                Quit();
            }
        }

        private static void Quit()
        {
            scene = Enumerable.Repeat<object>(null, 1000).GetEnumerator();
            File.WriteAllLines(Path.Combine(Folder, "frames.txt"), log);
            Root.Shutdown();
        }

        private static IEnumerator Flatten(IEnumerator steps)
        {
            while (steps.MoveNext())
            {
                if (steps.Current is IEnumerator inner)
                {
                    IEnumerator flat = Flatten(inner);
                    while (flat.MoveNext())
                    {
                        yield return null;
                    }
                }
                else
                {
                    yield return null;
                }
            }
        }

        // ---- The colony ----

        private static IntVec3 At(int x, int z) => origin + new IntVec3(x, 0, z);

        private static Thing Put(ThingDef def, int x, int z, Rot4 rot = default, ThingDef stuff = null)
        {
            Thing thing = ThingMaker.MakeThing(def, def.MadeFromStuff ? stuff ?? ThingDefOf.WoodLog : null);
            if (def.CanHaveFaction)
            {
                thing.SetFaction(Faction.OfPlayer);
            }
            return GenSpawn.Spawn(thing, At(x, z), map, rot);
        }

        private static ThingDef Def(string name) => DefDatabase<ThingDef>.GetNamed(name);

        private static void Floor(string terrain, int x1, int z1, int x2, int z2)
        {
            foreach (IntVec3 c in CellRect.FromLimits(At(x1, z1), At(x2, z2)))
            {
                map.terrainGrid.SetTerrain(c, DefDatabase<TerrainDef>.GetNamed(terrain));
            }
        }

        private static void Build()
        {
            map = Find.CurrentMap;
            origin = map.Center - new IntVec3(11, 0, 8);
            Prefs.DevMode = false;
            Find.PlaySettings.showRoomStats = false;
            radioButtons.Add("RR_Transmit".Translate());
            radioButtons.Add("RR_AnyFaction".Translate());
            radioButtons.AddRange(DefDatabase<ListeningTargetDef>.AllDefs.Select(d => d.LabelCap.ToString()));
            radioButtons.AddRange(DefDatabase<BroadcastDef>.AllDefs.Select(d => d.LabelCap.ToString()));
            radioButtons.AddRange(DefDatabase<IntercomDef>.AllDefs.Select(d => d.LabelCap.ToString()));
            foreach (IntVec3 c in map.AllCells)
            {
                map.fogGrid.Unfog(c);
            }
            CellRect area = CellRect.FromLimits(At(-9, -6), At(32, 22));
            foreach (IntVec3 c in area)
            {
                bool yard = c.x >= At(0, 0).x && c.x <= At(22, 0).x && c.z >= At(0, 4).z && c.z <= At(0, 13).z;
                foreach (Thing thing in c.GetThingList(map).ToList())
                {
                    // Keep the plants around the colony, but nothing tall inside it.
                    if (!(thing is Pawn) && !(thing is Plant && !yard) && !(thing is Plant p && p.def.plant.IsTree == false && Rand.Chance(0.6f)))
                    {
                        thing.Destroy();
                    }
                }
                map.roofGrid.SetRoof(c, null);
                if (!map.terrainGrid.TerrainAt(c).natural || map.terrainGrid.TerrainAt(c).IsWater || map.terrainGrid.TerrainAt(c).fertility <= 0f)
                {
                    map.terrainGrid.SetTerrain(c, TerrainDefOf.Soil);
                }
                map.snowGrid.SetDepth(c, 0f);
                if (c.GetPlant(map) == null && c.GetEdifice(map) == null && Rand.Chance(0.7f))
                {
                    ((Plant)GenSpawn.Spawn(Def(Rand.Chance(0.3f) ? "Plant_TallGrass" : "Plant_Grass"), c, map)).Growth = Rand.Range(0.6f, 1f);
                }
            }
            // Three rooms in a row, one for each station
            foreach (IntVec3 c in CellRect.FromLimits(At(1, 7), At(16, 12)))
            {
                foreach (Thing plant in c.GetThingList(map).Where(t => t is Plant).ToList())
                {
                    plant.Destroy();
                }
                map.roofGrid.SetRoof(c, RoofDefOf.RoofConstructed);
            }
            Floor("Concrete", 1, 5, 21, 6);
            Floor("Concrete", 17, 7, 17, 9);
            Floor("WoodPlankFloor", 1, 7, 16, 12);
            foreach (IntVec3 c in CellRect.FromLimits(At(1, 5), At(21, 6)))
            {
                c.GetPlant(map)?.Destroy();
            }
            for (int x = 1; x <= 16; x++)
            {
                for (int z = 7; z <= 12; z++)
                {
                    bool wall = x % 5 == 1 || z == 7 || z == 12;
                    if (wall)
                    {
                        bool door = z == 7 && x % 5 == 4;
                        Put(door ? ThingDefOf.Door : ThingDefOf.Wall, x, z, stuff: door ? ThingDefOf.WoodLog : Def("BlocksGranite"));
                    }
                }
            }
            for (int x = 1; x <= 28; x++)
            {
                Put(Def("HiddenConduit"), x, 11);
            }
            string[] stations = { "RR_ListeningStation", "RR_RadioStation", "RR_IntercomStation" };
            for (int i = 0; i < 3; i++)
            {
                int x = 5 * i;
                Station[i] = Put(Def(stations[i]), x + 3, 11, Rot4.North);
                Put(Def("DiningChair"), x + 3, 10, Rot4.North);
                Put(Def("StandingLamp"), x + 5, 8);
                Put(Def("HiddenConduit"), x + 5, 8);
                Put(Def("HiddenConduit"), x + 5, 9);
                Put(Def("HiddenConduit"), x + 5, 10);
                Put(Def("RR_IntercomSpeaker"), x + 5, 11, Rot4.North);
            }
            Tower = Put(Def("RR_RadioTower"), 19, 11);
            // Out of the picture
            Put(Def("VanometricPowerCell"), 27, 11);
            // Gifts are dropped beside a trade beacon.
            Put(Def("OrbitalTradeBeacon"), 18, 7);
            Put(Def("HiddenConduit"), 18, 8);
            Put(Def("HiddenConduit"), 18, 9);
            Put(Def("HiddenConduit"), 18, 7);

            foreach (Pawn animal in map.mapPawns.AllPawnsSpawned.Where(p => !p.IsColonist).ToList())
            {
                animal.Destroy();
            }
            Pawns = map.mapPawns.FreeColonistsSpawned.Take(3).ToArray();
            string[] names = { "Lin", "Rosa", "Finn" };
            string[] shirts = { "Apparel_CollarShirt", "Apparel_CollarShirt", "Apparel_BasicShirt" };
            Color[] colors = { new Color(0.62f, 0.38f, 0.32f), new Color(0.36f, 0.5f, 0.62f), new Color(0.5f, 0.55f, 0.36f) };
            for (int i = 0; i < 3; i++)
            {
                Pawn pawn = Pawns[i];
                pawn.Name = new NameTriple(names[i], names[i], "Tulan");
                pawn.health.RemoveAllHediffs();
                pawn.equipment.DestroyAllEquipment();
                pawn.apparel.DestroyAll();
                foreach ((string part, Color color) in new[] { ("Apparel_Pants", new Color(0.35f, 0.32f, 0.28f)), (shirts[i], colors[i]) })
                {
                    Apparel apparel = (Apparel)ThingMaker.MakeThing(Def(part), ThingDefOf.Cloth);
                    apparel.SetColor(color);
                    pawn.apparel.Wear(apparel);
                }
                foreach (SkillRecord skill in pawn.skills.skills)
                {
                    skill.Level = 14;
                }
            }
            map.weatherManager.curWeather = map.weatherManager.lastWeather = WeatherDefOf.Clear;
            map.gameConditionManager.ActiveConditions.Clear();
            // Late morning, so that everything has a shadow
            int hour = GenLocalDate.HourOfDay(map);
            Find.TickManager.DebugSetTicksGame(Find.TickManager.TicksGame + ((10 - hour + 24) % 24) * GenDate.TicksPerHour);
            map.regionAndRoomUpdater.RebuildAllRegionsAndRooms();
            map.powerNetManager.UpdatePowerNetsAndConnections_First();
            Find.LetterStack.LettersListForReading.ToList().ForEach(l => Find.LetterStack.RemoveLetter(l));
            Find.Selector.ClearSelection();
            Messages.Clear();
            Camera();
        }

        private static readonly Thing[] Station = new Thing[3];
        private static Thing Tower;
        private static Pawn[] Pawns;

        private static void Camera()
        {
            Find.CameraDriver.config.sizeRange.min = CameraSize;
            Find.CameraDriver.SetRootPosAndSize(new Vector3(origin.x + 11.25f, 15f, origin.z + 7.1f), CameraSize);
        }

        private static void Stand(int pawn, int x, int z)
        {
            Pawns[pawn].jobs.StopAll();
            Pawns[pawn].Position = At(x, z);
            Pawns[pawn].Notify_Teleported();
            Wait(pawn);
        }

        private static void Wait(int pawn)
        {
            Pawns[pawn].jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait, 60000), JobCondition.InterruptForced);
        }

        /// <summary>Lets time pass without drawing it, for the power to come on and for people to reach their places.</summary>
        private static void Settle(int ticks)
        {
            Find.TickManager.CurTimeSpeed = TimeSpeed.Normal;
            for (int i = 0; i < ticks; i++)
            {
                Find.TickManager.DoSingleTick();
            }
        }

        private static void Work(int pawn)
        {
            CompStation station = Station[pawn].TryGetComp<CompStation>();
            if (!station.CanUseNow)
            {
                throw new Exception(Station[pawn].Label + " can't be used: " + station.CanUseNow.Reason + ". " + Station[pawn].GetInspectString() + ". " + Tower.GetInspectString());
            }
            Job job = JobMaker.MakeJob(station.Job, Station[pawn]);
            job.playerForced = true;
            Pawns[pawn].jobs.StartJob(job, JobCondition.InterruptForced);
        }

        // ---- What each frame needs ----

        private static IEnumerator Idle(int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                yield return null;
            }
        }

        private static int step = -1;

        /// <summary>Saves this many frames. Meanwhile, the station's progress goes up to the given share.</summary>
        private static IEnumerator Film(float seconds, int station = -1, float progress = 0f)
        {
            int frames = Mathf.RoundToInt(seconds * Fps);
            float start = station < 0 ? 0f : Progress(station);
            for (int i = 0; i < frames; i++)
            {
                if (station >= 0)
                {
                    SetProgress(station, Mathf.Lerp(start, progress, (i + 1f) / frames));
                }
                Shoot();
                yield return null;
            }
        }

        private static void Shoot()
        {
            foreach (Pawn pawn in Pawns)
            {
                foreach (Need need in pawn.needs.AllNeeds)
                {
                    need.CurLevelPercentage = 0.9f;
                }
            }
            ScreenCapture.CaptureScreenshot(Path.Combine(Folder, frame.ToString("0000") + ".png"));
            log.Add(frame + " " + step + " " + mouse.x.ToString("0.0") + " " + mouse.y.ToString("0.0"));
            frame++;
        }

        private static readonly AccessTools.FieldRef<CompScanner, float> DaysWorked = AccessTools.FieldRefAccess<CompScanner, float>("daysWorkingSinceLastFinding");

        private static float Progress(int station)
        {
            CompScanner comp = Station[station].TryGetComp<CompStation>();
            return DaysWorked(comp) / comp.Props.scanFindGuaranteedDays;
        }

        private static void SetProgress(int station, float share)
        {
            CompScanner comp = Station[station].TryGetComp<CompStation>();
            DaysWorked(comp) = share * comp.Props.scanFindGuaranteedDays;
        }

        /// <summary>The station's own result, as if its worker had just finished.</summary>
        private static void Finish(int station)
        {
            CompStation comp = Station[station].TryGetComp<CompStation>();
            AccessTools.Method(comp.GetType(), "DoFind").Invoke(comp, new object[] { Pawns[station] });
            SetProgress(station, 0f);
        }

        private static IEnumerator Glide(Vector2 to, float seconds = 0.6f)
        {
            Vector2 from = mouse;
            int frames = Mathf.RoundToInt(seconds * Fps);
            for (int i = 1; i <= frames; i++)
            {
                mouse = Vector2.Lerp(from, to, Mathf.SmoothStep(0f, 1f, i / (float)frames));
                Shoot();
                yield return null;
            }
        }

        private static IEnumerator Click(Vector2 at)
        {
            yield return Glide(at);
            yield return Film(0.15f);
            foreach (bool down in new[] { true, false })
            {
                pressed = down;
                Shoot();
                yield return null;
            }
        }

        private static IEnumerator Click(Thing thing)
        {
            return Click(thing.DrawPos.MapToUIPosition());
        }

        private static IEnumerator ClickButton(string label)
        {
            if (!buttons.TryGetValue(label, out Rect rect))
            {
                throw new Exception("No button '" + label + "'. There are: " + string.Join(", ", buttons.Keys));
            }
            buttons.Clear();
            return Click(new Vector2(rect.x + Mathf.Min(rect.width * 0.5f, 90f), rect.center.y));
        }

        private static IEnumerator Choose(int station, string from, string to)
        {
            yield return Click(Station[station]);
            yield return Film(0.5f);
            yield return ClickButton(from);
            yield return Film(0.6f);
            yield return ClickButton("> " + to);
            yield return Film(0.4f);
        }

        // ---- The scene ----

        private static IEnumerator Play()
        {
            yield return Idle(2);
            Rand.PushState(11);
            Build();
            Stand(0, 3, 10);
            Stand(1, 9, 8);
            Stand(2, 12, 9);
            Settle(600);
            Work(0);
            Settle(120);
            ticking = true;
            yield return Idle(20); // light and textures
            Camera();
            Find.LetterStack.LettersListForReading.ToList().ForEach(l => Find.LetterStack.RemoveLetter(l));
            Messages.Clear();
            SetProgress(0, 0.12f);
            string start(int i) => Station[i].TryGetComp<CompStation>().CompGetGizmosExtra().OfType<Command_Action>().Last(c => !c.defaultLabel.StartsWith("DEV") && c.defaultLabel != "RR_AnyFaction".Translate()).Label;

            step = 0; // Listen in
            yield return Film(0.5f);
            yield return Choose(0, start(0), DefDatabase<ListeningTargetDef>.GetNamed("RR_DistressCalls").LabelCap);
            yield return Film(1.3f, 0, 0.62f);
            Finish(0);
            yield return Film(1.5f, 0, 0.1f);

            step = 1; // Transmit
            yield return Click(Tower);
            yield return Film(0.6f);
            yield return ClickButton("RR_Transmit".Translate());
            yield return Film(1.2f);

            step = 2; // Pick a broadcast
            yield return Choose(1, start(1), DefDatabase<BroadcastDef>.GetNamed("RR_Charity").LabelCap);
            yield return Film(0.7f);

            step = 3; // Go live
            Work(1);
            yield return Film(1.6f);
            yield return Film(2.4f, 1, 0.71f);

            step = 4; // The rim answers
            CompRadioTower tower = Tower.TryGetComp<CompRadioTower>();
            void Answer(string broadcast, string how)
            {
                BroadcastDef def = DefDatabase<BroadcastDef>.GetNamed(broadcast);
                Faction friend = RadioUtility.VisibleFactions().First(f => !f.HostileTo(Faction.OfPlayer));
                tower.AddToLog((RadioLogEntry)AccessTools.Method(def.Worker.GetType(), how).Invoke(def.Worker, new object[] { map, QualityCategory.Good, broadcast == "RR_Charity" ? null : friend }));
            }
            Answer("RR_Charity", "Succeed");
            SetProgress(1, 0f);
            yield return Film(2.8f, 1, 0.3f);
            Answer("RR_Recruitment", "Succeed");
            yield return Film(1.5f, 1, 0.45f);
            Answer("RR_Goodwill", "Backfire");
            yield return Film(1.8f, 1, 0.63f);

            step = 5; // Talk to your own
            yield return Choose(2, start(2), DefDatabase<IntercomDef>.GetNamed("RR_DriveWork").LabelCap);
            Work(2);
            yield return Film(1f);
            yield return Film(1.3f, 2, 0.8f);
            for (int i = 0; i < 20 && Intercom.Level(map, DefDatabase<IntercomDef>.GetNamed("RR_DriveWork")) == 0; i++)
            {
                Finish(2);
            }
            yield return Film(2f, 2, 0.2f);
            yield return Idle(30);
        }
    }
}
