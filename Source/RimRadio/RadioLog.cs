using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>Something the colony's stations or tower brought about.</summary>
    public class RadioLogEntry : IExposable
    {
        private string label;
        private string text;
        private int tick;

        public string Label => label;

        public string Text => text;

        public int Tick => tick;

        public RadioLogEntry()
        {
        }

        public RadioLogEntry(string label, string text)
        {
            // Faction names carry tags that only make sense to the letter window.
            this.label = ((TaggedString)label).Resolve();
            this.text = ((TaggedString)text).Resolve();
            tick = Find.TickManager.TicksGame;
        }

        public void ExposeData()
        {
            Scribe_Values.Look(ref label, "label");
            Scribe_Values.Look(ref text, "text");
            Scribe_Values.Look(ref tick, "tick", 0);
        }
    }

    /// <summary>What the radio has led to, newest first. The rows look like the vanilla study notes.</summary>
    public class ITab_RadioLog : ITab
    {
        private const float RowHeight = 30f;
        private const float DateWidth = 90f;

        private static readonly Color LabelColor = new Color(0.75f, 0.75f, 0.75f);

        private Vector2 scroll;

        private CompRadioTower Tower => SelThing.TryGetComp<CompRadioTower>();

        public override bool IsVisible => SelThing.Faction == Faction.OfPlayer && Tower != null;

        public ITab_RadioLog()
        {
            size = new Vector2(Mathf.Min(480f, UI.screenWidth), 350f);
            labelKey = "TabLog";
        }

        public override void OnOpen()
        {
            scroll = Vector2.zero;
        }

        protected override void FillTab()
        {
            // The top strip leaves room for the close button.
            Rect rect = new Rect(0f, 20f, size.x, size.y - 20f).ContractedBy(10f);
            List<RadioLogEntry> entries = Tower.Log;
            if (entries.Count == 0)
            {
                using (new TextBlock(GameFont.Small, TextAnchor.MiddleCenter, Color.gray))
                {
                    Widgets.Label(rect, "NoRecentEntries".Translate().CapitalizeFirst());
                }
                return;
            }
            Rect view = new Rect(0f, 0f, rect.width - GenUI.ScrollBarWidth, RowHeight * entries.Count);
            Widgets.BeginScrollView(rect, ref scroll, view);
            for (int i = 0; i < entries.Count; i++)
            {
                DoRow(new Rect(0f, RowHeight * i, view.width, RowHeight), entries[entries.Count - 1 - i], i);
            }
            Widgets.EndScrollView();
        }

        private void DoRow(Rect rect, RadioLogEntry entry, int index)
        {
            if (Mouse.IsOver(rect))
            {
                Widgets.DrawHighlight(rect);
                TooltipHandler.TipRegion(rect, entry.Text);
            }
            else if (index % 2 == 1)
            {
                Widgets.DrawLightHighlight(rect);
            }
            Rect dateRect = rect.LeftPartPixels(DateWidth);
            Rect labelRect = rect;
            labelRect.xMin = dateRect.xMax + 4f;
            string date = GenDate.DateShortStringAt(GenDate.TickGameToAbs(entry.Tick), Find.WorldGrid.LongLatOf(SelThing.Tile));
            using (new TextBlock(GameFont.Small, TextAnchor.MiddleLeft, false))
            {
                Widgets.Label(dateRect, date.Truncate(dateRect.width));
                using (new TextBlock(LabelColor))
                {
                    Widgets.LabelEllipses(labelRect, entry.Label);
                }
            }
        }
    }
}
