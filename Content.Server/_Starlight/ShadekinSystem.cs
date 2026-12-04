using Content.Goobstation.Shared.LightDetection.Components;
using Content.Shared.Alert;
using Content.Goobstation.Shared.LightDetection.Systems;
using Content.Shared._Starlight;
using Content.Server.Chat.Managers;
using Robust.Shared.Player;
using Content.Shared.Chat;
using Content.Shared.EntityEffects;
using Content.Shared.Movement.Systems;


namespace Content.Server._Starlight;

public sealed partial class ShadekinSystem : EntitySystem
{
    [Dependency] private AlertsSystem _alerts = default!;
    [Dependency] private IChatManager _chatManager = default!;
    [Dependency] private SharedEntityEffectsSystem _effects = default!;

    [SubscribeLocalEvent]
    private void OnInit(EntityUid uid, ShadekinComponent component, ComponentStartup args)
    {
        UpdateAlert(uid, component);
    }

    [SubscribeLocalEvent]
    private void OnShadekinAlert(Entity<ShadekinComponent> ent, ref ShadekinAlertEvent args)
    {
        if (args.Handled)
            return;

        if (TryComp<ActorComponent>(ent.Owner, out var actor))
        {
            var msg = Loc.GetString("shadekin-alert-" + (short)ent.Comp.CurrentState);
            _chatManager.ChatMessageToOne(ChatChannel.Notifications, msg, msg, EntityUid.Invalid, false, actor.PlayerSession.Channel);
        }
        args.Handled = true;
    }

    [SubscribeLocalEvent]
    private void OnLightLevelUpdate(Entity<ShadekinComponent> entity, ref LightLevelUpdated args)
    {
        if(!TryComp(entity,  out LightDetectionComponent? light))
            return;

        if (CheckThreshold(entity.Owner, entity.Comp, light, ref args))
        {
            if(entity.Comp.StateEffects.TryGetValue(entity.Comp.CurrentState, out var stateEffect) && stateEffect.OnEnter is { }  effects)
                _effects.TryApplyEffects(entity, effects);
        }
    }

    #region Helper Methods

    public void UpdateAlert(EntityUid uid, ShadekinComponent component)
    {
        _alerts.ShowAlert(uid, component.ShadekinAlert, (short)component.CurrentState);
    }

    private bool CheckThreshold(EntityUid uid,ShadekinComponent shadekin, LightDetectionComponent light,ref LightLevelUpdated ev)
    {
        var newState = shadekin.CurrentState;

        if(!light.OnLight)
            newState = ShadekinState.Dark;
        else
        {
            foreach (var ( lightLevel,  state) in shadekin.Thresholds)
            {
                if (lightLevel.Float() <= ev.NewLightLevel)
                {
                    newState = state;
                }
            }
        }

        UpdateAlert(uid, shadekin);
        if (newState == shadekin.CurrentState)
            return false;

        if(shadekin.StateEffects.TryGetValue(shadekin.CurrentState, out var stateEffect) && stateEffect.OnExit is { }  effects)
            _effects.TryApplyEffects(uid, effects);

        shadekin.CurrentState = newState;
        DirtyField(uid, shadekin, nameof(ShadekinComponent.CurrentState));
        return true;
    }

    #endregion
}
