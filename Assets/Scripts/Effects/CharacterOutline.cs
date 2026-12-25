using UnityEngine;

// Tells the outline shader which part of the sprite sheet is in use, otherwise pixels of the next animation frame get an outline too
[RequireComponent(typeof(SpriteRenderer))]
public class CharacterOutline : MonoBehaviour
{
    private static readonly int SpriteArea = Shader.PropertyToID("_SpriteArea");

    private SpriteRenderer characterRenderer;
    private MaterialPropertyBlock properties;
    private Sprite shownSprite;

    private void Awake()
    {
        characterRenderer = GetComponent<SpriteRenderer>();
        properties = new MaterialPropertyBlock();
    }

    private void LateUpdate()
    {
        Sprite sprite = characterRenderer.sprite;

        if (sprite == shownSprite || sprite == null)
            return;

        shownSprite = sprite;

        Rect rect = sprite.rect;
        float width = sprite.texture.width;
        float height = sprite.texture.height;

        characterRenderer.GetPropertyBlock(properties);
        properties.SetVector(SpriteArea, new Vector4(rect.xMin / width, rect.yMin / height, rect.xMax / width, rect.yMax / height));
        characterRenderer.SetPropertyBlock(properties);
    }
}
