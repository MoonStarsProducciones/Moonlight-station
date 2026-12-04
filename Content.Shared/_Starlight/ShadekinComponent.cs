using Content.Shared.Alert;
using Content.Shared.EntityEffects;
using Content.Shared.FixedPoint;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Starlight;

[RegisterComponent, NetworkedComponent]
[AutoGenerateComponentState(raiseAfterAutoHandleState: true, fieldDeltas: true)]
public sealed partial class ShadekinComponent : Component
{
    [DataField]
    public ProtoId<AlertPrototype> ShadekinAlert = "Shadekin";

    [ViewVariables(VVAccess.ReadOnly), AutoNetworkedField]
    public ShadekinState CurrentState;

    [ViewVariables(VVAccess.ReadOnly), DataField(required: true)]
    public SortedDictionary<FixedPoint2, ShadekinState> Thresholds = [];

    [ViewVariables(VVAccess.ReadOnly), DataField]
    public SortedDictionary<ShadekinState, ShadekinStateEffects> StateEffects;

}

[DataDefinition]
public partial record struct ShadekinStateEffects()
{
    [DataField(required: false), ViewVariables(VVAccess.ReadOnly),]
    public EntityEffect[]? OnEnter;
    [DataField(required: false), ViewVariables(VVAccess.ReadOnly),]
    public EntityEffect[]? OnExit;
}

[Serializable, NetSerializable]
public enum ShadekinState : byte
{
    Dark = 0,
    Low = 1,
    Normal = 2,
    High = 3,
    Dangerous = 4
}

public sealed partial class ShadekinAlertEvent : BaseAlertEvent;
