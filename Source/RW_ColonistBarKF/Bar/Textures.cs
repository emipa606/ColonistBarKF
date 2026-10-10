using JetBrains.Annotations;
using UnityEngine;
using Verse;

namespace ColonistBarKF.Bar;

[StaticConstructorOnStartup]
internal static class Textures
{
    [NotNull] public static readonly Texture2D BgTexGrey =
        ContentFinder<Texture2D>.Get("UI/Widgets/CBKF/DesButBG_grey");

    [NotNull] public static readonly Texture2D BgTexIconPSI =
        SolidColorMaterials.NewSolidColorTexture(new Color(0f, 0f, 0f, 0.8f));

    [NotNull] public static readonly Texture2D BgTexVanilla =
        ContentFinder<Texture2D>.Get("UI/Widgets/CBKF/DesButBG_vanilla");

    public static readonly Color ColBlue = new Color32(0, 114, 178, 255);

    public static readonly Color ColBlueBg = new Color32(0, 114, 178, 80);

    public static readonly Color ColBlueishGreen = new Color32(0, 158, 115, 255);

    public static readonly Color ColBlueishGreenBg = new Color32(0, 158, 115, 60);

    public static readonly Color ColOrange = new Color32(177, 123, 0, 255);

    public static readonly Color ColOrangeBg = new Color32(177, 123, 0, 60);

    public static readonly Color ColorNeutralSoft = new(0.6f, 0.6f, 0.6f, 0.3f);

    public static readonly Color ColReddishPurple = new Color32(204, 121, 167, 255);

    public static readonly Color ColSkyBlue = new Color32(92, 180, 230, 255);

    public static readonly Color ColSkyBlueBg = new Color32(92, 180, 230, 80);

    public static readonly Color ColVermillion = new Color32(204, 63, 0, 255);

    public static readonly Color ColYellow = new Color32(176, 179, 0, 255);

    // Color-blind palette
    public static readonly Color ColYellowBg = new Color32(176, 179, 0, 60);

    [NotNull] public static readonly Texture2D DarkGrayFond =
        SolidColorMaterials.NewSolidColorTexture(new Color(1, 1, 1, 0.05f));

    [NotNull] public static readonly Texture2D DeadColonistTex =
        ContentFinder<Texture2D>.Get("UI/Misc/DeadColonist");

    public static readonly Color FemaleColor = new(1f, 0.64f, 0.8f, 1f);

    [NotNull] public static readonly Texture2D GrayFond =
        SolidColorMaterials.NewSolidColorTexture(new Color(1, 1, 1, 0.07f));

    [NotNull] public static readonly Texture2D GrayLines =
        SolidColorMaterials.NewSolidColorTexture(new Color(1, 1, 1, 0.25f));

    public static readonly Color HighlightColor = new(0.5f, 0.5f, 0.5f, 1f);

    [NotNull] public static readonly Texture2D IconAttacking =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Attacking");

    [NotNull] public static readonly Texture2D IconBurning =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Burning");

    [NotNull] public static readonly Texture2D IconFleeing =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Fleeing");

    [NotNull] public static readonly Texture2D IconIdle = ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Idle");

    [NotNull] public static readonly Texture2D IconMedicalRest =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/MedicalRest");

    [NotNull] public static readonly Texture2D IconMentalStateAggro =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/MentalStateAggro");

    [NotNull] public static readonly Texture2D IconMentalStateNonAggro =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/MentalStateNonAggro");

    [NotNull] public static readonly Texture2D IconSleeping =
        ContentFinder<Texture2D>.Get("UI/Icons/ColonistBar/Sleeping");

    public static readonly Color MaleColor = new(0.52f, 0.75f, 0.92f, 1f);

    [NotNull] public static readonly Texture2D MoodBgTex =
        SolidColorMaterials.NewSolidColorTexture(new Color(0f, 0f, 0f, 0.4f));

    [NotNull] public static readonly Texture2D MoodBreakTex =
        SolidColorMaterials.NewSolidColorTexture(new Color(0.1f, 0.2f, 0.22f, 0.8f));

    [NotNull] public static readonly Texture2D MoodNeutralBgTex =
        SolidColorMaterials.NewSolidColorTexture(ColorNeutralSoft);

    [NotNull] public static readonly Texture2D MoodNeutralTex =
        SolidColorMaterials.NewSolidColorTexture(Color.white);

    [NotNull] public static readonly Texture2D MoodTargetTex =
        SolidColorMaterials.NewSolidColorTexture(new Color(0.7f, 0.9f, 0.95f, 0.7f));

    [NotNull] public static readonly Texture2D RedHover =
        SolidColorMaterials.NewSolidColorTexture(new Color(0.7f, 0, 0, 0.12f));

    [NotNull] public static readonly Texture2D SelectedTex =
        ContentFinder<Texture2D>.Get("UI/Overlays/SelectionBracketGUI");

    [NotNull] public static readonly Texture2D VanillaMoodBgTex =
        SolidColorMaterials.NewSolidColorTexture(new Color(0.4f, 0.47f, 0.53f, 0.44f));

    public static Color Color05AndLess = new(0.8f, 0.75f, 0.59f);

    public static Color ColorNeutralStatus = new(0.8f, 0.8f, 0.8f);

    public static Color ColorNeutralStatusOpaque = new(0.8f, 0.8f, 0.8f, 0.8f);

    [NotNull] public static Material HairMat;
    [NotNull] public static Texture2D ResolvedIcon;

    [NotNull] public static Material SkinMat;

    [NotNull] public static Material TargetMat;
}