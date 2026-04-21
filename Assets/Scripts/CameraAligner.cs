using UnityEngine;
using UnityEngine.UIElements;

// Positions the camera so the 3D gotchi appears centered inside
// the left-viewport UI element, regardless of screen resolution.
public class CameraAligner : MonoBehaviour
{
    [SerializeField] private Camera _camera;
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private float _gotchiWorldY = 1f;   // world-space Y of the gotchi's visual center
    [SerializeField] private float _cameraDistance = 10f;

    private VisualElement _viewport;

    private void Start()
    {
        _viewport = _uiDocument.rootVisualElement.Q("gotchi-viewport");
        if (_viewport != null)
            _viewport.RegisterCallback<GeometryChangedEvent>(OnLayoutChanged);
    }

    private void OnLayoutChanged(GeometryChangedEvent _)
    {
        Align();
    }

    private void Align()
    {
        if (_camera == null || _viewport == null) return;

        var rect = _viewport.worldBound;
        if (rect.width <= 0 || rect.height <= 0) return;

        // UI Toolkit Y is top-down; Unity screen Y is bottom-up
        float screenX = rect.center.x;
        float screenY = Screen.height - rect.center.y;

        // Half-extents of the view frustum at cameraDistance
        float halfVFov = Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float halfHFov = halfVFov * _camera.aspect;

        // Normalised device coords of the viewport centre (-1..1)
        float ndcX = (screenX / Screen.width)  * 2f - 1f;
        float ndcY = (screenY / Screen.height) * 2f - 1f;

        // Camera position that puts the gotchi at (0, _gotchiWorldY, 0)
        // centred on the viewport element
        float cx = -ndcX * halfHFov * _cameraDistance;
        float cy = _gotchiWorldY - ndcY * halfVFov * _cameraDistance;

        _camera.transform.position = new Vector3(cx, cy, -_cameraDistance);
    }
}
