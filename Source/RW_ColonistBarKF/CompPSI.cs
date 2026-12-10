using System;
using System.Collections.Generic;
using System.Linq;
using ColonistBarKF.Bar;
using ColonistBarKF.PSI;
using JetBrains.Annotations;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using static ColonistBarKF.Settings;

namespace ColonistBarKF;

[StaticConstructorOnStartup]
public class CompPSI : ThingComp
{
    private static readonly List<Thought> Thoughts = [];

    private static PawnCapacityDef[] _array;

    public bool HasRelationWithColonist;

    public bool IsPacifist;

    public MentalBreaker Mb;

    public Need_Mood Mood;

    public int ProsthoStage;

    public Vector3 TargetPos = Vector3.zero;

    public int ThisColCount = 2;

    public float TotalEfficiency = 1f;

    private string _addictionLabel;

    private int _bedStatus = -1;

    private float _bedStatusMoodOffset;

    private string _bedStatusTip;

    private Color _bgColor = Color.gray;

    private float _bleedRate = -1f;

    private float _diseaseDisappearance = 1f;

    private int _drugDesire;

    private string _drugUserLabel;

    private bool _entriesDirty = true;

    private int _feelsNaked = -1;

    private float _greedyMoodOffset;

    private int _greedyThought = -1;

    private string _greedyTooltip;

    private bool _hasGreedyTrait;

    private bool _hasJealousTrait;

    private float _healthDisease = 1f;

    private string _healthTip;

    private float _humpMoodOffset;

    private string _humpTip;

    private float _immunity;

    private bool _isAddict;

    private bool _isMasochist;

    private bool _isNightOwl;

    private bool _isPyromaniac;

    private float _jealousMoodOffset;

    private int _jealousThought = -1;

    private string _jealousTooltip;

    private int _lastStatUpdate;

    private MentalStateDef _mentalSanity;

    private float _nakedMoodOffset;

    private string _nakedTip;

    private int _needOutdoorsMoodLevel;

    private float _needOutdoorsMoodOffset;

    private string _needOutdoorsTip;

    private int _nextStatUpdate = 1;

    private float _nightOwlMoodOffset;

    private string _nightOwlTip;

    private int _nightOwlUnhappy = -1;

    private int _painMoodLevel;

    private float _painMoodOffset;

    private ThoughtDef _painThought;

    private string _painTip;

    private int _prostho;

    private float _prosthoMoodOffset;

    private string _prosthoTooltip;

    private int _prosthoUnhappy;

    private float _severity;

    private float _sickMoodOffset;

    private string _sickTip;

    private float _tooCold = -1f;

    private float _tooHot = -1f;

    private float _toxicBuildUpVisible;

    private string _toxicTip;

    private bool _traitsCheck;

    private int _unburied = -1;

    private float _unburiedMoodOffset;

    private string _unburiedTip;

    private int _wantsToHump = -1;

    private bool _withDrawal;

    private float _withDrawalPercent;

    private Pawn Pawn => parent as Pawn;

    [NotNull] public List<IconEntryBar> BarIconList { get; private set; } = [];

    public Color BgColor
    {
        get => _bgColor;

        set => _bgColor = value;
    }

    [NotNull] public List<IconEntryPSI> PSIIconList { get; private set; } = [];

    public override void CompTick()
    {
        base.CompTick();

        if (!Pawn.IsColonist && !Pawn.IsPrisoner)
        {
            return;
        }

        if (_entriesDirty)
        {
            UpdateColonistStats();
            _entriesDirty = false;
        }

        CheckStats();
    }

    public override void PostExposeData()
    {
        Scribe_Values.Look(ref _bgColor, "bgColor");
    }

    public override void PostSpawnSetup(bool respawningAfterLoad)
    {
        base.PostSpawnSetup(respawningAfterLoad);
        if (parent is not Pawn p)
        {
            return;
        }

        if (p.Faction != Faction.OfPlayer)
        {
            CheckRelationWithColonists(p);
        }
    }

    public void SetEntriesDirty()
    {
        _entriesDirty = true;
    }

    private static bool GetThought(ThoughtDef tdef, out int stage, out string tooltip, out float moodOffset)
    {
        tooltip = null;
        stage = -1;
        moodOffset = 0;

        if (Thoughts.NullOrEmpty())
        {
            return false;
        }

        foreach (var thought in Thoughts)
        {
            if (thought == null)
            {
                continue;
            }

            if (thought.def != tdef)
            {
                continue;
            }

            if (!thought.VisibleInNeedsTab)
            {
                continue;
            }

            stage = thought.CurStageIndex;
            moodOffset = thought.MoodOffset();
            if (!thought.LabelCap.NullOrEmpty())
            {
                tooltip = $"{thought.CurStage.description}\n{thought.LabelCap}\n{moodOffset}";
            }

            return true;
        }

        return false;
    }

    private void CheckJobs()
    {
        TargetPos = Vector3.zero;
        var curJob = Pawn.CurJob;
        if (curJob == null)
        {
            return;
        }

        var curDriver = Pawn.jobs.curDriver;
        var targetInfo = curJob.targetA;
        switch (curDriver)
        {
            case JobDriver_HaulToContainer:
            case JobDriver_HaulToCell:
            case JobDriver_FoodDeliver:
            case JobDriver_FoodFeedPatient:
            case JobDriver_TakeToBed:
            case JobDriver_TakeBeerOutOfFermentingBarrel:
                targetInfo = curJob.targetB;
                break;
            case JobDriver_DoBill jobDriverDoBill when jobDriverDoBill.workLeft >= 0.0:
                targetInfo = curJob.targetA;
                break;
            case JobDriver_DoBill jobDriverDoBill:
            {
                if (jobDriverDoBill.workLeft <= 0.01f)
                {
                    targetInfo = curJob.targetB;
                }

                break;
            }
            case JobDriver_Hunt when (Pawn.carryTracker?.CarriedThing != null):
                targetInfo = curJob.targetB;
                break;
        }

        if (curJob.def == JobDefOf.Wait)
        {
            targetInfo = null;
        }

        if (curDriver is JobDriver_Ingest)
        {
            targetInfo = null;
        }

        if (curJob.def == JobDefOf.LayDown && Pawn.InBed())
        {
            targetInfo = null;
        }

        if (!curJob.playerForced && curJob.def == JobDefOf.Goto)
        {
            targetInfo = null;
        }

        if (targetInfo == null)
        {
            return;
        }

        var a = targetInfo.Cell.ToVector3Shifted();
        TargetPos = a + new Vector3(0f, 3f, 0f);
    }

    private void CheckRelationWithColonists(Pawn p)
    {
        var skip = false;

        if (p.relations.FamilyByBlood.Any(x => x.Faction == Faction.OfPlayer))
        {
            HasRelationWithColonist = true;
            skip = true;
        }

        if (skip)
        {
            return;
        }

        if (p.relations.DirectRelations.Any(x => x.otherPawn.Faction == Faction.OfPlayer))
        {
            HasRelationWithColonist = true;
        }
    }

    private void CheckStats()
    {
        var nextUpdate = (int)(_lastStatUpdate + (_nextStatUpdate * Find.TickManager.TickRateMultiplier));

        if (Find.TickManager.TicksGame <= nextUpdate)
        {
            return;
        }

        UpdateColonistStats();

        _lastStatUpdate = Find.TickManager.TicksGame;
        _nextStatUpdate = (int)Rand.Range(120f, 300f);
    }

    public void CheckTraits()
    {
        if (Pawn.RaceProps.hasGenders)
        {
            if (Pawn.Dead)
            {
                BgColor = Color.gray;
            }
            else
            {
                switch (Pawn.gender)
                {
                    case Gender.Male:
                        BgColor = Textures.MaleColor;
                        break;

                    case Gender.Female:
                        BgColor = Textures.FemaleColor;
                        break;
                }
            }
        }

        // One time traits check
        if (Pawn.story?.traits == null)
        {
            return;
        }

        // Masochist
        _isMasochist = Pawn.story.traits.HasTrait(TraitDef.Named("Masochist"));

        // Masochist trait check
        _painThought = ThoughtDef.Named(Pawn.story.traits.HasTrait(TraitDef.Named("Masochist"))
            ? "MasochistPain"
            : "Pain");

        // Pacifist
        IsPacifist = Pawn.WorkTagIsDisabled(WorkTags.Violent);

        // Pyromaniac
        _isPyromaniac = Pawn.story.traits.HasTrait(TraitDefOf.Pyromaniac);

        // Prostho
        if (Pawn.story.traits.HasTrait(TraitDefOf.BodyPurist))
        {
            _prostho = -1;
        }

        if (Pawn.story.traits.HasTrait(TraitDefOf.Transhumanist))
        {
            _prostho = 1;
        }

        // Night Owl
        if (Pawn.story.traits.HasTrait(TraitDef.Named("NightOwl")))
        {
            _isNightOwl = true;
        }

        // Jealous
        if (Pawn.story.traits.HasTrait(TraitDef.Named("Jealous")))
        {
            _hasJealousTrait = true;
        }

        // Drug desire
        if (Pawn.story.traits.HasTrait(TraitDefOf.DrugDesire))
        {
            _drugDesire = Pawn.story.traits.DegreeOfTrait(TraitDefOf.DrugDesire);
            _drugUserLabel = Pawn.story.traits.GetTrait(TraitDefOf.DrugDesire).LabelCap;
        }

        // Greedy
        if (Pawn.story.traits.HasTrait(TraitDefOf.Greedy))
        {
            _hasGreedyTrait = true;
        }

        _traitsCheck = true;
    }

    private void GetWithdrawalColor(out Color color)
    {
        color = Color.Lerp(Textures.ColBlueishGreen, Textures.ColVermillion, _withDrawalPercent);
    }

    private void UpdateColonistStats()
    {
        var psiIconList = new List<IconEntryPSI>();
        var barIconList = new List<IconEntryBar>();
        var barSettings = BarSettings;
        var psiSettings = PSISettings;

        if (Pawn == null)
        {
            return;
        }

        if (!Pawn.IsFreeColonist || Pawn.InContainerEnclosed)
        {
            return;
        }

        if (!_traitsCheck)
        {
            CheckTraits();
        }

        if (!Pawn.Spawned || Pawn.Map == null)
        {
            return;
        }

        if (Current.ProgramState != ProgramState.Playing)
        {
            return;
        }

        var needs = Pawn.needs;
        if (needs?.mood != null)
        {
            Mb = Pawn.mindState?.mentalBreaker;
            Mood = needs.mood;
        }
        else
        {
            Mood = null;
            Mb = null;
        }

        if (!barSettings.UsePSI && !psiSettings.UsePSI)
        {
            return;
        }

        // target
        CheckJobs();
        var viewOpacity = psiSettings.IconOpacity;
        var viewOpacityCrit = ViewOpacityCrit;

        // Mental Breaker for MoodBars
        if (needs != null)
        {
            needs.mood?.thoughts?.GetDistinctMoodThoughtGroups(Thoughts);

            // Hungry
            if (needs.food?.CurLevel != null && (double)needs.food.CurLevel < PSISettings.LimitFoodLess)
            {
                var color =
                    Statics.GradientRedAlertToNeutral.Evaluate(
                        needs.food.CurLevel / PSISettings.LimitFoodLess);
                if (barSettings.ShowHungry)
                {
                    var tooltip = needs.food.GetTipString();

                    barIconList.Add(new IconEntryBar(Icon.Hungry, color, tooltip));
                }

                if (psiSettings.ShowHungry)
                {
                    psiIconList.Add(new IconEntryPSI(Icon.Hungry, color, viewOpacityCrit));
                }
            }

            // Tired
            if (needs.rest != null && needs.rest.CurLevel < (double)PSISettings.LimitRestLess)
            {
                var color =
                    Statics.GradientRedAlertToNeutral.Evaluate(
                        needs.rest.CurLevel / PSISettings.LimitRestLess);

                if (barSettings.ShowTired)
                {
                    var tooltip = needs.rest.CurCategory.GetLabel();
                    barIconList.Add(new IconEntryBar(Icon.Tired, color, tooltip));
                }

                if (psiSettings.ShowTired)
                {
                    psiIconList.Add(new IconEntryPSI(Icon.Tired, color, viewOpacityCrit));
                }
            }
        }

        if (Pawn.mindState is { IsIdle: true } && psiSettings.ShowIdle && GenDate.DaysPassed >= 0.1)
        {
            psiIconList.Add(new IconEntryPSI(Icon.Idle, Textures.ColorNeutralStatus, viewOpacity));
        }

        if (IsPacifist)
        {
            if (barSettings.ShowPacific)
            {
                barIconList.Add(
                    new IconEntryBar(
                        Icon.Pacific,
                        Textures.ColBlueishGreen,
                        "IncapableOfViolenceLower".Translate()));
            }

            if (psiSettings.ShowPacific)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Pacific, Textures.ColBlueishGreen, viewOpacity));
            }
        }

        if (Pawn.equipment?.Primary == null && !Pawn.IsPrisoner && !IsPacifist)
        {
            if (barSettings.ShowUnarmed)
            {
                barIconList.Add(
                    new IconEntryBar(
                        Icon.Unarmed,
                        Textures.ColorNeutralStatusOpaque,
                        "PSI.Settings.Visibility.Unarmed".Translate()));
            }

            if (psiSettings.ShowUnarmed)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Unarmed, Textures.ColorNeutralStatusOpaque, viewOpacity));
            }
        }

        // Trait Pyromaniac
        if (_isPyromaniac)
        {
            if (barSettings.ShowPyromaniac)
            {
                barIconList.Add(
                    new IconEntryBar(
                        Icon.Pyromaniac,
                        Textures.ColYellow,
                        "PSI.Settings.Visibility.Pyromaniac".Translate()));
            }

            if (psiSettings.ShowPyromaniac)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Pyromaniac, Textures.ColYellow, viewOpacityCrit));
            }
        }

        // efficiency
        var efficiency = psiSettings.LimitEfficiencyLess;
        var efficiencyTotal = 1f;
        string efficiencyTip = null;
        var b = false;

        // temperature
        var temperatureForCell = GenTemperature.GetTemperatureForCell(Pawn.Position, Pawn.Map);

        _tooCold = (float)((Pawn.ComfortableTemperatureRange().min
                            - (double)PSISettings.LimitTempComfortOffset - temperatureForCell) / 10f);

        _tooHot = (float)((temperatureForCell - (double)Pawn.ComfortableTemperatureRange().max
                                              - PSISettings.LimitTempComfortOffset) / 10f);

        _tooCold = Mathf.Clamp(_tooCold, 0f, 2f);

        _tooHot = Mathf.Clamp(_tooHot, 0f, 2f);

        // Too Cold & too hot
        if (_tooCold > 0f)
        {
            var color = Statics.Gradient4.Evaluate(_tooCold / 2);
            if (barSettings.ShowTooCold)
            {
                barIconList.Add(
                    new IconEntryBar(
                        Icon.TooCold,
                        color,
                        "PSI.Settings.Visibility.TooCold".Translate()));
            }

            if (psiSettings.ShowTooCold)
            {
                psiIconList.Add(
                    new IconEntryPSI(Icon.TooCold, color, viewOpacityCrit));
            }
        }

        if (_tooHot > 0f)
        {
            var color = Statics.Gradient4.Evaluate(_tooHot / 2);
            if (barSettings.ShowTooHot)
            {
                barIconList.Add(
                    new IconEntryBar(
                        Icon.TooHot,
                        color,
                        "PSI.Settings.Visibility.TooHot".Translate()));
            }

            if (psiSettings.ShowTooHot)
            {
                psiIconList.Add(
                    new IconEntryPSI(Icon.TooHot, color, viewOpacityCrit));
            }
        }

        // Mental Sanity
        _mentalSanity = null;
        if (Pawn.mindState != null && Pawn.InMentalState)
        {
            _mentalSanity = Pawn.MentalStateDef;
        }

        if (_mentalSanity != null && Pawn.InAggroMentalState)
        {
            if (barSettings.ShowAggressive)
            {
                barIconList.Add(new IconEntryBar(Icon.Aggressive, Textures.ColVermillion, null));
            }

            if (psiSettings.ShowAggressive)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Aggressive, Textures.ColVermillion, viewOpacityCrit));
            }

            // Give Up Exit
            if (_mentalSanity == MentalStateDefOf.PanicFlee)
            {
                if (barSettings.ShowLeave)
                {
                    barIconList.Add(new IconEntryBar(Icon.Leave, Textures.ColVermillion, null));
                }

                if (psiSettings.ShowLeave)
                {
                    psiIconList.Add(new IconEntryPSI(Icon.Leave, Textures.ColVermillion, viewOpacityCrit));
                }
            }

            // Daze Wander
            if (_mentalSanity == MentalStateDefOf.Wander_Sad)
            {
                if (barSettings.ShowDazed)
                {
                    // + MentalStateDefOf.WanderPsychotic
                    barIconList.Add(new IconEntryBar(Icon.Dazed, Textures.ColYellow, null));
                }

                if (psiSettings.ShowDazed)
                {
                    // + MentalStateDefOf.WanderPsychotic
                    psiIconList.Add(new IconEntryPSI(Icon.Dazed, Textures.ColYellow, viewOpacityCrit));
                }
            }

            // PanicFlee
            if (_mentalSanity == MentalStateDefOf.PanicFlee)
            {
                if (barSettings.ShowPanic)
                {
                    barIconList.Add(new IconEntryBar(Icon.Panic, Textures.ColYellow, null));
                }

                if (psiSettings.ShowPanic)
                {
                    psiIconList.Add(new IconEntryPSI(Icon.Panic, Textures.ColYellow, viewOpacityCrit));
                }
            }
        }

        // Health Calc
        _diseaseDisappearance = 1f;
        _healthDisease = 1f;

        // Drug addiction
        List<Hediff> hediffs = null;

        // Sick thoughts
        var health = Pawn.health;
        if (health != null)
        {
            _array = GameComponentPSI.PawnCapacities;
            foreach (var pawnCapacityDef in _array)
            {
                var level = health?.capacities?.GetLevel(pawnCapacityDef) ?? 1f;
                if (!(level < efficiency))
                {
                    continue;
                }

                if (efficiencyTip.NullOrEmpty())
                {
                    efficiencyTip = "PSI.Efficiency".Translate() + ": " + pawnCapacityDef.LabelCap + " "
                                    + level.ToStringPercent();
                }
                else
                {
                    efficiencyTip += "\n" + "PSI.Efficiency".Translate() + ": " + pawnCapacityDef.LabelCap
                                     + " " + level.ToStringPercent();
                }

                efficiencyTotal = Mathf.Min(level, efficiencyTotal);
                b = true;
            }

            if (b)
            {
                var color =
                    Statics.GradientRedAlertToNeutral.Evaluate(
                        efficiencyTotal / PSISettings.LimitEfficiencyLess);

                if (barSettings.ShowEffectiveness)
                {
                    barIconList.Add(new IconEntryBar(Icon.Effectiveness, color, efficiencyTip));
                }

                if (psiSettings.ShowEffectiveness)
                {
                    psiIconList.Add(new IconEntryPSI(Icon.Effectiveness, color, viewOpacityCrit));
                }
            }

            if (health?.hediffSet != null)
            {
                hediffs = health.hediffSet.hediffs;

                // Health
                // Infection

                // Bleed rate
                _bleedRate = Mathf.Clamp01(
                    health.hediffSet.BleedRateTotal * PSISettings.LimitBleedMult);

                if (_bleedRate > 0.0f)
                {
                    var color = Statics.GradientRedAlertToNeutral.Evaluate(1.0f - _bleedRate);
                    if (barSettings.ShowBloodloss)
                    {
                        string tooltip = "BleedingRate".Translate() + ": "
                                                                    + health.hediffSet.BleedRateTotal
                                                                        .ToStringPercent() + "/d";

                        barIconList.Add(new IconEntryBar(Icon.Bloodloss, color, tooltip));
                    }

                    if (psiSettings.ShowBloodloss)
                    {
                        psiIconList.Add(new IconEntryPSI(Icon.Bloodloss, color, viewOpacityCrit));
                    }
                }

                if (HealthAIUtility.ShouldBeTendedNowByPlayerUrgent(Pawn))
                {
                    if (barSettings.ShowMedicalAttention)
                    {
                        barIconList.Add(
                            new IconEntryBar(
                                Icon.MedicalAttention,
                                Textures.ColVermillion,
                                "NeedsTendingNow".Translate()));
                    }

                    if (psiSettings.ShowMedicalAttention)
                    {
                        psiIconList.Add(
                            new IconEntryPSI(Icon.MedicalAttention, Textures.ColVermillion, viewOpacityCrit));
                    }
                }
                else if (HealthAIUtility.ShouldBeTendedNowByPlayer(Pawn))
                {
                    if (barSettings.ShowMedicalAttention)
                    {
                        barIconList.Add(
                            new IconEntryBar(
                                Icon.MedicalAttention,
                                Textures.ColYellow,
                                "NeedsTendingNow".Translate()));
                    }

                    if (psiSettings.ShowMedicalAttention)
                    {
                        psiIconList.Add(
                            new IconEntryPSI(Icon.MedicalAttention, Textures.ColYellow, viewOpacityCrit));
                    }
                }

                if (HealthAIUtility.ShouldHaveSurgeryDoneNow(Pawn))
                {
                    if (barSettings.ShowMedicalAttention)
                    {
                        barIconList.Add(
                            new IconEntryBar(
                                Icon.MedicalAttention,
                                Textures.ColBlueishGreen,
                                "ShouldHaveSurgeryDoneNow".Translate()));
                    }

                    if (psiSettings.ShowMedicalAttention)
                    {
                        psiIconList.Add(
                            new IconEntryPSI(Icon.MedicalAttention, Textures.ColBlueishGreen, viewOpacityCrit));
                    }
                }

                if ((health.hediffSet?.AnyHediffMakesSickThought ?? false) && !Pawn.Destroyed)
                {
                    if (hediffs != null)
                    {
                        _severity = 0f;
                        _immunity = 0f;
                        foreach (var hediff in hediffs)
                        {
                            if (!hediff.Visible /*|| hediff.IsOld()*/ || !hediff.def.makesSickThought
                                                                      || hediff.LabelCap.NullOrEmpty() ||
                                                                      hediff.SeverityLabel.NullOrEmpty())
                            {
                                continue;
                            }

                            _toxicBuildUpVisible = 0;
                            _healthTip = hediff.LabelCap;
                            if (!Thoughts.NullOrEmpty())
                            {
                                GetThought(
                                    ThoughtDefOf.Sick,
                                    out var dummy,
                                    out _sickTip,
                                    out _sickMoodOffset);
                            }

                            // this.ToxicBuildUpVisible
                            if (hediff.def == HediffDefOf.ToxicBuildup)
                            {
                                _toxicTip = $"{hediff.LabelCap}\n{hediff.SeverityLabel}";
                                _toxicBuildUpVisible = Mathf.InverseLerp(0.049f, 1f, hediff.Severity);
                                continue;
                            }

                            var compImmunizable = hediff.TryGetComp<HediffComp_Immunizable>();
                            if (compImmunizable != null)
                            {
                                _severity = Mathf.Max(_severity, hediff.Severity);
                                _immunity = compImmunizable.Immunity;
                                var basehealth = _healthDisease - (_severity - (_immunity / 4)) - 0.25f;
                                _healthDisease = basehealth;
                            }
                            else
                            {
                                continue;
                            }

                            if (!hediff.def.PossibleToDevelopImmunityNaturally())
                            {
                                continue;
                            }

                            if (hediff.CurStage?.capMods == null)
                            {
                                continue;
                            }

                            if (!hediff.CurStage.becomeVisible)
                            {
                                continue;
                            }

                            if (hediff.FullyImmune())
                            {
                                continue;
                            }

                            if (!hediff.def.tendable)
                            {
                                continue;
                            }

                            if (Math.Abs(health.immunity.GetImmunity(hediff.def) - 1.0) < 0.05)
                            {
                                continue;
                            }

                            if (_diseaseDisappearance > compImmunizable.Immunity)
                            {
                                _diseaseDisappearance = compImmunizable.Immunity;
                            }
                        }
                    }

                    if (_diseaseDisappearance < PSISettings.LimitDiseaseLess)
                    {
                        var tooltip = $"{_sickTip}\n{_healthTip}\n" + "Immunity".Translate()
                                                                    + " / " + "PSI.DiseaseProgress".Translate() + ": \n"
                                                                    + _immunity.ToStringPercent() + " / " +
                                                                    _severity.ToStringPercent()
                                                                    + ": \n" + _sickMoodOffset;

                        var color =
                            Statics.Gradient4.Evaluate(_diseaseDisappearance / psiSettings.LimitDiseaseLess);
                        if (barSettings.ShowHealth)
                        {
                            // Regular Sickness
                            barIconList.Add(
                                new IconEntryBar(
                                    Icon.Health,
                                    color,
                                    tooltip));
                        }

                        if (psiSettings.ShowHealth)
                        {
                            // Regular Sickness
                            psiIconList.Add(
                                new IconEntryPSI(
                                    Icon.Health,
                                    color,
                                    viewOpacityCrit));
                        }
                    }
                }
            }
            else if (health?.summaryHealth?.SummaryHealthPercent < 1f)
            {
                string tooltip = "Health".Translate() + ": "
                                                      + health.summaryHealth.SummaryHealthPercent.ToStringPercent();
                var pawnHealth = 1f - Pawn.health?.summaryHealth?.SummaryHealthPercent ?? 1f;

                var color = Statics.Gradient4.Evaluate(pawnHealth);
                if (barSettings.ShowHealth)
                {
                    barIconList.Add(
                        new IconEntryBar(Icon.Health, color, tooltip));
                }

                if (psiSettings.ShowHealth)
                {
                    psiIconList.Add(
                        new IconEntryPSI(
                            Icon.Health,
                            color,
                            viewOpacityCrit));
                }
            }
        }

        // Toxicity buildup
        if (_toxicBuildUpVisible > 0f)
        {
            var color = Statics.Gradient4.Evaluate(_toxicBuildUpVisible);
            if (barSettings.ShowToxicity)
            {
                var tooltip = _toxicTip;

                barIconList.Add(
                    new IconEntryBar(Icon.Toxicity, color, tooltip));
            }

            if (psiSettings.ShowToxicity)
            {
                _ = _toxicTip;

                psiIconList.Add(
                    new IconEntryPSI(
                        Icon.Toxicity,
                        color,
                        viewOpacityCrit));
            }
        }

        string appareltip = null;
        var barAp = false;
        var psiAp = false;

        // Apparel Calc

        // Naked
        if (GetThought(ThoughtDefOf.Naked, out _feelsNaked, out _nakedTip, out _nakedMoodOffset))
        {
            var moodOffsetColor = _nakedMoodOffset.MoodOffsetColor();
            if (barSettings.ShowNaked)
            {
                barIconList.Add(new IconEntryBar(Icon.Naked, moodOffsetColor, _nakedTip));
            }

            if (psiSettings.ShowNaked)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Naked, moodOffsetColor, viewOpacity));
            }
        }
        else
        {
            if (GetThought(
                    ThoughtDefOf.ApparelDamaged,
                    out _,
                    out var apparelTooltip,
                    out _))
            {
                barAp = true;
                psiAp = true;
                appareltip = appareltip == null ? apparelTooltip : $"{appareltip}\n{apparelTooltip}";
            }

            if (GetThought(
                    ThoughtDefOf.HumanLeatherApparelSad,
                    out _,
                    out apparelTooltip,
                    out _))
            {
                barAp = true;
                psiAp = true;
                appareltip = appareltip == null ? apparelTooltip : $"{appareltip}\n{apparelTooltip}";
            }

            if (GetThought(ThoughtDefOf.DeadMansApparel, out _, out apparelTooltip, out _))
            {
                barAp = true;
                psiAp = true;
                appareltip = appareltip == null ? apparelTooltip : $"{appareltip}\n{apparelTooltip}";
            }

            if (barAp && barSettings.ShowApparelHealth)
            {
                barIconList.Add(new IconEntryBar(Icon.ApparelHealth, Textures.ColVermillion, appareltip));
            }

            if (psiAp && psiSettings.ShowApparelHealth)
            {
                psiIconList.Add(new IconEntryPSI(Icon.ApparelHealth, Textures.ColVermillion, viewOpacity));
            }
        }

        // Prostho check only if pawn has any traits
        if (_prostho != 0)
        {
            switch (_prostho)
            {
                case -1:
                    GetThought(
                        ThoughtDefOf.ProsthophobeUnhappy,
                        out _prosthoUnhappy,
                        out _prosthoTooltip,
                        out _prosthoMoodOffset);
                    break;

                case 1:
                    GetThought(
                        ThoughtDefOf.ProsthophileNoProsthetic,
                        out _prosthoUnhappy,
                        out _prosthoTooltip,
                        out _prosthoMoodOffset);
                    break;
            }
        }

        // Bed status
        if (Pawn.ownership.OwnedBed != null)
        {
            GetThought(
                ThoughtDefOf.SharedBed,
                out _bedStatus,
                out _bedStatusTip,
                out _bedStatusMoodOffset);
        }
        else
        {
            _bedStatus = 1;
            _bedStatusTip = "NeedColonistBeds".Translate();
        }

        // Cabin Fever
        if (GetThought(
                ThoughtDefOf.NeedOutdoors,
                out _needOutdoorsMoodLevel,
                out _needOutdoorsTip,
                out _needOutdoorsMoodOffset))
        {
            var moodOffset = _needOutdoorsMoodOffset.MoodOffsetColor();
            if (barSettings.ShowCabinFever)
            {
                var tooltip = _needOutdoorsTip;
                barIconList.Add(new IconEntryBar(Icon.CabinFever, moodOffset, tooltip));
            }

            if (psiSettings.ShowCabinFever)
            {
                psiIconList.Add(new IconEntryPSI(Icon.CabinFever, moodOffset, viewOpacityCrit));
            }
        }

        // Pain
        if (GetThought(_painThought, out _painMoodLevel, out _painTip, out _painMoodOffset))
        {
            var moodOffset = _painMoodOffset.MoodOffsetColor();
            if (barSettings.ShowPain)
            {
                barIconList.Add(new IconEntryBar(Icon.Pain, moodOffset, _painTip));
            }

            if (psiSettings.ShowPain)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Pain, moodOffset, viewOpacityCrit));
            }
        }

        // Night Owl
        if (_isNightOwl && GetThought(
                ThoughtDefOf.NightOwlDuringTheDay,
                out _nightOwlUnhappy,
                out _nightOwlTip,
                out _nightOwlMoodOffset))
        {
            var moodOffset = _nightOwlMoodOffset.MoodOffsetColor();
            if (barSettings.ShowNightOwl)
            {
                barIconList.Add(new IconEntryBar(Icon.NightOwl, moodOffset, _nightOwlTip));
            }

            if (psiSettings.ShowNightOwl)
            {
                psiIconList.Add(new IconEntryPSI(Icon.NightOwl, moodOffset, viewOpacityCrit));
            }
        }

        // Greedy
        if (_hasGreedyTrait && GetThought(
                ThoughtDefOf.Greedy,
                out _greedyThought,
                out _greedyTooltip,
                out _greedyMoodOffset))
        {
            var moodOffsetColor = _greedyMoodOffset.MoodOffsetColor();
            if (barSettings.ShowGreedy)
            {
                barIconList.Add(new IconEntryBar(Icon.Greedy, moodOffsetColor, _greedyTooltip));
            }

            if (psiSettings.ShowGreedy)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Greedy, moodOffsetColor, viewOpacity));
            }
        }

        // Jealous
        if (_hasJealousTrait && GetThought(
                ThoughtDefOf.Jealous,
                out _jealousThought,
                out _jealousTooltip,
                out _jealousMoodOffset))
        {
            var moodOffset = _jealousMoodOffset.MoodOffsetColor();
            if (barSettings.ShowJealous)
            {
                barIconList.Add(new IconEntryBar(Icon.Jealous, moodOffset, _jealousTooltip));
            }

            if (psiSettings.ShowJealous)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Jealous, moodOffset, viewOpacity));
            }
        }

        // Unburied
        if (GetThought(
                ThoughtDefOf.ColonistLeftUnburied,
                out _unburied,
                out _unburiedTip,
                out _unburiedMoodOffset))
        {
            var moodOffset = _unburiedMoodOffset.MoodOffsetColor();
            if (barSettings.ShowLeftUnburied)
            {
                var tooltip = _unburiedTip;
                barIconList.Add(new IconEntryBar(Icon.LeftUnburied, moodOffset, tooltip));
            }

            if (psiSettings.ShowLeftUnburied)
            {
                _ = _unburiedTip;
                psiIconList.Add(new IconEntryPSI(Icon.LeftUnburied, moodOffset, viewOpacity));
            }
        }

        _isAddict = false;
        _withDrawal = false;
        _withDrawalPercent = 0f;
        _addictionLabel = null;
        if (hediffs != null)
        {
            foreach (var hediff in hediffs)
            {
                if (hediff is not Hediff_Addiction)
                {
                    continue;
                }

                _isAddict = true;
                _withDrawalPercent = hediff.Severity;
                _withDrawal = hediff.CurStageIndex > 0;
                if (_addictionLabel.NullOrEmpty())
                {
                    _addictionLabel = hediff.LabelCap;
                }
                else
                {
                    _addictionLabel += $"\n{hediff.LabelCap}";
                }
            }
        }

        if (_isAddict || _drugDesire != 0)
        {
            var color = new Color();
            string tooltip;
            if (_isAddict)
            {
                if (_withDrawal)
                {
                    GetWithdrawalColor(out color);
                }
                else
                {
                    color = Textures.ColVermillion;
                }

                tooltip = !_drugUserLabel.NullOrEmpty() ? $"{_drugUserLabel}\n{_addictionLabel}" : _addictionLabel;
            }
            else
            {
                switch (_drugDesire)
                {
                    case -1:
                        color = Textures.ColSkyBlue;
                        break;

                    case 1:
                        color = Textures.ColYellow;
                        break;

                    case 2:
                        color = Textures.ColOrange;
                        break;
                }

                tooltip = _drugUserLabel;
            }

            if (barSettings.ShowDrunk)
            {
                barIconList.Add(new IconEntryBar(Icon.Drunk, color, tooltip));
            }

            if (psiSettings.ShowDrunk)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Drunk, color, viewOpacityCrit));
            }
        }

        // Humping
        GetThought(
            ThoughtDefOf.WantToSleepWithSpouseOrLover,
            out _wantsToHump,
            out _humpTip,
            out _humpMoodOffset);

        // Bed status
        if (_wantsToHump > -1)
        {
            var moodOffset = _humpMoodOffset.MoodOffsetColor();
            if (barSettings.ShowBedroom)
            {
                barIconList.Add(new IconEntryBar(Icon.Bedroom, moodOffset, _humpTip));
            }

            if (psiSettings.ShowBedroom)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Bedroom, moodOffset, viewOpacityCrit));
            }
        }
        else if (_bedStatus > -1)
        {
            var moodOffset = _bedStatusMoodOffset.MoodOffsetColor();
            if (barSettings.ShowBedroom)
            {
                barIconList.Add(new IconEntryBar(Icon.Bedroom, moodOffset, _bedStatusTip));
            }

            if (psiSettings.ShowBedroom)
            {
                psiIconList.Add(new IconEntryPSI(Icon.Bedroom, moodOffset, viewOpacity));
            }

            // Moods caused by traits
            if (_prosthoUnhappy > -1)
            {
                var offset = _prosthoMoodOffset.MoodOffsetColor();

                switch (_prostho)
                {
                    case 1:
                    {
                        if (barSettings.ShowProsthophile)
                        {
                            barIconList.Add(new IconEntryBar(Icon.Prosthophile, offset, _prosthoTooltip));
                        }

                        if (psiSettings.ShowProsthophile)
                        {
                            psiIconList.Add(new IconEntryPSI(Icon.Prosthophile, offset, viewOpacity));
                        }

                        break;
                    }
                    case -1:
                    {
                        if (barSettings.ShowProsthophobe)
                        {
                            barIconList.Add(new IconEntryBar(Icon.Prosthophobe, offset, _prosthoTooltip));
                        }

                        if (psiSettings.ShowProsthophobe)
                        {
                            psiIconList.Add(new IconEntryPSI(Icon.Prosthophobe, offset, viewOpacity));
                        }

                        break;
                    }
                }
            }
        }

        BarIconList = barIconList.OrderBy(x => x.Icon).ToList();
        PSIIconList = psiIconList.OrderBy(x => x.Icon).ToList();
    }
}