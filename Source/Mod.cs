using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace EntitiesGiveResearch
{
    public class EgrSettings : ModSettings
    {
        public const float DefaultRate = 10f;

        public bool enabled = true;
        /// <summary>Opt-in: a letter when study points have no project to go to.</summary>
        public bool warnUnused = false;
        /// <summary>Research points per point of Anomaly knowledge.</summary>
        public float rate = DefaultRate;

        public bool Active => enabled && rate > 0f && ModsConfig.AnomalyActive;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref enabled, "enabled", true);
            Scribe_Values.Look(ref rate, "rate", DefaultRate);
            Scribe_Values.Look(ref warnUnused, "warnUnused", false);
        }
    }

    public class EgrMod : Mod
    {
        public static EgrSettings Settings;
        string rateBuffer;

        public EgrMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<EgrSettings>();
            new Harmony("tctibbs.entitiesgiveresearch").PatchAll();
        }

        public override string SettingsCategory() => "Entities Give Research";

        public override void DoSettingsWindowContents(Rect inRect)
        {
            var l = new Listing_Standard();
            l.Begin(inRect.LeftPartPixels(Mathf.Min(inRect.width, 520f)));
            l.CheckboxLabeled("EGR_Enabled".Translate(), ref Settings.enabled, "EGR_EnabledTip".Translate());
            l.Gap(6f);

            // Label left, a small field right-aligned with the checkboxes above and below.
            Rect row = l.GetRect(Text.LineHeight);
            Widgets.Label(row, "EGR_Rate".Translate());
            Widgets.TextFieldNumeric(row.RightPartPixels(64f), ref Settings.rate, ref rateBuffer, 0f, 1000f);
            TooltipHandler.TipRegion(row, "EGR_RateTip".Translate(EgrSettings.DefaultRate.ToString("0")));
            Widgets.DrawHighlightIfMouseover(row);

            GUI.color = Color.gray;
            // A typical entity: 2 knowledge a session, one session every 2 days.
            l.Label("EGR_RatePerDay".Translate(Settings.rate.ToString("0.#")));
            GUI.color = Color.white;
            l.Gap(6f);
            l.CheckboxLabeled("EGR_WarnUnused".Translate(), ref Settings.warnUnused, "EGR_WarnUnusedTip".Translate());
            l.End();
        }
    }

    static class StudyResearch
    {
        public static readonly Color MoteColor = new Color(0.72f, 0.94f, 1f);

        /// <summary>Research points one study session of this thing gives (before the studier's own study efficiency).</summary>
        public static float PointsPerSession(CompStudiable comp)
            => comp.AdjustedAnomalyKnowledgePerStudy * 5f * EgrMod.Settings.rate;

        /// <summary>Whole points, or one decimal when a low rate gives less than one.</summary>
        public static string Show(float points) => points.ToString(points < 1f ? "0.#" : "0");

        public static bool GivesKnowledge(CompStudiable comp)
            => comp != null && comp.KnowledgeCategory != null && comp.AnomalyKnowledge > 0f;

        /// <summary>What a bench needs for this project: the bench itself and its facilities, as labels.</summary>
        public static string Needs(ResearchProjectDef project)
        {
            var needs = new List<string>();
            if (project.requiredResearchBuilding != null) needs.Add(project.requiredResearchBuilding.label);
            if (project.requiredResearchFacilities != null)
                foreach (ThingDef f in project.requiredResearchFacilities) needs.Add(f.label);
            if (needs.Count == 0) needs.Add(ThingDefOf.SimpleResearchBench.label);
            return needs.ToCommaList(true);
        }
    }

    /// <summary>
    /// StudyManager.StudyAnomaly is where every study interaction hands out Anomaly knowledge
    /// (after it has been added). The same amount, times the rate, goes to the current research project.
    /// With no project, or one the colony can't research yet, the points go unused
    /// (a letter says so only if the player turned that on).
    /// </summary>
    [HarmonyPatch(typeof(StudyManager), nameof(StudyManager.StudyAnomaly))]
    static class StudyAnomaly_Postfix
    {
        const int MaxProjects = 5;
        const int UnusedLetterInterval = GenDate.TicksPerDay;
        static int lastUnusedLetterTick = -GenDate.TicksPerDay;

        static void Postfix(Thing studiedThing, Pawn studier, float knowledgeAmount)
        {
            try
            {
                if (!EgrMod.Settings.Active || knowledgeAmount <= 0f) return;

                float left = knowledgeAmount * EgrMod.Settings.rate;
                float used = 0f;
                ResearchProjectDef blocked = null;
                bool noBench = false;
                ResearchManager research = Find.ResearchManager;

                // Points past a project's cost go to the next one. The game has no research queue, so that takes a mod that adds one.
                for (int i = 0; i < MaxProjects && left >= 0.01f; i++)
                {
                    ResearchProjectDef project = research.GetProject();
                    if (project == null) break;
                    // The research tab lets you pick a project that needs a facility you don't have, so check the benches too.
                    if (!project.PlayerHasAnyAppropriateResearchBench) { blocked = project; noBench = true; break; }
                    if (!project.CanStartNow) { blocked = project; break; }

                    // Like at a bench, a project above the colony's tech level takes more points than its cost.
                    float factor = project.CostFactor(Faction.OfPlayer.def.techLevel);
                    float before = research.GetProgress(project);
                    float gained = Mathf.Min(left, (project.Cost - before) * factor);
                    research.AddProgress(project, left / factor, studier);
                    if (research.GetProgress(project) == before) { blocked = project; break; } // another mod refused it
                    used += gained;
                    left -= gained;
                }

                Thing shown = studiedThing.Map != null ? studiedThing : studiedThing.ParentHolder as Thing;
                if (used >= 0.05f && shown?.Map != null)
                {
                    // Vanilla's knowledge mote starts at DrawPos; start ours above it so they don't overlap.
                    MoteMaker.ThrowText(shown.DrawPos + new Vector3(0f, 0f, 0.55f), shown.Map, "EGR_Mote".Translate(StudyResearch.Show(used)), StudyResearch.MoteColor, 3f);
                }
                if (used <= 0f && left >= 0.05f && EgrMod.Settings.warnUnused) ReportUnused(blocked, noBench, studiedThing, shown);
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Entities Give Research] " + e, 0x45475231);
            }
        }

        static void ReportUnused(ResearchProjectDef blocked, bool noBench, Thing studied, Thing shown)
        {
            int now = Find.TickManager.TicksGame;
            if (now - lastUnusedLetterTick < UnusedLetterInterval && now >= lastUnusedLetterTick) return;
            lastUnusedLetterTick = now;
            string reason = blocked == null ? "EGR_NoProject".Translate()
                : noBench ? "EGR_NoBench".Translate(blocked.LabelCap, StudyResearch.Needs(blocked))
                : "EGR_CantResearch".Translate(blocked.LabelCap);
            string text = "EGR_UnusedText".Translate(studied.LabelShort, reason);
            Find.LetterStack.ReceiveLetter("EGR_UnusedLabel".Translate(), text, LetterDefOf.NegativeEvent, shown != null ? new LookTargets(shown) : LookTargets.Invalid);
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
                if (__result.NullOrEmpty() || !EgrMod.Settings.Active) return;
                CompStudiable comp = thing.TryGetComp<CompStudiable>();
                if (!StudyResearch.GivesKnowledge(comp)) return;
                __result += "\n" + "EGR_Inspect".Translate(StudyResearch.Show(StudyResearch.PointsPerSession(comp)));
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Entities Give Research] " + e, 0x45475232);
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
            if (knowledgeShown && EgrMod.Settings.Active && StudyResearch.GivesKnowledge(__instance))
            {
                yield return new StatDrawEntry(StatCategoryDefOf.Containment, "EGR_Stat".Translate(),
                    "EGR_StatValue".Translate(StudyResearch.Show(StudyResearch.PointsPerSession(__instance))),
                    "EGR_StatDesc".Translate(EgrMod.Settings.rate.ToString("0.#")), 2549, overridesHideStats: true);
            }
        }
    }
}
