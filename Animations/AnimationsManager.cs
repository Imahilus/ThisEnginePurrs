using System.Collections.Generic;
using Engine.Core;
using Engine.Log;
using Microsoft.Xna.Framework.Content;

namespace Engine.Animations;

public class AnimationsManager
{
    private readonly List<Animation> _animations = [];
    private readonly AMLParser _amlParser;
    private readonly Logger _logger;


    public AnimationsManager(ContentManager contentManager)
    {
        _logger = new Logger();
        _logger.PushContext("AnimationsManager");
        _amlParser = new AMLParser(_logger, contentManager);
        _amlParser.ParseAML();
    }


    public void Update(int deltaInMs)
    {
        foreach (Animation animation in _animations)
        {
            if (animation.IsPlaying)
            {
                animation.Update(deltaInMs);
            }
        }
    }


    public Animation GetAnimation(string animationName, IEngineObject subject)
    {
        AnimationDefinition animationDefinition = _amlParser.GetAnimationDefinition(animationName);
        Animation animation = animationDefinition?.CreateAnimationForSubject(subject, _logger);
        if (animation != null)
        {
            _animations.Add(animation);
            return animation;
        }

        return null;
    }


    public void UnregisterAnimation(Animation animation)
    {
        _animations.Remove(animation);
    }
}