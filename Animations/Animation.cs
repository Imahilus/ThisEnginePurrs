using System;
using System.Collections.Generic;
using System.Linq;
using Engine.Core;
using Engine.Core.Properties;
using Engine.UI.Elements;

namespace Engine.Animations;

public class Animation
{
    public enum RepeatMode
    {
        NoLoop, RepeatFromStart, RepeatReversed
    }

    public enum InterpolationMethod
    {
        NONE, LINEAR, LERP
    }
    
    public readonly string Name;
    private readonly IEngineObject _subject;
    private readonly RepeatMode _repeat;
    private readonly InterpolationMethod _interpolation;
    public bool IsPlaying { get; private set; } = false;

    private int _msElapsed = 0;
    private readonly int _duration = 0;
    private bool _reversing = false;
    
    
    private readonly Dictionary<Property, List<AnimationKeyframe>> _frames;
    private readonly Dictionary<Property, AnimationKeyframe> _propertyKeyframeBaseValues = [];


    public Animation(string name, int duration, IEngineObject subject, Dictionary<Property, List<AnimationKeyframe>> frames, RepeatMode repeat, InterpolationMethod interpolation)
    {
        Name = name;
        _duration = duration;
        _subject = subject;
        _repeat = repeat;
        _interpolation = interpolation;
        _frames = frames;
    }


    public void Update(int deltaInMs)
    {
        if (_subject == null)
        {
            return;
        }
        if (IsPlaying && _duration > 0)
        {
            int nextMsElapsed = _msElapsed + deltaInMs;
            if (!_reversing)
            {
                foreach (KeyValuePair<Property, List<AnimationKeyframe>> property in _frames)
                {
                    AnimationKeyframe frameToApply = property.Value.FindAll(value => value.TimestampInMs >= _msElapsed && value.TimestampInMs <= nextMsElapsed).LastOrDefault();
                    AnimationKeyframe nextFrame = property.Value.Find(value => value.TimestampInMs > nextMsElapsed);
                    if (frameToApply != null)
                    {
                        property.Key.SetValue(frameToApply.Value);
                        _propertyKeyframeBaseValues[property.Key] = frameToApply;
                    }

                    float percentageInAnimation = float.Clamp((float)(_msElapsed - _propertyKeyframeBaseValues[property.Key].TimestampInMs) / (nextFrame.TimestampInMs - _propertyKeyframeBaseValues[property.Key].TimestampInMs), 0, 1);
                    SetInterpolatedValue(property.Key, _propertyKeyframeBaseValues[property.Key], nextFrame.Value, percentageInAnimation);
                }
            }
            else
            {
                foreach (KeyValuePair<Property, List<AnimationKeyframe>> property in _frames)
                {
                    AnimationKeyframe frameToApply = property.Value.Find(value => value.TimestampInMs >= _duration - _msElapsed);
                    AnimationKeyframe nextFrame = property.Value.FindAll(value => value.TimestampInMs < _duration - _msElapsed).LastOrDefault();
                    if (frameToApply != null)
                    {
                        property.Key.SetValue(frameToApply.Value);
                        _propertyKeyframeBaseValues[property.Key] = frameToApply;
                    }

                    if (nextFrame != null)
                    {
                        float percentageInAnimation = float.Clamp((float)(_propertyKeyframeBaseValues[property.Key].TimestampInMs - _msElapsed) / (_propertyKeyframeBaseValues[property.Key].TimestampInMs - nextFrame.TimestampInMs), 0, 1);
                        SetInterpolatedValue(property.Key, _propertyKeyframeBaseValues[property.Key], nextFrame.Value, percentageInAnimation);
                    }
                }
            }

            if (nextMsElapsed >= _duration)
            {
                switch (_repeat)
                {
                    case RepeatMode.RepeatFromStart:
                        _msElapsed = 0;
                        Update(nextMsElapsed - _duration);
                        return;
                    case RepeatMode.RepeatReversed:
                        _msElapsed = 0;
                        _reversing = !_reversing;
                        Update(nextMsElapsed - _duration);
                        return;
                    case RepeatMode.NoLoop:
                    default:
                        Stop();
                        return;
                }
            }
            _msElapsed = nextMsElapsed;
        }
    }


    public void Play()
    {
        _reversing = false;
        _msElapsed = 0;
        IsPlaying = true;
        foreach (KeyValuePair<Property, List<AnimationKeyframe>> property in _frames)
        {
            AnimationKeyframe keyframe = property.Value.FirstOrDefault();
            if (keyframe != null && keyframe.TimestampInMs > 0)
            {
                _propertyKeyframeBaseValues[property.Key] = new AnimationKeyframe()
                {
                    TimestampInMs = 0,
                    Value = property.Key.GetValue().ToString(),
                };
            }
        }
    }


    public void Stop()
    {
        IsPlaying = false;
    }
    

    private void SetInterpolatedValue(Property property, AnimationKeyframe currentKeyframe, string nextValue, float percentageInAnimation)
    {
        Type propertyValueType = property.GetValue().GetType();
        if (propertyValueType == typeof(int))
        {
            int originalIntValue = int.Parse(currentKeyframe.Value);
            int nextIntValue = int.Parse(nextValue);
            property.SetValue(GetInterpolatedValueToSet(originalIntValue, nextIntValue, percentageInAnimation).ToString());
        } 
        else if (propertyValueType == typeof(float))
        {
            float originalFloatValue = float.Parse(currentKeyframe.Value);
            float nextFloatValue = float.Parse(nextValue);
            property.SetValue(GetInterpolatedValueToSet(originalFloatValue, nextFloatValue, percentageInAnimation).ToString());
        }
        else if (propertyValueType == typeof(string))
        {
            string originalStringValue = currentKeyframe.Value;
            if (UIMLElement.PositionRegex.Match(originalStringValue).Success && UIMLElement.PositionRegex.Match(nextValue).Success)
            {
                //Vector2 representation
                string[] originalPositionSplit = originalStringValue.Split(",");
                string[] nextPositionSplit = nextValue.Split(",");
                float interpolatedX = GetInterpolatedValueToSet(float.Parse(originalPositionSplit[0]), float.Parse(nextPositionSplit[0]), percentageInAnimation);
                float interpolatedY = GetInterpolatedValueToSet(float.Parse(originalPositionSplit[1]), float.Parse(nextPositionSplit[1]), percentageInAnimation);
                property.SetValue(interpolatedX + "," + interpolatedY);
            }
        }
        else if (propertyValueType == typeof(AbsoluteOrRelativeDimension))
        {
            if (((AbsoluteOrRelativeDimension)property.GetValue()).IsRelative)
            {
                float originalFloatValue = float.Parse(currentKeyframe.Value.Replace("%", ""));
                float nextFloatValue = float.Parse(nextValue);
                property.SetValue(int.Clamp((int)GetInterpolatedValueToSet(originalFloatValue, nextFloatValue, percentageInAnimation), 0, 100).ToString() + '%');
            }
            else
            {
                float originalFloatValue = float.Parse(currentKeyframe.Value);
                float nextFloatValue = float.Parse(nextValue);
                property.SetValue(GetInterpolatedValueToSet(originalFloatValue, nextFloatValue, percentageInAnimation).ToString());
            }
        }
    }


    private int GetInterpolatedValueToSet(int originalIntValue, int nextIntValue, float percentageInAnimation)
    {
        switch (_interpolation)
        {
            case InterpolationMethod.LINEAR:
                return (originalIntValue + (int)((nextIntValue - originalIntValue) * percentageInAnimation));
            case InterpolationMethod.LERP:
                return ((int)float.Lerp(originalIntValue, nextIntValue, percentageInAnimation));
            case InterpolationMethod.NONE:
            default:
                return originalIntValue;
        }
    }


    private float GetInterpolatedValueToSet(float originalFloatValue, float nextFloatValue, float percentageInAnimation)
    {
        switch (_interpolation)
        {
            case InterpolationMethod.LINEAR:
                return (originalFloatValue + ((nextFloatValue - originalFloatValue) * percentageInAnimation));
            case InterpolationMethod.LERP:
                return (float.Lerp(originalFloatValue, nextFloatValue, percentageInAnimation));
            case InterpolationMethod.NONE:
            default:
                return originalFloatValue;
        }
    }


    public override bool Equals(object obj)
    {
        return obj is Animation animation && animation.Name == Name && animation._subject == _subject;
    }

    
    public override int GetHashCode()
    {
        return Name.GetHashCode() + (_subject != null ? _subject.GetHashCode() : 0);
    }
}