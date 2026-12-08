namespace Content.Shared.Humanoid.Prototypes;

public sealed partial class SpeciesPrototype
{
    /// <summary>
    /// Starlight
    /// Method of eyes coloration used by the species.
    /// </summary>
    [DataField]
    public HumanoidEyeColor EyeColoration { get; private set; } = HumanoidEyeColor.Normal;
}
