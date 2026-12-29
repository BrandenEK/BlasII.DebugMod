using BlasII.ModdingAPI;
using HarmonyLib;
using Il2CppTGK.Game.Components;
using Il2CppTGK.Game.Components.Attack.Data;
using Il2CppTGK.Game.Components.StatsSystem;
using System.Text;

namespace BlasII.DebugMod.InfoDisplay;

[HarmonyPatch(typeof(AttackReceivedBlackboard), nameof(AttackReceivedBlackboard.OnAttackReceived))]
class AttackReceivedBlackboard_OnAttackReceived_Patch
{
    public static void Postfix(AttackReceivedBlackboard __instance, AttackInfo attackInfo)
    {
        StatsComponent stats = __instance.attackReceiver?.defense?.stats;

        if (stats == null)
        {
            ModLog.Error("Attack receiver has no stats component");
            return;
        }

        var data = attackInfo.attack;
        string id = attackInfo.attackID?.name;
        int damage = attackInfo.accumulatedDamage;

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

                sb.Append(source.attackType?.name);
                sb.Append(": ");
                sb.Append(source.baseDamage);

                if (resist != 0)
                    sb.Append($" ({resist}%)");

                sb.AppendLine();
            }
        }

        sb = sb.Replace(" Attack", string.Empty).Replace("Damage", string.Empty);

        var result = new AttackData(id, damage, sb.ToString(), string.Empty);
        Main.DebugMod.InfoModule.OnOffense(result);
    }
}

[HarmonyPatch(typeof(PlayerDeathEventBroadcaster), nameof(PlayerDeathEventBroadcaster.OnAttackReceived))]
class PlayerDeathEventBroadcaster_OnAttackReceived_Patch
{
    public static void Postfix(AttackInfo attackInfo)
    {
        //ModLog.Info("Received hit from PlayerDeathEventBroadcaster");

        string id = attackInfo.attackID?.name;
        int damage = attackInfo.accumulatedDamage;

        var data = attackInfo.attack;

        string physical = string.Empty;
        if (data.physicalAttackSources != null)
        {
            for (int i = 0; i < data.physicalAttackSources.Count; i++)
            {
                physical += $"{data.physicalAttackSources[i].attackType?.name} ";
            }
        }
        physical = physical.Replace(" Attack", string.Empty).Replace("Damage", string.Empty);

        string elemental = string.Empty;
        if (data.elementalAttackSources != null)
        {
            for (int i = 0; i < data.elementalAttackSources.Count; i++)
            {
                elemental += $"{data.elementalAttackSources[i].attackType?.name} ";
            }
        }
        elemental = elemental.Replace(" Attack", string.Empty).Replace("Damage", string.Empty);

        var result = new AttackData(id, damage, physical, elemental);
        Main.DebugMod.InfoModule.OnDefense(result);
    }
}
