using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosive_Controller : MonoBehaviour
{
    private Animator animator;
    private CharacterStats ownerStats;
    private float growSpeed = 15;
    private float maxSize = 6;
    private float explosionRadius;

    private bool canGrow = true;

    private void Update()
    {
        if(canGrow)
            transform.localScale = Vector2.Lerp(transform.localScale, new Vector2(maxSize, maxSize), growSpeed * Time.deltaTime);

        if (maxSize - transform.localScale.x < .5f)
        {
            canGrow = false;
            animator.SetTrigger("Explode");
        }

    }


    public void SetupExplosive(CharacterStats _ownerStats,float _growSpeed,float _maxSize,float _radius)
    {
        animator= GetComponent<Animator>();

        ownerStats= _ownerStats;
        growSpeed= _growSpeed;
        maxSize= _maxSize;
        explosionRadius = _radius;
    }

    private void AnimationExplodeEvent()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

        foreach (var hit in colliders)
        {
            if (hit.GetComponent<CharacterStats>() != null)
            {

                hit.GetComponent<Entity>().SetupKnockbackDirection(transform);
                ownerStats.DoDamage(hit.GetComponent<CharacterStats>());


                hit.GetComponent<Player>()?.fx.ScreenShake(new Vector3(2, 2));
            }
        }
    }

    private void SelfDestroy() => Destroy(gameObject);
}
