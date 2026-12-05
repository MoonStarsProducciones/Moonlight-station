namespace Content.Trauma.Shared.LightDetection;

public sealed partial class LightSpeedModifierComponent
{
    /// <summary>
    /// Inverte a condição então se for acima do valor do requiredLightLevel
    /// ele vai colocar o modificador
    /// </summary>
    [DataField(required:false)]
    public bool Invert = false;
}
