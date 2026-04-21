using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ThirdPersonController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSmoothTime = 0.08f;
    [SerializeField] private float gravity = -18f;
    [SerializeField] private float jumpHeight = 1.2f;

    [Header("Camera")]
    [SerializeField] private Transform cameraArm;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float pitchMin = -25f;
    [SerializeField] private float pitchMax = 55f;
    [SerializeField] private float cameraDistance = 4f;
    [SerializeField] private float cameraHeight = 1.6f;

    [Header("Animator")]
    [SerializeField] private Animator gotchiAnimator;

    private CharacterController _cc;
    private float _yaw;
    private float _pitch = 10f;
    private float _turnVelocity;
    private Vector3 _verticalVelocity;

    private static readonly int IsMoving   = Animator.StringToHash("IsMoving");
    private static readonly int DirectionZ = Animator.StringToHash("DirectionZ");
    private static readonly int DirectionX = Animator.StringToHash("DirectionX");
    private static readonly int JumpHash   = Animator.StringToHash("Jump");

    private void Start()
    {
        _cc = GetComponent<CharacterController>();
        _yaw = transform.eulerAngles.y;
    }

    private void Update()
    {
        UpdateCamera();
        UpdateMovement();
    }

    private void UpdateCamera()
    {
        _yaw   += Input.GetAxis("Mouse X") * mouseSensitivity;
        _pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        _pitch  = Mathf.Clamp(_pitch, pitchMin, pitchMax);

        if (cameraArm == null) return;

        // Arm position tracks the player's upper body
        cameraArm.position = transform.position + Vector3.up * cameraHeight;
        cameraArm.rotation = Quaternion.Euler(_pitch, _yaw, 0f);

        // Push camera back along arm's local -Z
        var cam = cameraArm.GetComponentInChildren<Camera>();
        if (cam != null)
            cam.transform.localPosition = new Vector3(0f, 0f, -cameraDistance);
    }

    private void UpdateMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        var inputDir = new Vector3(h, 0f, v);
        bool hasInput = inputDir.sqrMagnitude > 0.01f;

        // Gravity & grounded check
        if (_cc.isGrounded && _verticalVelocity.y < 0f)
            _verticalVelocity.y = -4f;

        if (_cc.isGrounded && Input.GetButtonDown("Jump"))
        {
            _verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            gotchiAnimator?.SetTrigger(JumpHash);
        }

        _verticalVelocity.y += gravity * Time.deltaTime;
        _cc.Move(_verticalVelocity * Time.deltaTime);

        if (hasInput)
        {
            // World-space move direction is camera-yaw-relative
            float targetAngle = Mathf.Atan2(inputDir.x, inputDir.z) * Mathf.Rad2Deg + _yaw;
            float angle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetAngle, ref _turnVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            _cc.Move(moveDir.normalized * moveSpeed * Time.deltaTime);
        }

        // Drive Aavegotchi animator
        if (gotchiAnimator != null)
        {
            gotchiAnimator.SetBool(IsMoving, hasInput);
            gotchiAnimator.SetFloat(DirectionZ, hasInput ? Mathf.Abs(v) * 0.7f : 0f, 0.1f, Time.deltaTime);
            gotchiAnimator.SetFloat(DirectionX, hasInput ? h * 0.7f : 0f, 0.1f, Time.deltaTime);
        }
    }
}
