using System;
using System.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Plazma.Utilities.Graphics.Transitions
{
    public class ZoomTransition : TransitionEffect
    {
        #region Fields

        public enum ZoomTransitionType
        {
            ZoomIn,
            ZoomOut
        }
        Rectangle _destinationRect;
        Rectangle _finalRenderRect;
        Rectangle _textureBounds;
        ZoomTransitionType type;

        Texture2D startTexture;

        bool didFinish = false;

        /// <summary>
        /// The duration of the transition
        /// </summary>
        public float Duration = 1.2f;

        /// <summary>
        /// The ease type of the transition
        /// </summary>
        public EaseHelper.EaseType TransitionEaseType = EaseHelper.EaseType.QuartIn;


        #endregion

        #region Ctors

        public ZoomTransition(ZoomTransitionType type = ZoomTransitionType.ZoomIn) : this(null, type)
        {
        }

        public ZoomTransition(Func<Scene> loadSceneAction, ZoomTransitionType type = ZoomTransitionType.ZoomIn) : base(loadSceneAction)
        {
            this.type = type;
        }


        #endregion

        #region Overriden

        protected override IEnumerator OnTransitionBegin()
        {
            startTexture = Base.SceneManager.CurrentScene.SceneTexture.Clone();
            SetValues();
            yield return Scheduler.StartCoroutine(LoadNextScene());
            yield return null;

            float elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Base.DeltaTime;
                _destinationRect = Lerps.ease(TransitionEaseType, ref _textureBounds, ref _finalRenderRect, elapsed, Duration);
                yield return null;
            }

            didFinish = true;
        }

        public override bool IsTransitionComplete()
        {
            return didFinish;
        }

        public override void OnDraw(RenderTarget2D texture)
        {
            Base.Graphics.GraphicsDevice.SetRenderTarget(null);
            Base.Graphics.GraphicsDevice.Viewport = Base.Viewport;
            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp);

            if (startTexture != null)
                Draw.SpriteBatch.Draw(startTexture, _destinationRect, Color.White);

            Draw.SpriteBatch.End();
        }

        #endregion

        #region Methods

        private void SetValues()
        {
            var Screen = new Rectangle(0, 0, Base.ViewWidth, Base.ViewHeight);
            _destinationRect = startTexture.Bounds;
            _textureBounds = _destinationRect;

            int zoomInAmnt = 6;
            switch (type)
            {
                case ZoomTransitionType.ZoomIn:
                    _finalRenderRect = new Rectangle(-Screen.Width * zoomInAmnt, -Screen.Height * zoomInAmnt, _destinationRect.Width * zoomInAmnt*2, _destinationRect.Height * zoomInAmnt*2);
                    break;
                case ZoomTransitionType.ZoomOut:
                    _finalRenderRect = new Rectangle(Screen.Width / 2, Screen.Height / 2, 0, 0);
                    break;
            }

        }

        #endregion

    }
}
