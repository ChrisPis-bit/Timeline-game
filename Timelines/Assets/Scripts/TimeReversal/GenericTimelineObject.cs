using System.Collections.Generic;
using UnityEngine;

public abstract class GenericTimelineObject<T> : MonoBehaviour, ITimelineObject
{
    private List<List<T>> timelineData;


    public virtual void OnPauseTime() { }

    public virtual void OnRegistered() { }

    public virtual void StartRecordFrame(uint timeline)
    {
        timelineData.Add(new List<T>());
    }

    public virtual void RecordFrame(uint timeline)
    {
        timelineData[(int)timeline].Add(CaptureFrame());
    }

    protected abstract T CaptureFrame();


    public virtual void ForwardTime(uint timeline, uint timeFrame)
    {
        RevertToFrame(timelineData[(int)timeline][(int)timeFrame], timeline, timeFrame);
    }

    public virtual void ReverseTime(uint timeline, uint timeFrame)
    {
        RevertToFrame(timelineData[(int)timeline][(int)timeFrame], timeline, timeFrame);
    }

    protected abstract void RevertToFrame(T data, uint timeline, uint timeFrame);

}
