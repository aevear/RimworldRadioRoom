using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimRadio
{
    /// <summary>The pages of the settings window. What is on the first one is copied onto the game's defs once, at startup.</summary>
    public enum SettingsPage
    {
        Buildings,
        Stations,
        Broadcasts,
        Listening,
        Intercom
    }

    public enum Unit
    {
        None,
        Percent,
        Factor,
        Hours,
        Watts
    }

    /// <summary>Lets players change a value in RadioConstants.</summary>
    [AttributeUsage(AttributeTargets.Field)]
    public class SettingAttribute : Attribute
    {
        public readonly SettingsPage page;
        public readonly float min;
        public readonly float max;
        public readonly float step;
        public readonly Unit unit;

        /// <summary>Only does something with Ideology, so it is hidden without it.</summary>
        public bool NeedsIdeology { get; set; }

        public SettingAttribute(SettingsPage page, float min, float max, float step, Unit unit = Unit.None)
        {
            this.page = page;
            this.min = min;
            this.max = max;
            this.step = step;
            this.unit = unit;
        }
    }

    /// <summary>One number in RadioConstants. A quality table has six of them.</summary>
    public class Setting
    {
        public readonly string key;
        public readonly SettingAttribute info;
        public readonly float defaultValue;

        private readonly Func<string> label;
        private readonly Func<float> get;
        private readonly Action<float> set;

        public Setting(string key, SettingAttribute info, Func<string> label, Func<float> get, Action<float> set)
        {
            this.key = key;
            this.info = info;
            this.label = label;
            this.get = get;
            this.set = set;
            defaultValue = get();
        }

        public string Label => label();

        public float Value
        {
            get => get();
            set => set(Mathf.Clamp(value, info.min, info.max));
        }

        public bool Changed => !Mathf.Approximately(Value, defaultValue);

        public string Show(float value)
        {
            switch (info.unit)
            {
                case Unit.Percent: return (value * 100f).ToString("0.#") + "%";
                case Unit.Factor: return "x" + value.ToString("0.##");
                case Unit.Hours: return value.ToString("0.##") + "LetterHour".Translate();
                case Unit.Watts: return value.ToString("0") + "W";
                default: return value.ToString("0.###");
            }
        }
    }

    /// <summary>
    /// The game's own mod settings, for every [Setting] in RadioConstants. A new one only needs its label in the language files.
    /// Only values that differ from the default are saved, so everyone else gets the new default when the balance changes.
    /// </summary>
    public class RadioSettings : ModSettings
    {
        // Created before the saved values are read, so that they start out with the defaults.
        public static readonly List<Setting> All = typeof(RadioConstants).GetFields(BindingFlags.Public | BindingFlags.Static).SelectMany(ReadField).ToList();

        private static IEnumerable<Setting> ReadField(FieldInfo field)
        {
            SettingAttribute info = field.GetCustomAttribute<SettingAttribute>();
            object value = field.GetValue(null);
            if (value is BuildingValues building)
            {
                // The base class has the cost, which should come first.
                foreach (FieldInfo part in building.GetType().GetFields().OrderBy(f => f.DeclaringType == typeof(BuildingValues) ? 0 : 1))
                {
                    yield return ReadNumber(part, building, field.Name + "_" + part.Name, part.GetCustomAttribute<SettingAttribute>(),
                        () => DefDatabase<ThingDef>.GetNamed("RR_" + field.Name).LabelCap + ": " + ("RR_Set_" + part.Name).Translate());
                }
            }
            else if (value is QualityTable table)
            {
                for (int i = 0; i < table.Values.Length; i++)
                {
                    int index = i;
                    QualityCategory quality = (QualityCategory)((int)QualityCategory.Poor + i);
                    yield return new Setting(field.Name + "_" + quality, info, () => ("RR_Set_" + field.Name).Translate() + ": " + quality.GetLabel(),
                        () => table.Values[index], v => table.Values[index] = v);
                }
            }
            else
            {
                yield return ReadNumber(field, null, field.Name, info, () => ("RR_Set_" + field.Name).Translate());
            }
        }

        private static Setting ReadNumber(FieldInfo field, object owner, string key, SettingAttribute info, Func<string> label)
        {
            if (field.FieldType == typeof(int))
            {
                return new Setting(key, info, label, () => (int)field.GetValue(owner), v => field.SetValue(owner, Mathf.RoundToInt(v)));
            }
            return new Setting(key, info, label, () => (float)field.GetValue(owner), v => field.SetValue(owner, v));
        }

        public override void ExposeData()
        {
            foreach (Setting setting in All)
            {
                float value = setting.Value;
                Scribe_Values.Look(ref value, setting.key, setting.defaultValue);
                if (Scribe.mode == LoadSaveMode.LoadingVars)
                {
                    setting.Value = value;
                }
            }
        }
    }

    /// <summary>What is shown under Options > Mod settings > RimRadio.</summary>
    public static class RadioSettingsWindow
    {
        private const float RowHeight = 30f;
        private const float ValueWidth = 70f;
        private const float ResetWidth = 80f;

        private static SettingsPage page;
        private static Vector2 scroll;

        public static void Draw(Rect rect)
        {
            SettingsPage[] pages = (SettingsPage[])Enum.GetValues(typeof(SettingsPage));
            float tabWidth = rect.width / pages.Length;
            foreach (SettingsPage tab in pages)
            {
                Rect button = new Rect(rect.x + tabWidth * (int)tab, rect.y, tabWidth, RowHeight).ContractedBy(2f, 0f);
                if (Widgets.ButtonText(button, ("RR_SettingsPage_" + tab).Translate()))
                {
                    page = tab;
                    scroll = Vector2.zero;
                }
                if (tab == page)
                {
                    Widgets.DrawHighlightSelected(button);
                }
            }

            Rect footer = rect.BottomPartPixels(RowHeight);
            string note = (page == SettingsPage.Buildings ? "RR_SettingsNeedRestart" : "RR_SettingsApplyAtOnce").Translate();
            Widgets.Label(footer.LeftPart(0.7f), note);
            if (Widgets.ButtonText(footer.RightPart(0.28f), "RR_SettingsResetAll".Translate()))
            {
                RadioSettings.All.ForEach(s => s.Value = s.defaultValue);
            }

            List<Setting> settings = RadioSettings.All.Where(IsOnPage).ToList();
            Rect list = rect;
            list.yMin += RowHeight + 8f;
            list.yMax -= RowHeight + 8f;
            Rect view = new Rect(0f, 0f, list.width - GenUI.ScrollBarWidth, RowHeight * settings.Count);
            Widgets.BeginScrollView(list, ref scroll, view);
            for (int i = 0; i < settings.Count; i++)
            {
                DrawRow(new Rect(0f, RowHeight * i, view.width, RowHeight), settings[i], i);
            }
            Widgets.EndScrollView();
        }

        private static bool IsOnPage(Setting setting)
        {
            // Buildings from a DLC that isn't active don't exist, so they have no name either.
            return setting.info.page == page
                && (ModsConfig.BiotechActive || !setting.key.StartsWith("AutomatedListening"))
                && (ModsConfig.OdysseyActive || !setting.key.StartsWith("Grav"))
                && (ModsConfig.IdeologyActive || !setting.info.NeedsIdeology);
        }

        private static void DrawRow(Rect row, Setting setting, int index)
        {
            if (index % 2 == 1)
            {
                Widgets.DrawLightHighlight(row);
            }
            SettingAttribute info = setting.info;
            TooltipHandler.TipRegion(row, "RR_SettingsTip".Translate(setting.Label, setting.Show(setting.defaultValue), setting.Show(info.min), setting.Show(info.max)));

            Rect label = row.LeftPart(0.5f);
            Rect reset = row.RightPartPixels(ResetWidth).ContractedBy(2f);
            Rect value = new Rect(label.xMax, row.y, ValueWidth, row.height);
            Rect slider = new Rect(value.xMax + 4f, row.y + 8f, reset.x - value.xMax - 12f, row.height - 8f);
            using (new TextBlock(GameFont.Small, TextAnchor.MiddleLeft, false))
            {
                Widgets.LabelEllipses(label, setting.Label);
                using (new TextBlock(setting.Changed ? Color.yellow : Color.white))
                {
                    Widgets.Label(value, setting.Show(setting.Value));
                }
            }

            float old = setting.Value;
            float moved = Widgets.HorizontalSlider(slider, old, info.min, info.max);
            // Rounded only when it is moved, because not every default is on a step.
            if (!Mathf.Approximately(moved, old))
            {
                setting.Value = info.min + Mathf.Round((moved - info.min) / info.step) * info.step;
            }
            if (setting.Changed && Widgets.ButtonText(reset, "RR_SettingsReset".Translate()))
            {
                setting.Value = setting.defaultValue;
            }
        }
    }
}
