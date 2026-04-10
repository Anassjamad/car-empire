using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class TopDownMove : MonoBehaviour
{
    public InvisibleJoystick input;
    public Transform visual;              // je model child
    public Transform cam;                 // main camera (optioneel)

    [Header("Speed")]
    public float maxSpeed = 6.0f;         // topsnelheid
    public float accel = 18f;             // oppakken
    public float decel = 24f;             // stoppen (hoger = snappier)
    public bool speedFromInputStrength = true; // PizzaReady-gevoel

    [Header("Rotation")]
    public float turnSpeed = 14f;         // smooth look
    public bool rotateWithCamera = true;  // richting relatief aan camera

    [Header("Ground")]
    public float gravity = -30f;

    CharacterController _cc;
    Vector3 _vel;       // xz velocity
    float _yVel;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        if (!visual) visual = transform;
        if (!cam && Camera.main) cam = Camera.main.transform;
    }

    void Update()
    {
        Vector2 stick = input ? input.Output : Vector2.zero;

        // Maak input richting in wereldruimte
        Vector3 dir = new Vector3(stick.x, 0, stick.y);

        if (rotateWithCamera && cam)
        {
            Vector3 f = cam.forward; f.y = 0; f.Normalize();
            Vector3 r = cam.right; r.y = 0; r.Normalize();
            dir = (r * stick.x + f * stick.y);
        }

        float strength = Mathf.Clamp01(new Vector2(stick.x, stick.y).magnitude);
        if (dir.sqrMagnitude > 0.0001f) dir.Normalize();

        float targetSpeed = speedFromInputStrength ? (maxSpeed * strength) : (strength > 0 ? maxSpeed : 0f);
        Vector3 targetVel = dir * targetSpeed;

        float rate = (targetVel.magnitude > _vel.magnitude) ? accel : decel;
        _vel = Vector3.MoveTowards(_vel, targetVel, rate * Time.deltaTime);

        // Gravity
        if (_cc.isGrounded && _yVel < 0f) _yVel = -2f;
        _yVel += gravity * Time.deltaTime;

        Vector3 move = new Vector3(_vel.x, _yVel, _vel.z);
        _cc.Move(move * Time.deltaTime);

        // Rotate visual richting beweging
        if (_vel.sqrMagnitude > 0.05f)
        {
            Vector3 lookDir = new Vector3(_vel.x, 0, _vel.z).normalized;
            Quaternion targetRot = Quaternion.LookRotation(lookDir, Vector3.up);
            visual.rotation = Quaternion.Slerp(visual.rotation, targetRot, Time.deltaTime * turnSpeed);
        }
    }
}
