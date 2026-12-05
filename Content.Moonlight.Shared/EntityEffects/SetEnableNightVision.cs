using Content.Shared.EntityEffects;
using Content.Shared.NightVision;
using Content.Shared.Overlays;

namespace Content.Moonlight.Shared.EntityEffects;

public sealed partial class SetEnableNightVision : EntityEffectBase<SetEnableNightVision>
{
    [DataField(required: true)]
    public bool Enabled;
}

public sealed partial class SetEnableNightVisionSystem : EntityEffectSystem<NightVisionComponent, SetEnableNightVision>
{
    [Dependency] private SharedNightVisionSystem _nightVision = default!;

    protected override void Effect(Entity<NightVisionComponent> ent, ref EntityEffectEvent<SetEnableNightVision> args)
    {
        _nightVision.SetEnabled(ent.Owner, args.Effect.Enabled);
    }
}
