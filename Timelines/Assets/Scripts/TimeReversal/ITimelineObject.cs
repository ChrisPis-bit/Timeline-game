using UnityEngine;

public interface ITimelineObject
{
    public void ReverseTime(uint timeline, uint timeFrame);
    public void ForwardTime(uint timeline, uint timeFrame);

    public void OnRegistered();
    public void OnPauseTime();

    public void StartRecordFrame(uint timeline);
    public void RecordFrame(uint timeline);
}
