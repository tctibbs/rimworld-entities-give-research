using System;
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

        public override void ExposeData()
        {
            Scribe_Values.Look(ref enabled, "enabled", true);
            Scribe_Values.Look(ref rate, "rate", DefaultRate);
        }
    }

    public class EsrMod : Mod
    {
        public static EsrSettings Settings;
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
            GUI.color = Color.white;
            l.End();
        }
    }

    /// <summary>
    /// StudyManager.StudyAnomaly is where every study interaction hands out Anomaly knowledge
    /// (after it has been added). The same amount, times the rate, goes to the current research project.
    /// </summary>
    [HarmonyPatch(typeof(StudyManager), nameof(StudyManager.StudyAnomaly))]
    static class StudyAnomaly_Postfix
    {
        const int NoProjectMessageInterval = GenDate.TicksPerDay;
        static int lastNoProjectMessageTick = -GenDate.TicksPerDay;

        static void Postfix(Thing studiedThing, Pawn studier, float knowledgeAmount)
        {
            try
            {
                var settings = EsrMod.Settings;
                if (!settings.enabled || settings.rate <= 0f || knowledgeAmount <= 0f || !ModsConfig.AnomalyActive) return;

                float points = knowledgeAmount * settings.rate;
                Thing shown = studiedThing.Map != null ? studiedThing : studiedThing.ParentHolder as Thing;
                ResearchManager research = Find.ResearchManager;
                ResearchProjectDef project = research.GetProject();

                if (project == null || project.IsFinished)
                {
                    int now = Find.TickManager.TicksGame;
                    if (now - lastNoProjectMessageTick >= NoProjectMessageInterval || now < lastNoProjectMessageTick)
                    {
                        lastNoProjectMessageTick = now;
                        Messages.Message("ESR_NoProject".Translate(points.ToString("0")), shown != null ? new LookTargets(shown) : LookTargets.Invalid, MessageTypeDefOf.NeutralEvent, historical: false);
                    }
                    return;
                }

                float before = research.GetProgress(project);
                research.AddProgress(project, points, studier);
                float gained = research.GetProgress(project) - before;
                if (gained > 0f && shown?.Map != null)
                {
                    MoteMaker.ThrowText(shown.DrawPos + new Vector3(0f, 0f, -0.6f), shown.Map, "ESR_Mote".Translate(gained.ToString("0")), new Color(0.55f, 0.8f, 1f), 3f);
                }
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Entity Study Research] " + e, 0x45535231);
            }
        }
    }
}
