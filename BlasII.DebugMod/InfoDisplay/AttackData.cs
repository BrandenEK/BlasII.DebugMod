
namespace BlasII.DebugMod.InfoDisplay;

public class AttackData(string id, int damage, string types, int crit)
{
    public string ID { get; } = id;

    public int Damage { get; } = damage;

    public string Types { get; } = types;

    public int Crit { get; } = crit;
}
