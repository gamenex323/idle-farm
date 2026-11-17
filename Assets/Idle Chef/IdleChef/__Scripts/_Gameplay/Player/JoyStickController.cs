
namespace IdleChef
{
using IdleChef;
using Sirenix.OdinInspector;
using UnityEngine;

public class JoyStickController : MonoBehaviour
{
    [SerializeField] private VariableJoystick joystick;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private AnimationsControlls animationsControlls;

    [SerializeField] private float moveSpeed;
    [SerializeField] private float rotationSpeed;

    [SerializeField] private Transform camera;

    private Vector3 direction;

    private bool _canMove = true;

    private float currentSpeed;


    [SerializeField] private Transform playerSkin, hoverBoard;
   
    public enum UpdateType
    {
        Normal, Fixed, Late
    }

    public UpdateType updateType;
    
    
    private void OnEnable()
    {
        IdleChefEventController.onCameraPanStart += OnCameraPan;
        IdleChefEventController.cameraPanComplete += OnCameraPanComplete;
        IdleChefEventController.OnSpeedBooster += OnSpeedBoost;
        IdleChefEventController.OnSpeedBoosterComplete += OnSpeedBoostComplete;
    }

    private void OnDisable()
    {
        IdleChefEventController.onCameraPanStart -= OnCameraPan;
        IdleChefEventController.cameraPanComplete -= OnCameraPanComplete;
        IdleChefEventController.OnSpeedBooster -= OnSpeedBoost;
        IdleChefEventController.OnSpeedBoosterComplete -= OnSpeedBoostComplete;
    }
    
    
    private void Update()
    {
        if (updateType == UpdateType.Normal)
        {
            Movement(Time.deltaTime);
            Rotation();
            ControlWalkAnimation();
        }
    }

    private void FixedUpdate()
    {
        if (updateType == UpdateType.Fixed)
        {
            Movement(Time.fixedDeltaTime);
            Rotation();
            ControlWalkAnimation();
        }
    }

    private void LateUpdate()
    {
        if (updateType == UpdateType.Late)
        {
            Movement(Time.deltaTime);
            Rotation();
            ControlWalkAnimation();
        }
    }

    // [SmoothMove] Moves in the joystick direction (camera-relative) instead of "forward", eases speed up/down
    // and turns smoothly. Speed is no longer tied to the frame time (it was moveSpeed * deltaTime, so it changed
    // with the frame rate); 1/60 keeps the same top speed the game had at 60 fps.
    private Vector3 _vel;
    // [SmoothMove v2] snappier start, quick clean stop, faster turn that eases at the end (no robotic snapping)
    private const float Accel = 16f;      // reach full speed in ~0.06 s
    private const float Decel = 28f;      // stop in ~0.035 s, no sliding
    private const float TurnSpeed = 1200f; // max degrees per second
    // same top speed as before: the old code multiplied by the step time of its update loop
    float SpeedScale => updateType == UpdateType.Fixed ? Time.fixedDeltaTime : 1f / 60f;

    void Movement(float deltaTime)
    {
        if (!rb.interpolation.Equals(RigidbodyInterpolation.Interpolate)) rb.interpolation = RigidbodyInterpolation.Interpolate;
        Vector3 target = Vector3.zero;
        if (_canMove)
        {
            float mag = Mathf.Clamp01(joystick.Direction.magnitude);
            if (mag > 0.05f)
            {
                var input = new Vector3(joystick.Horizontal, 0, joystick.Vertical).normalized;
                var dir = Quaternion.Euler(0, camera.eulerAngles.y, 0) * input;
                target = dir * mag * moveSpeed * SpeedScale;
            }
        }
        float rate = target.sqrMagnitude > _vel.sqrMagnitude ? Accel : Decel;
        // turning while running keeps speed (only the direction changes), like Crop to Craft
        if (target.sqrMagnitude > 0.0001f && _vel.sqrMagnitude > 0.0001f)
            _vel = Vector3.RotateTowards(_vel, target, Mathf.Deg2Rad * TurnSpeed * 1.5f * Time.deltaTime, 0f);
        _vel = Vector3.MoveTowards(_vel, target, moveSpeed * SpeedScale * rate * Time.deltaTime);
        if (!_canMove) _vel = Vector3.zero;
        direction = _vel;
        rb.linearVelocity = new Vector3(_vel.x, 0, _vel.z);
    }

    void Rotation()
    {
        if (joystick.Direction.magnitude > 0.1f && _canMove)
        {
            var goal = Quaternion.Euler(0,
                (Mathf.Atan2(joystick.Horizontal, joystick.Vertical) * Mathf.Rad2Deg) + camera.eulerAngles.y, 0);
            // fast turn that slows down near the end
            float angle = Quaternion.Angle(transform.rotation, goal);
            float step = Mathf.Max(TurnSpeed * .35f, angle * 14f) * Time.deltaTime;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, goal, Mathf.Min(step, TurnSpeed * Time.deltaTime));
        }
    }

    void ControlWalkAnimation()
    {
        animationsControlls.SetBool("walk",joystick.Direction.magnitude >= 0.1f && _canMove && !hoverBoard.gameObject.activeSelf);
    }
    
    void OnCameraPan()
    {
        _canMove = false;
    }

    void OnCameraPanComplete()
    {
        _canMove = true;
    }

    public void SetSpeed(float speed)
    {
        moveSpeed = speed;
    }

    public void SetMoveState(bool state)
    {
        _canMove = state;
    }


    // [Pickups] boosts can now come from two places (booster button + skateboard on the ground);
    // count them so two overlapping boosts don't add +70 twice or leave the speed stuck high.
    private int _speedBoosts;
    public Transform HoverBoard => hoverBoard;
    public bool SpeedBoosted => _speedBoosts > 0;

    public void OnSpeedBoost()
    {
        if (_speedBoosts++ > 0) return;
        currentSpeed = moveSpeed;
        moveSpeed = currentSpeed + 70;
        playerSkin.localPosition += new Vector3(0,0.2f,0);
        hoverBoard.gameObject.SetActive(true);
    }

    public void OnSpeedBoostComplete()
    {
        if (_speedBoosts == 0) return;
        if (--_speedBoosts > 0) return;
        moveSpeed = currentSpeed;
        playerSkin.localPosition -= new Vector3(0,0.2f,0);
        hoverBoard.gameObject.SetActive(false);
    }
    
}

}