using UnityEngine;
using UnityEngine.InputSystem;
public class VoxelSelector : MonoBehaviour
{
    public Camera viewCamera;
    public float maxDistance = 20f;
    private Renderer selectedRenderer;
    private Color originalColor;
    void Update()
    {
        ClearSelection();
        if (Mouse.current == null)
        {
            return;
        }
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = viewCamera.ScreenPointToRay( new Vector3( mousePosition.x,mousePosition.y,0) );
        if (Physics.Raycast(ray,out RaycastHit hit,maxDistance))
        {
            selectedRenderer = hit.collider.GetComponent<Renderer>();
            if (selectedRenderer != null)
            {
                originalColor = selectedRenderer.material.color;
                selectedRenderer.material.color = Color.yellow;
            }
        }
    }
    void ClearSelection()
    {
        if (selectedRenderer != null)
        {
            selectedRenderer.material.color = originalColor;
            selectedRenderer = null;
        }
    }
}