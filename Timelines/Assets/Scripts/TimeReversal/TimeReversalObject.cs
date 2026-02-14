using System.Collections.Generic;
using UnityEngine;

public struct TimePointData
{
    public Vector3 position;
    public Vector3 rotation;
    public Vector3 linearVelocity;
    public Vector3 angularVelocity;
}

public class TimeReversalObject : MonoBehaviour
{
    public static float originalFixedDeltaTime = 0;

    public Stack<TimePointData> timeData = new Stack<TimePointData>();
    public Rigidbody rb;
    public float randomForce = 10;

    private void Awake()
    {
        originalFixedDeltaTime = Time.timeScale;

        rb.linearVelocity += Random.onUnitSphere * randomForce / rb.mass;
    }

    private float holdTime;

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.F))
        {
            Time.timeScale = 0;
            holdTime += Time.unscaledDeltaTime;
            if(holdTime >= .02f && timeData.Count > 0)
            {
                holdTime = 0;
                TimePointData data = timeData.Pop();

                transform.position = data.position;
                transform.rotation = Quaternion.Euler(data.rotation);
                rb.linearVelocity = data.linearVelocity;
                rb.angularVelocity = data.angularVelocity;
            }
        }
        else
        {
            Time.timeScale = originalFixedDeltaTime;
        }
    }

    private void FixedUpdate()
    {

        TimePointData timePointData = new TimePointData();
        timePointData.position = transform.position;
        timePointData.rotation = transform.rotation.eulerAngles;
        timePointData.linearVelocity = rb.linearVelocity;
        timePointData.angularVelocity = rb.angularVelocity;

        Debug.Log(timePointData.linearVelocity);
        timeData.Push(timePointData);
    }
}
