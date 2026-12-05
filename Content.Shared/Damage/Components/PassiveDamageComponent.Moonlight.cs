using Content.Medical.Common.Targeting;

namespace Content.Shared.Damage.Components;

public sealed partial class PassiveDamageComponent
{
    /// <summary>
    /// Target body part the damage or heal is going to
    /// </summary>
    [DataField, ViewVariables]
    public TargetBodyPart? TargetPart = TargetBodyPart.All;
}
