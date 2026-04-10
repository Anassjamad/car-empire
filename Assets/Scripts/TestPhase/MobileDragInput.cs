using UnityEngine;

public class MobileDragInput : MonoBehaviour
{
    public float sensitivity = 1.0f; // hoger = sneller naar links/rechts
    public float Horizontal { get; private set; }

    Vector2 _lastPos;
    bool _dragging;

    void Update()
    {
        Horizontal = 0f;

#if UNITY_EDITOR
        // Mouse als touch in editor
        if (Input.GetMouseButtonDown(0)) { _dragging = true; _lastPos = Input.mousePosition; }
        if (Input.GetMouseButtonUp(0)) _dragging = false;

        if (_dragging)
        {
            Vector2 pos = Input.mousePosition;
            Vector2 delta = pos - _lastPos;
            _lastPos = pos;

            Horizontal = (delta.x / Screen.width) * sensitivity;
        }
#else
        if (Input.touchCount > 0)
        {
            var t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Began)
            {
                _dragging = true;
                _lastPos = t.position;
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                _dragging = false;
            }
            else if (_dragging && (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary))
            {
                Vector2 delta = t.position - _lastPos;
                _lastPos = t.position;

                Horizontal = (delta.x / Screen.width) * sensitivity;
            }
        }
#endif
    }
}
