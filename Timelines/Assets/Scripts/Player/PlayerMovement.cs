using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Serializable]
    public struct MovementData
    {
        public float moveSpeed;
        public float drag;
    }
    public static PlayerMovement Instance;

    [SerializeField] private InputActionReference _walkActionRef;
    [SerializeField] private InputActionReference _jumpActionRef;

    [SerializeField] private CharacterController m_characterController;
    [SerializeField] private Camera m_camera;
    [SerializeField] private MovementData m_groundedMovement = new MovementData { moveSpeed = 1, drag = 12 };
    [SerializeField] private MovementData m_airMovement = new MovementData { moveSpeed = 1, drag = 12 };
    [SerializeField] private float m_runMultiplier = 1.5f;
    [SerializeField] private float m_jumpHeight = 3.0f;
    [SerializeField] private float m_jumpCooldown = 0.2f;
    [SerializeField] private float m_gravity = 9.81f;
    [SerializeField] private float m_allowSlideAngle = 1.0f;
    [SerializeField] private float m_walkableSlopeLimit = 50.0f;
    [SerializeField] private Vector3 m_groundCheckExtend = new Vector3(.5f, 1.0f, .5f);
    [SerializeField] private float m_groundCheckOffset = .5f;
    [SerializeField] private LayerMask m_groundLayerMask;
    [SerializeField] private float m_maxDeltaTime = .5f;
    [SerializeField] private float m_maxFallSpeed = 4.0f;
    [SerializeField] private float m_maxVertSpeed = 30.0f;

    private InputAction _walkAction;
    private InputAction _jumpAction;

    private Vector2 walkInput;
    private Vector3 velocity;
    private bool grounded;
    private bool groundedPrev = false;

    private bool jump;

    private float jumpCooldownTimer;
    private float slideStrength;
    public float origHeight;

    private MovementData CurrentMovementData
    {
        get
        {
            if (grounded)
                return m_groundedMovement;
            else
                return m_airMovement;
        }
    }

    public Vector3 Velocity => velocity;

    public Vector3 HeadPos => m_camera.transform.position;

    private void OnValidate()
    {
        if (!m_characterController) m_characterController = GetComponent<CharacterController>();
        if (!m_camera) m_camera = Camera.main;
    }

    private void Awake()
    {
        _walkAction = _walkActionRef.ToInputAction();
        _walkAction.Enable();
        _jumpAction = _jumpActionRef.ToInputAction();
        _jumpAction.Enable();

        Instance = this;
        origHeight = m_characterController.height;
    }

    public float MoveSpeed
    {
        get
        {
            float speed = CurrentMovementData.moveSpeed;
            if (Input.GetKey(KeyCode.LeftShift)) speed *= m_runMultiplier;
            return speed;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float deltaTime = Mathf.Clamp(Time.deltaTime, 0, m_maxDeltaTime);

        HandleInput();

        jumpCooldownTimer += Time.deltaTime;

        grounded = IsGrounded(out Vector3 normal);

        if (grounded != groundedPrev && !groundedPrev)
        {
            if (velocity.y < 0)
            {
                float mag = velocity.magnitude;
                float yLoss = Vector3.ProjectOnPlane(velocity, normal).y;
                velocity = Vector3.ProjectOnPlane(velocity, Vector3.up);
                velocity.y = Mathf.Clamp(yLoss, -m_maxFallSpeed, 0);
            }
        }
        else if (grounded)
        {
            if (velocity.y < 0)
            {
                float mag = velocity.magnitude;
                velocity = Vector3.ProjectOnPlane(velocity, normal);
            }
        }

        float drag = CurrentMovementData.drag;

        // Gets normal of current walking surface for sloped movement
        float slopeAngle = Vector3.Angle(normal, Vector3.up);
        Vector3 surfaceNormal = grounded && slopeAngle < m_walkableSlopeLimit ? normal : Vector3.up;

        Vector3 lookDirection = m_camera.transform.forward;
        lookDirection.y = 0;
        lookDirection = lookDirection.normalized;

        Vector3 forwardDirection = Vector3.ProjectOnPlane(lookDirection, surfaceNormal).normalized;
        Vector3 rightDirection = -Vector3.Cross(forwardDirection, surfaceNormal);
        Vector2 movDir = walkInput.normalized;
        velocity += (movDir.x * rightDirection + movDir.y * forwardDirection) * MoveSpeed * deltaTime;

        gameObject.transform.forward = lookDirection;

        if (grounded)
        {
            velocity *= (1 - deltaTime * drag);
        }
        else
        {
            velocity.x *= (1 - deltaTime * drag);
            velocity.z *= (1 - deltaTime * drag);
        }

        // Jumping
        if (jump && grounded && jumpCooldownTimer >= m_jumpCooldown)
        {
            jumpCooldownTimer = 0;
            velocity.y = 0;

            //velocity.y += Mathf.Sqrt(jumpHeight * 2.0f * gravity);
            velocity.y = m_jumpHeight;
        }

        if (!grounded)
        {
            // Faster downward falling
            float gravity = velocity.y < 0 ? m_gravity * 2 : m_gravity;
            velocity.y -= m_gravity * deltaTime;
        }

        Vector3 projVel = Vector3.ProjectOnPlane(velocity, Vector3.up);
        if (projVel.magnitude > m_maxVertSpeed)
        {
            projVel = projVel.normalized * m_maxVertSpeed;
            projVel.y = velocity.y;
            velocity = projVel;
        }

        m_characterController.Move(velocity * deltaTime);

        ResetInputs();
        groundedPrev = grounded;
    }


    private bool IgnoreGravity => grounded && grounded == groundedPrev;

    private void FixedUpdate()
    {
    }

    private void HandleInput()
    {
        walkInput = _walkAction.ReadValue<Vector2>();
        //if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C)) slide = true;
        if (_jumpAction.ReadValue<float>() == 1.0f) jump = true;
    }

    private void ResetInputs()
    {
        jump = false;
    }

    private bool CastGroundInfo(out Vector3 normal)
    {
        bool ground = Physics.BoxCast(
            transform.position + Vector3.down * m_groundCheckOffset / 2,
            m_groundCheckExtend,
            Vector3.down,
            out RaycastHit hitBox,
            Quaternion.identity,
            m_groundCheckOffset,
            m_groundLayerMask,
            QueryTriggerInteraction.Ignore);

        normal = hitBox.normal;
        return ground;
        //if (ground)
        //{
        //    if (Physics.Raycast(transform.position + Vector3.down * groundCheckOffset / 2,
        //        Vector3.down,
        //        out RaycastHit hit,
        //        groundCheckOffset + groundCheckExtend.y,
        //        groundLayerMask,
        //        QueryTriggerInteraction.Ignore))
        //    {
        //        normal = hit.normal;
        //    }
        //    else
        //        normal = Vector3.up;

        //    return true;
        //}

        //normal = Vector3.up;
        //return false;
    }

    private bool IsGrounded() => Physics.CheckBox(
        transform.position + Vector3.down * m_groundCheckOffset,
        m_groundCheckExtend,
        Quaternion.identity,
        m_groundLayerMask);

    private bool IsGrounded(out Vector3 normal)
    {
        if (IsGrounded())
        {
            if (CastGroundInfo(out normal))
            {
                if (Vector3.Angle(normal, Vector3.up) < m_walkableSlopeLimit) return true;
            }
            return false;
        }

        normal = Vector3.up;
        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = IsGrounded() ? Color.green : Color.red;
        Gizmos.DrawWireCube(transform.position + Vector3.down * m_groundCheckOffset, m_groundCheckExtend * 2);


        Vector3 foot = transform.position + Vector3.down * m_characterController.height / 2;
        Gizmos.DrawLine(foot, foot + velocity);
    }
}