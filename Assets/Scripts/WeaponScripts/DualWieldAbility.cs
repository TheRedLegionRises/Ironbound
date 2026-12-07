using Unity.Mathematics;
using UnityEngine;

[CreateAssetMenu(
    fileName = "New Dual Wield Ability",
    menuName = "IRONBOUND/Weapon Abilities/Dual Wield"
)]
public class DualWieldAbility : WeaponAbility
{
    //Attacking enemy
    public override void OnBeforePlayerAttack(EnemyAI target, ref int damage, ref float armorPenetration)
    {
        float tempDamage = damage;
        damage = Mathf.RoundToInt(tempDamage * 1.5f);
    }

    //Attacking player
    public override void OnBeforeEnemyAttack(PlayerCombat combat, ref int damage, ref float armorPenetration)
    {
        float tempDamage = damage;
        damage = Mathf.RoundToInt(tempDamage * 1.5f);
    }
}
