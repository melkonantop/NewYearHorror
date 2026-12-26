using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 3.2f;
    public float runSpeed = 5.2f;
    public float crouchSpeed = 1.55f;
    public float gravity = -18f;
    public float mouseSensitivity = 2f;
    public Transform cameraPivot;

    private CharacterController controller;
    private float pitch;
    private float verticalVelocity;
    private bool hidden;
    private bool crouching;
    private Vector3 hiddenExitPosition;
    private bool hiddenSafe;
    private float standingHeight = 1.75f;

    public bool IsHidden => hidden;
    public bool IsHiddenSafe => hidden && hiddenSafe;
    public bool IsRunning => !crouching && Input.GetKey(KeyCode.LeftShift);

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        standingHeight = controller.height;
        if (cameraPivot == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) cameraPivot = cam.transform;
        }
    }

    void Start()
    {
        mouseSensitivity = PlayerPrefs.GetFloat("NYH_SENSITIVITY", mouseSensitivity);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = locked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = locked;
        }

        if (hidden)
        {
            if (Input.GetKeyDown(KeyCode.E)) SetHidden(false, hiddenExitPosition);
            return;
        }
        Look();
        Move();
        UpdateCrouch();
    }

    void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked || cameraPivot == null) return;
        transform.Rotate(Vector3.up * Input.GetAxis("Mouse X") * mouseSensitivity);
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * mouseSensitivity, -82f, 82f);
        cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 input = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        float speed = crouching ? crouchSpeed : (Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed);
        Vector3 move = transform.TransformDirection(input) * speed;

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);
    }

    void UpdateCrouch()
    {
        bool wantsCrouch = Input.GetKey(KeyCode.LeftControl);
        if (wantsCrouch == crouching) return;
        crouching = wantsCrouch;
        controller.height = crouching ? standingHeight * 0.58f : standingHeight;
        controller.center = new Vector3(0f, controller.height * 0.5f, 0f);
        if (cameraPivot != null)
            cameraPivot.localPosition = new Vector3(0f, crouching ? 0.95f : 1.55f, 0f);
    }

    public void Respawn(Vector3 position)
    {
        hidden = false;
        hiddenSafe = false;
        verticalVelocity = 0f;
        controller.enabled = false;
        transform.position = position;
        controller.enabled = true;
    }

    public void SetHidden(bool value, Vector3 position, bool safeFromIntruder = true)
    {
        if (value && !hidden)
        {
            hiddenExitPosition = transform.position;
            hidden = true;
            hiddenSafe = safeFromIntruder;
            controller.enabled = false;
            transform.position = position;
            controller.enabled = true;
            if (cameraPivot != null) cameraPivot.localRotation = Quaternion.identity;
        }
        else if (!value && hidden)
        {
            hidden = false;
            controller.enabled = false;
            transform.position = hiddenExitPosition;
            controller.enabled = true;
        }
    }
}
