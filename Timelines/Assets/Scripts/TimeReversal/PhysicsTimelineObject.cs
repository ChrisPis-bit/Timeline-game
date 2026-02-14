using UnityEngine;

public struct PhysicsObjectData
{
    public Vector3 position;
    public Vector3 rotation;
    public Vector3 linearVelocity;
    public Vector3 angularVelocity;
}

public class PhysicsTimelineObject : GenericTimelineObject<PhysicsObjectData>
{
    [SerializeField] private Rigidbody rb;

    protected override PhysicsObjectData CaptureFrame()
    {
        PhysicsObjectData timePointData = new PhysicsObjectData();
        timePointData.position = transform.position;
        timePointData.rotation = transform.rotation.eulerAngles;
        timePointData.linearVelocity = rb.linearVelocity;
        timePointData.angularVelocity = rb.angularVelocity;
        return timePointData;
    }

    protected override void RevertToFrame(PhysicsObjectData data, uint timeline, uint timeFrame)
    {
        transform.position = data.position;
        transform.rotation = Quaternion.Euler(data.rotation);
        rb.linearVelocity = data.linearVelocity;
        rb.angularVelocity = data.angularVelocity;
    }
}
