using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Plazma
{
    public class Sprite : Image
    {

        #region Fields

        public enum Flipping { None = 1, Vertical, Horizontal, Both };
        SpriteEffects _flipping;

        public Vector2 Offset { get; protected set; }

        #endregion

        #region Constructors

        public Sprite(PTexture texture):base(texture)
        {
            _flipping = SpriteEffects.None;
            Offset = Vector2.Zero;
            Active = true;
        }

        public Sprite(Texture2D texture): this(new PTexture(texture))
        {
        }

        #endregion

        #region Behaviours

        public override void Render()
        {
            if (Texture != null && Visible)
                Texture.Draw(RenderPosition + Offset, Origin, Color, Scale, Rotation, _flipping);
        }
        
        #endregion

        #region Functions

        public Sprite SetSubtexture(PTexture texture)
        {
            Texture = texture;

            return this;
        }

        public void SetOffset(Vector2 offset)
        {
            Offset = offset;
        }

        public void SetOffset(int x, int y)
        {
            SetOffset(new Vector2(x, y));
        }

        public void SetFlipping(Flipping flipping)
        {
            switch (flipping)
            {
                case Flipping.Vertical:
                    _flipping = SpriteEffects.FlipVertically;
                    break;
                case Flipping.Horizontal:
                    _flipping = SpriteEffects.FlipHorizontally;
                    break;
                case Flipping.Both:
                    _flipping = SpriteEffects.FlipVertically | SpriteEffects.FlipHorizontally;
                    break;
                default:
                case Flipping.None:
                    _flipping = SpriteEffects.None;
                    break;
            }
        }

        #endregion

    }

    /// <summary>
	/// Sprite class handles the display and animation of a sprite. It uses a suggested Enum as a key (you can use an int as well if you
	/// prefer). If you do use an Enum it is recommended to pass in a IEqualityComparer when using an enum like CoreEvents does. See also
	/// the EnumEqualityComparerGenerator.tt T4 template for automatically generating the IEqualityComparer.
	/// </summary>
	public class Sprite<TEnum> : Sprite where TEnum : struct, IComparable, IFormattable
    {

        #region Fields

        /// <summary>
        /// Triggered once the animation is completed. Isn't triggered if the animation is looping.
        /// </summary>
        public event Action<TEnum> onAnimationCompletedEvent;
        public bool isPlaying { get; private set; } // Is the animation playing
        public int currentFrame { get; private set; } // The index of the current frame of the animation

        Dictionary<TEnum, SpriteAnimation<TEnum>> _animations;

        // Playback state
        SpriteAnimation<TEnum> _currentAnimation; // The current animation handle
        TEnum _currentAnimationKey;
        float _totalElapsedTime; // The total time since the animation is playing
        float _elapsedDelay; // How much time of the delay has been elapsed
        int _completedIterations; // Number of completed iterations of animation
        bool _delayComplete; // Has the delay time passed
        bool _isReversed; // Is the animation going backwards
        bool _isLoopingBackOnPingPong; // Is it PingPong on and we are going in backwards animation
        int loopStartFrame; // The index of the frame from which the loop starts
        bool canActiveLoopFunc; // Can we execute the Loop function

        /// <summary>
        /// gets/sets the currently playing animation
        /// </summary>
        /// <value>The current animation.</value>
        public TEnum currentAnimation
        {
            get { return _currentAnimationKey; }
            set { Play(value); }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// beware the beast man! If you use this constructor you must set the subtexture or set animations so that this sprite has proper bounds
        /// when the Scene is running.
        /// </summary>
        /// <param name="customComparer">Custom comparer.</param>
        public Sprite(IEqualityComparer<TEnum> customComparer = null) : base(Draw.Pixel)
        {
            _animations = new Dictionary<TEnum, SpriteAnimation<TEnum>>(customComparer);
        }
        
        public Sprite(IEqualityComparer<TEnum> customComparer, PTexture subtexture) : base(subtexture)
        {
            _animations = new Dictionary<TEnum, SpriteAnimation<TEnum>>(customComparer);
        }
        
        /// <summary>
        /// Sprite needs a Subtexture at constructor time so that it knows how to size itself
        /// </summary>
        /// <param name="subtexture">Subtexture.</param>
        public Sprite(PTexture subtexture) : this(null, subtexture)
        { }
        
        /// <summary>
        /// Sprite needs a Subtexture at constructor time so the first frame of the passed in animation will be used for this constructor
        /// </summary>
        /// <param name="animationKey">Animation key.</param>
        /// <param name="animation">Animation.</param>
        public Sprite(TEnum animationKey, SpriteAnimation<TEnum> animation) : this(null, animation.frames[0])
        {
            AddAnimation(animationKey, animation);
        }

        #endregion

        #region Component overrides

        public override void Update()
        {
            if (_currentAnimation == null || !isPlaying)
                return;

            #region Handle delay

            if (!_delayComplete && _elapsedDelay < _currentAnimation.delay)
            {
                _elapsedDelay += Base.DeltaTime;
                if (_elapsedDelay >= _currentAnimation.delay)
                    _delayComplete = true;

                return;
            }

            #endregion

            #region Pre-calculations

            // count backwards if we are going in reverse
            if (_isReversed)
                _totalElapsedTime -= Base.DeltaTime;
            else
                _totalElapsedTime += Base.DeltaTime;

            _totalElapsedTime = Mathf.clamp(_totalElapsedTime, 0f, _currentAnimation.totalDuration);
            _completedIterations = Mathf.floorToInt(_totalElapsedTime / _currentAnimation.iterationDuration);
            _isLoopingBackOnPingPong = false;
            
            // handle ping pong loops. if loop is false but pingPongLoop is true we allow a single forward-then-backward iteration
            if (_currentAnimation.PingPong)
            {
                if (_currentAnimation.Loop || _completedIterations < 2)
                    _isLoopingBackOnPingPong = _completedIterations % 2 != 0;
            }

            #endregion

            #region Update time (and trigger events if happened)

            var elapsedTime = 0f;
            if (_totalElapsedTime < _currentAnimation.iterationDuration)
            {
                elapsedTime = _totalElapsedTime;
            }
            else
            {
                elapsedTime = _totalElapsedTime % _currentAnimation.iterationDuration;

                // if we arent looping and elapsedTime is 0 we are done. Handle it appropriately
                if (!_currentAnimation.Loop && elapsedTime == 0)
                {
                    isPlaying = false;

                    if (_currentAnimation.PingPong)
                        _currentAnimation.OnPingPongFinished?.Invoke(this);
                    else
                        _currentAnimation.OnAnimationFinished?.Invoke(this);
                    
                    // The animation is done so fire our event
                    onAnimationCompletedEvent?.Invoke(_currentAnimationKey);

                    switch (_currentAnimation.completionBehavior)
                    {
                        case AnimationCompletionBehavior.RemainOnFinalFrame:
                            return;
                        case AnimationCompletionBehavior.RevertToFirstFrame:
                            SetSubtexture(_currentAnimation.frames[0]);
                            return;
                        case AnimationCompletionBehavior.HideSprite:
                            Texture = null;
                            _currentAnimation = null;
                            return;
                    }
                }

                // If we made a full loop
                if (_currentAnimation.Loop && currentFrame == loopStartFrame && canActiveLoopFunc)
                {
                    _currentAnimation.OnLoopFinished?.Invoke(this);
                    canActiveLoopFunc = false;
                }
                
            }
            
            #endregion

            #region Reverse Calculations

            // if we reversed the animation and we reached 0 total elapsed time handle un-reversing things and loop continuation
            if (_isReversed && _totalElapsedTime <= 0)
            {
                _isReversed = false;

                if (_currentAnimation.Loop)
                {
                    _totalElapsedTime = 0f;
                }
                else
                {
                    // the animation is done so fire our event
                    onAnimationCompletedEvent?.Invoke(_currentAnimationKey);

                    isPlaying = false;
                    
                    return;
                }
            }

            // time goes backwards when we are reversing a ping-pong loop
            if (_isLoopingBackOnPingPong)
                elapsedTime = _currentAnimation.iterationDuration - elapsedTime;

            #endregion

            #region Set Desired frame
            // fetch our desired frame
            var desiredFrame = Mathf.floorToInt(elapsedTime / _currentAnimation.secondsPerFrame);
            if (desiredFrame != currentFrame)
            {
                canActiveLoopFunc = true;
                currentFrame = desiredFrame;
                SetSubtexture(_currentAnimation.frames[currentFrame]);
                HandleFrameChanged();

                // ping-pong needs special care. we don't want to double the frame time when wrapping so we man-handle the totalElapsedTime
                if (_currentAnimation.PingPong && (currentFrame == 0 || currentFrame == _currentAnimation.frames.Count - 1))
                {
                    if (_isReversed)
                        _totalElapsedTime -= _currentAnimation.secondsPerFrame;
                    else
                        _totalElapsedTime += _currentAnimation.secondsPerFrame;
                }
            }
            #endregion

        }

        #endregion

        #region Animation stuff

        public Sprite<TEnum> AddAnimation(TEnum key, SpriteAnimation<TEnum> animation)
        {
            // if we have no subtexture use the first frame we find
            if (Texture == null && animation.frames.Count > 0)
                SetSubtexture(animation.frames[0]);
            _animations[key] = animation;

            return this;
        }
        
        public SpriteAnimation<TEnum> GetAnimation(TEnum key)
        {
            if (!_animations.ContainsKey(key))
            {
                ErrorLogger.WriteAndOpen("The animation '"+key + "' is not present in animations");
                return null;
            }
            return _animations[key];
        }

        #endregion

        #region Playback

        /// <summary>
        /// Plays the animation at the given index.
        /// </summary>
        /// <param name="animationKey">Animation key</param>
        /// <param name="startFrame">Start frame</param>
        public SpriteAnimation<TEnum> Play(TEnum animationKey, int startFrame = 0)
        {
            if (!_animations.ContainsKey(animationKey))
            {
                ErrorLogger.WriteAndOpen("Attempted to play an animation that doesnt exist");
                return null;
            }

            var animation = _animations[animationKey];
            animation.prepareForUse();

            _currentAnimationKey = animationKey;
            _currentAnimation = animation;
            isPlaying = true;
            _isReversed = false;
            currentFrame = startFrame;
            loopStartFrame = currentFrame;
            SetSubtexture(_currentAnimation.frames[currentFrame]);
            canActiveLoopFunc = true;

            _totalElapsedTime = (float)startFrame * _currentAnimation.secondsPerFrame;
            return animation;
        }
        
        /// <summary>
        /// Checks whether the animation with the given id is playing
        /// </summary>
        /// <param name="animationKey">The id of the animation</param>
        /// <returns>True if the given animation is playing; false if not</returns>
        public bool IsAnimationPlaying(TEnum animationKey)
        {
            return _currentAnimation != null && _currentAnimationKey.Equals(animationKey);
        }
        
        /// <summary>
        /// Pauses the currently playing animation
        /// </summary>
        public void Pause()
        {
            isPlaying = false;
        }
        
        /// <summary>
        /// Unpauses (plays) the current animation
        /// </summary>
        public void Unpause()
        {
            isPlaying = true;
        }
        
        /// <summary>
        /// Reverses the current animation
        /// </summary>
        public void ReverseAnimation()
        {
            _isReversed = !_isReversed;
        }
        
        /// <summary>
        /// Stops the current animation
        /// </summary>
        public void Stop()
        {
            isPlaying = false;
            _currentAnimation = null;
        }

        #endregion

        #region Other

        protected void HandleFrameChanged()
        {
            // TODO: add animation frame triggers
        }

        #endregion

    }

}
