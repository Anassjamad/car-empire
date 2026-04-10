using UnityEngine;

public class InvisibleJoystick : MonoBehaviour
{
    [Header("Feel")]
    public float deadZone = 0.10f;          // 0..1 (scherm-normalized)
    public float maxDragRadius = 0.25f;     // 0..1 (hoe ver je moet draggen voor full input)
    public bool fixedOrigin = false;        // false = floating joystick (meest gebruikt)

    public Vector2 Output { get; private set; } // x,y in [-1..1]
    public bool IsTouching { get; private set; }

    Vector2 _origin;
    int _fingerId = -1;

    void Update()
    {
        Output = Vector2.zero;
        IsTouching = false;

#if UNITY_EDITOR
        // Editor test met muis
        if (Input.GetMouseButtonDown(0))
        {
            IsTouching = true;
            _origin = Input.mousePosition;
        }
        else if (Input.GetMouseButton(0))
        {
            IsTouching = true;
        }

        if (IsTouching)
        {
            Vector2 current = Input.mousePosition;
            Vector2 delta = current - _origin;

            float radiusPx = maxDragRadius * Mathf.Min(Screen.width, Screen.height);
            Vector2 v = Vector2.ClampMagnitude(delta / radiusPx, 1f);

            if (v.magnitude < deadZone) v = Vector2.zero;
            Output = v;

            if (!fixedOrigin && Input.GetMouseButtonDown(0))
                _origin = current;
        }
#else
        // Mobile touch
        if (_fingerId == -1)
        {
            if (Input.touchCount > 0)
            {
                var t = Input.GetTouch(0);
                _fingerId = t.fingerId;
                _origin = t.position;
            }
        }

        // Vind touch met fingerId
        int index = -1;
        for (int i = 0; i < Input.touchCount; i++)
            if (Input.GetTouch(i).fingerId == _fingerId) { index = i; break; }

        if (index == -1)
        {
            _fingerId = -1;
            return;
        }

        var touch = Input.GetTouch(index);
        IsTouching = true;

        if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            _fingerId = -1;
            Output = Vector2.zero;
            IsTouching = false;
            return;
        }

        Vector2 delta2 = touch.position - _origin;
        float radiusPx2 = maxDragRadius * Mathf.Min(Screen.width, Screen.height);
        Vector2 v2 = Vector2.ClampMagnitude(delta2 / radiusPx2, 1f);

        if (v2.magnitude < deadZone) v2 = Vector2.zero;
        Output = v2;

        // floating joystick: origin schuift een beetje mee als je ver door blijft slepen
        if (!fixedOrigin && v2.magnitude > 0.95f)
            _origin = Vector2.Lerp(_origin, touch.position, 0.35f);
#endif
    }
}
