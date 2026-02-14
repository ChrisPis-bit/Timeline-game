using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public static CameraMovement Instance;

    [SerializeField] private Camera camera;
    [SerializeField] private float maxRotationSpeed = 6;
    [SerializeField] private PlayerMovement player;
    [SerializeField] private float playerHeightOffset = .25f;
    [SerializeField] private float crouchOffset = 0.0f;
    [SerializeField] private float crouchSpeed = 1.0f;
    
    private float yaw = 0.0f;
    private float pitch = 45.0f;

    private float curOffset;

    public float sensitivity;

    private void OnValidate()
    {
        if (!camera) camera = Camera.main;
        if (!player) player = FindFirstObjectByType<PlayerMovement>();
    }

    private void Awake()
    {
        Instance = this;
        transform.position = player.transform.position + Vector3.up * playerHeightOffset;
        UpdateSensitivity();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        float sensitivity = maxRotationSpeed * this.sensitivity;

        float targetOffset = playerHeightOffset;

        curOffset = Mathf.Lerp(curOffset, targetOffset, crouchSpeed * Time.deltaTime);

        // Attach to player
        transform.position = player.transform.position + Vector3.up * curOffset;

        // Rotate
        yaw += sensitivity * Input.GetAxis("Mouse X");
        pitch -= sensitivity * Input.GetAxis("Mouse Y");

        pitch = Mathf.Clamp(pitch, -80, 80);
        transform.eulerAngles = new Vector3(pitch, yaw, 0.0f);
    }

    public void UpdateSensitivity()
    {
        sensitivity = PlayerPrefs.GetFloat("Sensitivity", .4f);
    }
}
