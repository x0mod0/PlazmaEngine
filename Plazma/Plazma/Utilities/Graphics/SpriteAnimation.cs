using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Plazma
{
    public enum AnimationCompletionBehavior
    {
        RemainOnFinalFrame,
        RevertToFirstFrame,
        HideSprite
    }


    /// <summary>
    /// Houses the information that a Sprite<T> requires for animation
    /// </summary>
    public class SpriteAnimation<TEnum> where TEnum : struct, IComparable, IFormattable
    {

        #region Fields

        #region Properties

        /// <summary>
        /// Frames per second for the animations
        /// </summary>
        /// <value>The fps.</value>
        public float Fps
        {
            get { return _fps; }
            internal set { SetFps(value); }
        }

        /// <summary>
        /// Controls whether the animation should loop
        /// </summary>
        /// <value>The loop.</value>
        public bool Loop
        {
            get { return _loop; }
            internal set { SetLoop(value); }
        }

        /// <summary>
        /// If loop is true, this controls if an animation loops sequentially or back and forth
        /// </summary>
        /// <value>The ping pong.</value>
        public bool PingPong
        {
            get { return _pingPong; }
            internal set { SetPingPong(value); }
        }

        /// <summary>
        /// Delay before the animation starts.
        /// </summary>
        public float Delay { get { return delay; } }

        #endregion

        #region Variables

        #region Actions

        /// <summary>
        /// Triggered once a full loop was done.
        /// </summary>
        public Action<Sprite<TEnum>> OnLoopFinished;
        /// <summary>
        /// Triggered once a full ping-pong was done.
        /// </summary>
        public Action<Sprite<TEnum>> OnPingPongFinished;
        /// <summary>
        /// Triggered only when the animation is complete but no loop or ping-pong is enabled.
        /// </summary>
        public Action<Sprite<TEnum>> OnAnimationFinished;

        #endregion

        internal float delay = 0f;
        internal float totalDuration;
        internal AnimationCompletionBehavior completionBehavior = AnimationCompletionBehavior.RemainOnFinalFrame;
        internal List<PTexture> frames = new List<PTexture>();

        // calculated values used by SpriteT
        internal float secondsPerFrame;
        internal float iterationDuration;

        float _fps = 10;
        bool _loop = false;
        bool _pingPong = false;
        bool _isDirty = true;

        #endregion

        #endregion

        #region Constructors

        public SpriteAnimation()
        { }
        
        public SpriteAnimation(PTexture frame)
        {
            AddFrame(frame);
        }
        
        public SpriteAnimation(List<PTexture> frames)
        {
            AddFrames(frames);
        }

        #endregion

        #region Internal

        /// <summary>
        /// called by SpriteT to calculate the secondsPerFrame and totalDuration based on the loop details and frame count
        /// </summary>
        /// <returns>The for use.</returns>
        internal void prepareForUse()
        {
            if (!_isDirty)
                return;

            secondsPerFrame = 1f / Fps;
            iterationDuration = secondsPerFrame * (float)frames.Count;

            if (Loop)
                totalDuration = float.PositiveInfinity;
            else if (PingPong)
                totalDuration = iterationDuration * 2f;
            else
                totalDuration = iterationDuration;

            _isDirty = false;
        }

        internal void SetCompletitionBehaviour( AnimationCompletionBehavior behavior)
        {
            completionBehavior = behavior;
        }

        #endregion

        #region Functions

        /// <summary>
        /// Defines how many frames are shown per second
        /// </summary>
        /// <param name="fps">The number of frames shown per second</param>
        /// <returns>Returns the animation which Fps was changed</returns>
        public SpriteAnimation<TEnum> SetFps(float fps)
        {
            _fps = fps;
            _isDirty = true;
            return this;
        }
        
        /// <summary>
        /// Makes the animation loop after it has finished
        /// </summary>
        /// <param name="loop">Should the animation loop</param>
        /// <returns>Returns the animation on which the looping was applied</returns>
        public SpriteAnimation<TEnum> SetLoop(bool loop)
        {
            _loop = loop;
            _isDirty = true;
            return this;
        }

        /// <summary>
        /// Makes the animation reverse after it has finished playing
        /// </summary>
        /// <param name="pingPong">Enable ping-ponging</param>
        /// <returns>The animation on which the ping-pong was applied</returns>
        public SpriteAnimation<TEnum> SetPingPong(bool pingPong)
        {
            _pingPong = pingPong;
            _isDirty = true;
            return this;
        }
        
        /// <summary>
        /// Adds a delay before the animation starts
        /// </summary>
        /// <param name="delay">The amount in seconds before the animation starts</param>
        /// <returns>The animation on which the delay was applied</returns>
        public SpriteAnimation<TEnum> SetDelay(float delay)
        {
            this.delay = delay;
            return this;
        }

        /// <summary>
        /// Adds a frame to this animation
        /// </summary>
        /// <param name="texture">Texture representing a frame</param>
        /// <returns>The animation containing the new frame</returns>
        public SpriteAnimation<TEnum> AddFrame(PTexture subtexture)
        {
            frames.Add(subtexture);
            return this;
        }

        /// <summary>
        /// Adds a frame to this animation
        /// </summary>
        /// <param name="texture">Texture representing a frame</param>
        /// <returns>The animation containing the new frame</returns>
        public SpriteAnimation<TEnum> AddFrame(Texture2D texture)
        {
            PTexture tex = new PTexture(texture);
            return AddFrame(tex);
        }

        /// <summary>
        /// Adds multiple frames to this animation
        /// </summary>
        /// <returns>The animation containing the frames</returns>
        /// <param name="textures">List of textures</param>
        public SpriteAnimation<TEnum> AddFrames(List<PTexture> textures)
        {
            for (var i = 0; i < textures.Count; i++)
                AddFrame(textures[i]);
            return this;
        }

        /// <summary>
        /// Adds multiple frames to this animation
        /// </summary>
        /// <returns>The animation containing the frames</returns>
        /// <param name="textures">List of textures</param>
        public SpriteAnimation<TEnum> AddFrames(List<Texture2D> textures)
        {
            List<PTexture> texs = new List<PTexture>();
            foreach (Texture2D tx in textures)
            {
                PTexture tmp = new PTexture(tx);
                texs.Add(tmp);
            }
            return AddFrames(texs);
        }

        #endregion

    }
}

