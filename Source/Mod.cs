using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ESR
{
    public class EsrSettings : ModSettings
    {
        public const float DefaultRate = 25f;

        public bool enabled = true;
        /// <summary>Research points per point of Anomaly knowledge.</summary>
        public float rate = DefaultRate;

        public bool Active => enabled && rate > 0f && ModsConfig.AnomalyActive;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref enabled, "enabled", true);
            Scribe_Values.Look(ref rate, "rate", DefaultRate);
        }
    }

    public class EsrMod : Mod
    {
        public static EsrSettings Settings;
        const float ResearcherPointsPerDay = 165f;
        string rateBuffer;

        public EsrMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<EsrSettings>();
            new Harmony("tctibbs.entitystudyresearch").PatchAll();
        }

        public override string SettingsCategory() => "Entity Study Research";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var l = new Listing_Standard();
            l.Begin(inRect.LeftPartPixels(Mathf.Min(inRect.width, 520f)));
            l.CheckboxLabeled("ESR_Enabled".Translate(), ref Settings.enabled, "ESR_EnabledTip".Translate());
            l.Gap(6f);

            Rect row = l.GetRect(Text.LineHeight);
            Widgets.TextFieldNumericLabeled(row, "ESR_Rate".Translate(), ref Settings.rate, ref rateBuffer, 0f, 1000f);
            TooltipHandler.TipRegion(row, "ESR_RateTip".Translate(EsrSettings.DefaultRate.ToString("0")));
            Widgets.DrawHighlightIfMouseover(row);

            GUI.color = Color.gray;
            l.Label("ESR_RateExample".Translate((2f * Settings.rate).ToString("0")));
            // A typical entity: 2 knowledge a session, one session every 2 days; a researcher makes ~165 a day.
            l.Label("ESR_RatePerDay".Translate(Settings.rate.ToString("0"), (Settings.rate / ResearcherPointsPerDay).ToStringPercent()));
            GUI.color = Color.white;
            l.End();
        }
    }

    static class StudyResearch
    {
        public static readonly Color MoteColor = new Color(0.45f, 0.78f, 1f);

        /// <summary>Research points one study session of this thing gives (before the studier's own study efficiency).</summary>
        public static float PointsPerSession(CompStudiable comp)
            => comp.AdjustedAnomalyKnowledgePerStudy * 5f * EsrMod.Settings.rate;

        public static bool GivesKnowledge(CompStudiable comp)
            => comp != null && comp.KnowledgeCategory != null && comp.AnomalyKnowledge > 0f;
    }

    /// <summary>
    /// StudyManager.StudyAnomaly is where every study interaction hands out Anomaly knowledge
    /// (after it has been added). The same amount, times the rate, goes to the current research project.
    /// With no project, or one the colony can't research yet, the points go unused, silently.
    /// </summary>
    [HarmonyPatch(typeof(StudyManager), nameof(StudyManager.StudyAnomaly))]
    static class StudyAnomaly_Postfix
    {
        const int MaxProjects = 5;

        static void Postfix(Thing studiedThing, Pawn studier, float knowledgeAmount)
        {
            try
            {
                if (!EsrMod.Settings.Active || knowledgeAmount <= 0f) return;

                float left = knowledgeAmount * EsrMod.Settings.rate;
                float used = 0f;
                ResearchManager research = Find.ResearchManager;

                // Points past a project's cost carry into the next queued project.
                for (int i = 0; i < MaxProjects && left >= 0.01f; i++)
                {
                    ResearchProjectDef project = research.GetProject();
                    if (project == null || !project.CanStartNow) break;

                    float before = research.GetProgress(project);
                    research.AddProgress(project, left, studier);
                    float gained = research.GetProgress(project) - before;
                    if (gained <= 0f) break; // another mod refused it
                    used += gained;
                    left -= gained;
                }

                Thing shown = studiedThing.Map != null ? studiedThing : studiedThing.ParentHolder as Thing;
                if (used >= 0.5f && shown?.Map != null)
                {
                    // Vanilla's knowledge mote starts at DrawPos; start ours above it so they don't overlap.
                    MoteMaker.ThrowText(shown.DrawPos + new Vector3(0f, 0f, 0.55f), shown.Map, "ESR_Mote".Translate(used.ToString("0")), StudyResearch.MoteColor, 3f);
                }
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Entity Study Research] " + e, 0x45535231);
            }
        }
    }

    /// <summary>The inspect pane of a studiable thing (and of the holding platform) says what a study session is worth.</summary>
    [HarmonyPatch(typeof(CompStudiable), nameof(CompStudiable.GetInspectStringExtraFor))]
    static class GetInspectStringExtraFor_Postfix
    {
        static void Postfix(Thing thing, ref string __result)
        {
            try
            {
                if (__result.NullOrEmpty() || !EsrMod.Settings.Active) return;
                CompStudiable comp = thing.TryGetComp<CompStudiable>();
                if (!StudyResearch.GivesKnowledge(comp)) return;
                __result += "\n" + "ESR_Inspect".Translate(StudyResearch.PointsPerSession(comp).ToString("0"));
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Entity Study Research] " + e, 0x45535232);
            }
        }
    }

    /// <summary>The info card's Containment section gets a "Research from study" line next to "Knowledge from study".</summary>
    [HarmonyPatch(typeof(CompStudiable), nameof(CompStudiable.SpecialDisplayStats))]
    static class SpecialDisplayStats_Postfix
    {
        static IEnumerable<StatDrawEntry> Postfix(IEnumerable<StatDrawEntry> entries, CompStudiable __instance)
        {
            bool knowledgeShown = false;
            string knowledgeLabel = "KnowledgeFromStudy".Translate().CapitalizeFirst();
            foreach (StatDrawEntry entry in entries)
            {
                if (entry.LabelCap == knowledgeLabel) knowledgeShown = true;
                yield return entry;
            }
            if (knowledgeShown && EsrMod.Settings.Active && StudyResearch.GivesKnowledge(__instance))
            {
                yield return new StatDrawEntry(StatCategoryDefOf.Containment, "ESR_Stat".Translate(),
                    "ESR_StatValue".Translate(StudyResearch.PointsPerSession(__instance).ToString("0")),
                    "ESR_StatDesc".Translate(EsrMod.Settings.rate.ToString("0.#")), 2549, overridesHideStats: true);
            }
        }
    }
}
