namespace Engine.Animations;

public class AnimationKeyframe
{
    public int TimestampInMs;
    public string Value;


    public AnimationKeyframe(int timestampInMs, string value)
    {
        TimestampInMs = timestampInMs;
        Value = value;
    }


    public AnimationKeyframe()
    {
    }
}