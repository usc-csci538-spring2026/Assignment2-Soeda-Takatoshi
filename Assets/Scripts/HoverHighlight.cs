using UnityEngine;
using UnityEngine.InputSystem;

/// Simple interaction: hover the mouse over the object to highlight it.
public class HoverHighlight : MonoBehaviour
{
    [SerializeField] private Color highlightColor = Color.yellow;
    [SerializeField] private Camera hoverCamera;

    private Renderer cachedRenderer;
    private Color originalColor;
    private bool hasRenderer;
    private bool isHovered;

    private void Awake()
    {
        // store the starting color.
        cachedRenderer = GetComponent<Renderer>();
        if (cachedRenderer != null)
        {
            hasRenderer = true;
            originalColor = cachedRenderer.material.color;
        }

    }

    private void Update()
    {
        if (!hasRenderer || hoverCamera == null) return;

        // Raycast from the mouse position to detect hover (new Input System).
        if (Mouse.current == null) return;
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = hoverCamera.ScreenPointToRay(mousePos);
        bool hitThis = false;

        if (Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity))
        {
            // Check if the raycast hit this GameObject.
            hitThis = hitInfo.collider != null && hitInfo.collider.gameObject == gameObject;
        }

        if (hitThis && !isHovered)
        {
            // Mouse is now hovering
            isHovered = true;
            cachedRenderer.material.color = highlightColor;
        }
        else if (!hitThis && isHovered)
        {
            // Mouse is no longer hovering
            isHovered = false;
            cachedRenderer.material.color = originalColor;
        }
    }
}
