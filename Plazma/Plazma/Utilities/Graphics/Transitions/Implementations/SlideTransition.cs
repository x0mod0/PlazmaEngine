using System;
using System.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Plazma.Utilities.Graphics.Transitions
{
    public class SlideTransition : TransitionEffect
    {

        #region Fields

        public enum SlideTransitionType
        {
            SlideRight,
            SlideLeft,
            SlideUp,
            SlideDown,
            SlideBottomRight,
            SlideBottomLeft,
            SlideTopRight,
            SlideTopLeft
        }

        bool didFinish = false;
        Rectangle _destinationRect;
        Rectangle _finalRenderRect;
        Rectangle _textureBounds;
        Rectangle destRect2,final2, start2;
        SlideTransitionType slideType;
        Texture2D startTexture, secondTexture;

        #region Property fields

        /// <summary>
        /// The duration of the transition
        /// </summary>
        public float Duration = 1f;

        /// <summary>
        /// The ease type of the transition
        /// </summary>
        public EaseHelper.EaseType TransitionEaseType = EaseHelper.EaseType.QuartIn;

        /// <summary>
        /// Should we move only the old layer or both
        /// </summary>
        public bool MoveOnlyOldLayer = false;

        #endregion

        #endregion

        #region Ctors

        public SlideTransition(SlideTransitionType type = SlideTransitionType.SlideDown) : this(null,type)
        {
        }

        public SlideTransition(Func<Scene> loadSceneAction, SlideTransitionType type = SlideTransitionType.SlideDown) : base(loadSceneAction)
        {
            slideType = type;
        }


        #endregion

        #region Methods

        private void SetValues()
        {
            var Screen = new Rectangle(0, 0, Base.ViewWidth, Base.ViewHeight);
            _destinationRect = startTexture.Bounds;
            _textureBounds = _destinationRect;

            switch (slideType)
            {
                case SlideTransitionType.SlideRight:
                    _finalRenderRect = new Rectangle(Screen.Width, 0, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(-Screen.Width, 0, _destinationRect.Width, _destinationRect.Height);
                    break;
                case SlideTransitionType.SlideLeft:
                    _finalRenderRect = new Rectangle(-Screen.Width, 0, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(Screen.Width, 0, _destinationRect.Width, _destinationRect.Height);
                    break;
                case SlideTransitionType.SlideUp:
                    _finalRenderRect = new Rectangle(0, -Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(0, Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    break;
                case SlideTransitionType.SlideDown:
                    _finalRenderRect = new Rectangle(0, Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(0, -Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    break;
                case SlideTransitionType.SlideBottomRight:
                    _finalRenderRect = new Rectangle(Screen.Width, Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(-Screen.Width, -Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    break;
                case SlideTransitionType.SlideBottomLeft:
                    _finalRenderRect = new Rectangle(-Screen.Width, Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(Screen.Width, -Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    break;
                case SlideTransitionType.SlideTopRight:
                    _finalRenderRect = new Rectangle(Screen.Width, -Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(-Screen.Width, Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    break;
                case SlideTransitionType.SlideTopLeft:
                    _finalRenderRect = new Rectangle(-Screen.Width, -Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    start2 = new Rectangle(Screen.Width, Screen.Height, _destinationRect.Width, _destinationRect.Height);
                    break;
            }

            final2 = new Rectangle(0, 0, Screen.Width, Screen.Height);

        }

        #endregion

        #region Overriden

        public override bool IsTransitionComplete()
        {
            return didFinish;
        }

        public override void OnDraw(RenderTarget2D texture)
        {
            Base.Graphics.GraphicsDevice.SetRenderTarget(null);
            Base.Graphics.GraphicsDevice.Viewport = Base.Viewport;
            if (!MoveOnlyOldLayer)
                Base.Graphics.GraphicsDevice.Clear(Base.ClearColor);
            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp);

            if (!MoveOnlyOldLayer)
            {
                if (!IsTransitionLoadingLevel)
                    Draw.SpriteBatch.Draw(startTexture, destRect2, Color.White);
                else
                {
                    if (secondTexture != null)
                        Draw.SpriteBatch.Draw(secondTexture, destRect2, Color.White);
                }
            }

            if (startTexture != null)
                Draw.SpriteBatch.Draw(startTexture, _destinationRect, Color.White);

            Draw.SpriteBatch.End();
        }

        protected override IEnumerator OnTransitionBegin()
        {
            startTexture = Base.SceneManager.CurrentScene.SceneTexture.Clone();
            SetValues();

            yield return Scheduler.StartCoroutine(LoadNextScene());

            yield return null;
            if (!MoveOnlyOldLayer)
            {
                if (IsTransitionLoadingLevel)
                    secondTexture = Base.SceneManager.CurrentScene.SceneTexture;
                else
                    secondTexture = startTexture;
            }
            
            float elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Base.DeltaTime;
                _destinationRect = Lerps.ease(TransitionEaseType, ref _textureBounds, ref _finalRenderRect, elapsed, Duration);
                destRect2 = Lerps.ease(TransitionEaseType, ref start2, ref final2, elapsed, Duration);
                yield return null;
            }

            didFinish = true;
        }


        #endregion

    }
}
