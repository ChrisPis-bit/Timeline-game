using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeReversalManager : MonoBehaviour
{
    public static TimeReversalManager instance;

    [SerializeField] private List<ITimelineObject> timelineObjects = new List<ITimelineObject>();
    [SerializeField] private InputActionReference startRecordActionReference;

    private InputAction startRecordAction;

    private float holdTime;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        startRecordAction = startRecordActionReference.ToInputAction();
    }

    private void OnEnable()
    {
        startRecordAction.Enable();
    }

    private void OnDisable()
    {
        startRecordAction.Disable();
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (startRecordAction.ReadValue<float>() == 1)
        {
            Time.timeScale = 0;
            holdTime += Time.unscaledDeltaTime;
            if (holdTime >= .02f)
            {
                holdTime = 0;
                // Reverse
            }
        }
        else
        {
            Time.timeScale = 1;
        }
    }

    private void FixedUpdate()
    {
        
    }


}
