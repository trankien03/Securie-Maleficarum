using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AfterImageFX : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private float fadeSpeed;


    public void SetupAfterImage(float _fadeSpeed, Sprite _sprite)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = _sprite;
        fadeSpeed = _fadeSpeed;


    }

    private void Update()
    {
        float alpha = spriteRenderer.color.a - fadeSpeed * Time.deltaTime;
        spriteRenderer.color = new Color(spriteRenderer.color.r, spriteRenderer.color.g, spriteRenderer.color.b, alpha);


        if (spriteRenderer.color.a <= 0)
            Destroy(gameObject);
    }
}
