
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

    void Movement(float deltaTime)
    {
        if (_canMove)
        {
            direction = transform.forward * joystick.Direction.magnitude;
            rb.linearVelocity = direction * moveSpeed * deltaTime;
        }
        else
        {
            rb.linearVelocity = Vector3.zero;
        }

    }

    void Rotation()
    {
        if (Input.GetMouseButton(0) && joystick.Direction.magnitude > 0.1f && _canMove)
        {
            transform.rotation = Quaternion.Euler(0,
                (Mathf.Atan2(joystick.Horizontal, joystick.Vertical) * Mathf.Rad2Deg) + camera.eulerAngles.y, 0);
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


    public void OnSpeedBoost()
    {
        currentSpeed = moveSpeed;
        moveSpeed = currentSpeed + 70;
        playerSkin.localPosition += new Vector3(0,0.2f,0);
        hoverBoard.gameObject.SetActive(true);
    }

    public void OnSpeedBoostComplete()
    {
        moveSpeed = currentSpeed;
        playerSkin.localPosition -= new Vector3(0,0.2f,0);
        hoverBoard.gameObject.SetActive(false);
    }
    
}

}