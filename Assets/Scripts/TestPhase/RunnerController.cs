using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RunnerController : MonoBehaviour
{
    [Header("Refs")]
    public MobileDragInput input;
    public Transform visual; // jouw mesh/character model (voor tilt/rotate)

    [Header("Movement")]
    public float forwardSpeed = 6.5f;
    public float strafeSpeed = 10f;
    public float strafeSmooth = 12f;

    [Header("Lane/Bounds")]
    public float xMin = -2.5f;
    public float xMax = 2.5f;

    [Header("Gravity")]
    public float gravity = -30f;

    [Header("Juice")]
    public float maxLeanAngle = 12f;
    public float leanSmooth = 10f;
    public float turnYawAngle = 8f;     // klein beetje yaw voor “sturen”
    public float yawSmooth = 10f;

    CharacterController _cc;
    float _strafeVel;    // smooth strafe
    float _verticalVel;  // gravity
    float _currentLean;
    float _currentYaw;

    void Awake()
    {
        _cc = GetComponent<CharacterController>();
        if (!input) input = FindObjectOfType<MobileDragInput>();
        if (!visual) visual = transform;
    }

    void Update()
    {
        // 1) Input → target strafe
        float targetStrafe = input ? input.Horizontal * strafeSpeed : 0f;
        _strafeVel = Mathf.Lerp(_strafeVel, targetStrafe, Time.deltaTime * strafeSmooth);

        // 2) Gravity
        if (_cc.isGrounded && _verticalVel < 0f) _verticalVel = -2f;
        _verticalVel += gravity * Time.deltaTime;

        // 3) Move
        Vector3 move = new Vector3(_strafeVel, _verticalVel, forwardSpeed);

        // CharacterController.Move gebruikt world units per frame
        _cc.Move(move * Time.deltaTime);

        // 4) Clamp X (na de move)
        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x, xMin, xMax);
        transform.position = p;

        // 5) Visual lean/yaw (alleen model laten kantelen)
        float leanTarget = Mathf.Clamp(-_strafeVel / strafeSpeed, -1f, 1f) * maxLeanAngle;
        _currentLean = Mathf.Lerp(_currentLean, leanTarget, Time.deltaTime * leanSmooth);

        float yawTarget = Mathf.Clamp(_strafeVel / strafeSpeed, -1f, 1f) * turnYawAngle;
        _currentYaw = Mathf.Lerp(_currentYaw, yawTarget, Time.deltaTime * yawSmooth);

        visual.localRotation = Quaternion.Euler(_currentLean, _currentYaw, 0f);
    }
}
