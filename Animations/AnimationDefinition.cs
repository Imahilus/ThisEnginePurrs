using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Engine.Core;
using Engine.Core.Properties;
using Engine.Log;

namespace Engine.Animations;

public class AnimationDefinition
{
    private static readonly Regex PropertiesRegex = new Regex("(.+?(?:\\[.*?\\])?)(?:\\.|$)");
    private static readonly Regex ConstraintsRegex = new Regex("(?:\\[|,)(.+?)=(?:\"\"(.+)\"\"|(.+)(?:,|]))");
    
    public readonly string Name;
    private readonly Animation.RepeatMode _repeat;
    private readonly Animation.InterpolationMethod _interpolation;
    private readonly int _duration = 0;
    private readonly Dictionary<string, List<AnimationKeyframe>> _frames;


    public AnimationDefinition(string name, int duration, Dictionary<string, List<AnimationKeyframe>> frames, Animation.RepeatMode repeat = Animation.RepeatMode.NoLoop, Animation.InterpolationMethod interpolation = Animation.InterpolationMethod.LINEAR)
    {
        Name = name;
        _duration = duration;
        _repeat = repeat;
        _interpolation = interpolation;
        _frames = frames;
    }


    public Animation CreateAnimationForSubject(IEngineObject subject, Logger logger)
    {
        logger.PushContext("Animation<" + Name + ">");
        Dictionary<Property, List<AnimationKeyframe>> frames = [];
        List<Property> subjectProperties = subject.GetPropertyDefinitions();
        foreach (KeyValuePair<string, List<AnimationKeyframe>> propertyFrames in _frames)
        {
            Property subjectProperty = GetProperty(subject, propertyFrames.Key);
            if (subjectProperty == null)
            {
                logger.Log(Logger.Level.ERROR, "Animation '" + Name + "' contains a property '" + propertyFrames.Key + "' that does not exist in the subject; Ignoring property.");
                continue;
            }

            frames[subjectProperty] = [];
            foreach (AnimationKeyframe keyframe in propertyFrames.Value)
            {
                if (!subjectProperty.PropertyCanBeAssignedFromThisValue(keyframe.Value))
                {
                    logger.Log(Logger.Level.ERROR, "Animation '" + Name + "' contains a keyframe for property '" + subjectProperty.Name + "' at '" + keyframe.TimestampInMs + "' with an invalid value: '" + keyframe.Value + "'; error: '" + subjectProperty.ErrorMessage + "'. Ignoring frame.");
                    continue;
                }
                frames[subjectProperty].Add(keyframe);
            }
        }
        logger.PopContext();

        return new Animation(Name, _duration, subject, frames, _repeat, _interpolation);
    }


    private Property GetProperty(IEngineObject subject, string propertyName)
    {
        MatchCollection matchCollection = PropertiesRegex.Matches(propertyName);
        IEngineObject matchedSubject = subject;
        for(int i = 0; i < matchCollection.Count - 1; i++)
        {
            bool matchFound = false;
            string childClassName = matchCollection[i].Groups[0].Value;
            MatchCollection constraints = ConstraintsRegex.Matches(propertyName);
            foreach (IEngineObject child in matchedSubject.GetChildren())
            {
                if (child.GetType().Name == childClassName)
                {
                    if (constraints.Count > 0)
                    {
                        bool allConstraintsMatched = true;
                        foreach (Match constraint in constraints)
                        {
                            Property constraintProperty = child.GetPropertyDefinitions().Find(property =>
                            {
                                if (property.Name != constraint.Groups[0].Value)
                                {
                                    return false;
                                }
                                object value = property.GetValue().ToString();
                                return  value != null && value.ToString()!.Equals(constraint.Groups[1].Value);
                            });
                            if (constraintProperty == null)
                            {
                                allConstraintsMatched = false;
                                break;
                            }
                        }

                        if (allConstraintsMatched)
                        {
                            matchedSubject = child;
                            matchFound = true;
                            break;
                        }
                    }
                    matchedSubject = child;
                    matchFound = true;
                    break;
                }
            }
            if (!matchFound)
            {
                return null;
            }
        }

        Match lastMatch = matchCollection[matchCollection.Count - 1];
        return subject.GetPropertyDefinitions().FirstOrDefault(property => property.Name == lastMatch.Groups[0].Value);
    }
}