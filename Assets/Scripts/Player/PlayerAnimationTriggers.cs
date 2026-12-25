using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();

    private void AnimationTrigger()
    {
        player.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        AudioManager.instance.PlaySFX(2,null);

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);

        BurningAxe_Skill burningAxe = SkillManager.instance.burningAxe;
        bool hitSomeone = false;

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                EnemyStats _target = hit.GetComponent<EnemyStats>();

                if (_target != null && !_target.isDead)
                {
                    hitSomeone = true;
                    player.stats.DoDamage(_target);

                    if (burningAxe.isBurning)
                        burningAxe.BurnTarget(_target);
                }

                ItemData_Equipment weaponData = Inventory.instance.GetEquipment(EquipmentType.Weapon);

                if (weaponData != null)
                    weaponData.Effect(_target.transform);


            }
        }

        if (hitSomeone)
            burningAxe.CountHit();
    }
    private void ThrowSword()
    {
        SkillManager.instance.sword.CreateSword();
    }
}
