using UnityEngine;
using UnityEngine.InputSystem;

public class GrabInteractor : MonoBehaviour
{
    [SerializeField] private Transform grabParent;
    [SerializeField] private float throwForce = 10;
    [SerializeField] private float maxRayDist = 100;
    [SerializeField] private LayerMask rayMask;
    
    private PlayerInput input;
    private Rigidbody heldObject;

    private void Awake()
    {
        input = new PlayerInput();
    }

    private void OnEnable()
    {
        input.Enable();
        input.Player.Attack.performed += OnInteract;
    }

    private void OnDisable()
    {
        input.Disable();
        input.Player.Attack.performed -= OnInteract;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(heldObject)
        {
            heldObject.linearVelocity = Vector3.zero;
            heldObject.angularVelocity = Vector3.zero;

            if (input.Player.Attack.ReadValue<float>() == 0 || !CastInteractionRay(out RaycastHit hit) || hit.rigidbody != heldObject)
            {
                DropObject();
            }
        }
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        Debug.Log("INTERACTING");
        if(CastInteractionRay(out RaycastHit hit) && hit.rigidbody != null)
        {
            heldObject = hit.rigidbody;
            heldObject.useGravity = false;
            heldObject.transform.parent = grabParent;
        }
    }

    private bool CastInteractionRay(out RaycastHit hit)
    {
        return Physics.Raycast(transform.position, transform.forward, out hit, maxRayDist, rayMask, QueryTriggerInteraction.Ignore);
    }

    private void DropObject()
    {
        heldObject.useGravity = true;
        heldObject.transform.parent = null;

        heldObject = null;
    }
}
