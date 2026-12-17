using System;
using CheatMenu.Core;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;

namespace CheatMenu.Adapters;

/// <summary>
/// Makes Instant travel work on foot. Every trip's time and the map's time labels go through
/// VehicleConfig.GetEffectiveTimeCoeff, so the hook sets it to 0 while the survivor has the cheat's travel attribute.
/// Fails soft: the game keeps its own travel time.
/// </summary>
internal static class TravelPatch
{
    private static PatchKit? _hooks;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;
        hooks.Patch(typeof(TravelPatch), typeof(VehicleConfig), nameof(VehicleConfig.GetEffectiveTimeCoeff), postfix: nameof(AfterCoeff),
            done: "travel hooked: Instant travel works on foot", consequence: "Instant travel only works with a vehicle");
    }

    private static void AfterCoeff(ref float __result)
    {
        try
        {
            if (__result <= 0f || !BaseSingleton<BattleLogicWorld>.IsInstanceCreated) return;

            var role = BaseSingleton<BattleLogicWorld>.Instance?._AgentManager?.GetLeadingRole();

            if (role == null || AgentTools.GetAgentComponent<AttributeComponent>(role) is not { } attrs) return;

            __result = TravelTime.Coeff(__result, attrs.GetTotalValue_Float(AttrName.VehicleTravelTimeReduce_Ratio));
        }
        catch (Exception ex)
        {
            _hooks?.Fail("in the Instant travel hook, the trip takes its usual time", ex);
        }
    }
}
