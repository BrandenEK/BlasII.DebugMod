using BlasII.ModdingAPI;
using HarmonyLib;
using Il2CppTGK.Game.Components;
using Il2CppTGK.Game.Components.Attack.Data;
using Il2CppTGK.Game.Components.StatsSystem;
using System.Text;

namespace BlasII.DebugMod.InfoDisplay;

class DamageInfoHelper
{
    public static AttackData CreateAttackData(AttackInfo attackInfo, StatsComponent stats)
    {
        var data = attackInfo.attack;
        string id = attackInfo.attackID?.name;
        int damage = attackInfo.accumulatedDamage;
        int crit = 0;
        if (attackInfo.physicalCrit)
            crit |= 1;
        if (attackInfo.elementalCrit)
            crit |= 2;

        var sb = new StringBuilder();

        if (data.physicalAttackSources != null)
        {
            for (int i = 0; i < data.physicalAttackSources.Count; i++)
            {
                var source = data.physicalAttackSources[i];
                int resist = stats.GetResistance(source.attackType);

                sb.Append(source.attackType.name);
                sb.Append(": ");
                sb.Append(source.baseDamage);

                if (resist != 0)
                    sb.Append($" ({resist}%)");

                sb.AppendLine();
            }
        }

        if (data.elementalAttackSources != null)
        {
            for (int i = 0; i < data.elementalAttackSources.Count; i++)
            {
                var source = data.elementalAttackSources[i];
                int resist = stats.GetResistance(source.attackType);

                sb.Append(source.attackType.name);
                sb.Append(": ");
                sb.Append(source.baseDamage);

                if (resist != 0)
                    sb.Append($" ({resist}%)");

                sb.AppendLine();
            }
        }

        sb = sb.Replace(" Attack", string.Empty).Replace("Damage", string.Empty);
        return new AttackData(id, damage, sb.ToString(), crit);
    }
}

[HarmonyPatch(typeof(AttackReceivedBlackboard), nameof(AttackReceivedBlackboard.OnAttackReceived))]
class AttackReceivedBlackboard_OnAttackReceived_Patch
{
    public static void Postfix(AttackReceivedBlackboard __instance, AttackInfo attackInfo)
    {
        StatsComponent stats = __instance.attackReceiver?.defense?.stats;

        if (stats == null)
        {
            ModLog.Error("Enemy attack receiver has no stats component");
            return;
        }

        var result = DamageInfoHelper.CreateAttackData(attackInfo, stats);
        Main.DebugMod.InfoModule.OnOffense(result);
    }
}

[HarmonyPatch(typeof(PlayerDeathEventBroadcaster), nameof(PlayerDeathEventBroadcaster.OnAttackReceived))]
class PlayerDeathEventBroadcaster_OnAttackReceived_Patch
{
    public static void Postfix(PlayerDeathEventBroadcaster __instance, AttackInfo attackInfo)
    {
        StatsComponent stats = __instance.attackReceiver?.defense?.stats;

        if (stats == null)
        {
            ModLog.Error("Player attack receiver has no stats component");
            return;
        }

        var result = DamageInfoHelper.CreateAttackData(attackInfo, stats);
        Main.DebugMod.InfoModule.OnDefense(result);
    }
}
