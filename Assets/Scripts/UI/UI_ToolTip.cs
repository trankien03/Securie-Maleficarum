using UnityEngine;
using UnityEngine.UI;

public class UI_ToolTip : MonoBehaviour
{
    [SerializeField] private float cursorGap = 24;

    // Puts the tooltip beside the cursor and keeps all of it on the screen.
    // The tooltip has to be active, otherwise its size is not up to date yet.
    public virtual void AdjustPosition()
    {
        RectTransform rect = (RectTransform)transform;
        LayoutRebuilder.ForceRebuildLayoutImmediate(rect);

        float gap = cursorGap * rect.lossyScale.x;
        Vector2 size = Vector2.Scale(rect.rect.size, rect.lossyScale);
        Vector2 mouse = Input.mousePosition;
        Vector2 corner = new Vector2(mouse.x + gap, mouse.y - gap - size.y);

        if (corner.x + size.x > Screen.width)
            corner.x = mouse.x - gap - size.x;
        if (corner.y < 0)
            corner.y = mouse.y + gap;

        corner.x = Mathf.Clamp(corner.x, 0, Mathf.Max(0, Screen.width - size.x));
        corner.y = Mathf.Clamp(corner.y, 0, Mathf.Max(0, Screen.height - size.y));

        transform.position = corner + Vector2.Scale(size, rect.pivot);
    }
}
