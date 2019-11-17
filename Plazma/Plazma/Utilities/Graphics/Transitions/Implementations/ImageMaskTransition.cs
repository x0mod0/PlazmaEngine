using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections;
using static Plazma.EaseHelper;

namespace Plazma.Utilities.Graphics.Transitions
{
    public class ImageMaskTransition : TransitionEffect
    {

        #region Fields

        bool didFinish = false;
        Texture2D maskTexture, startTexture;
        RenderTarget2D maskRenderTarget;

        Vector2 _maskPosition, _maskOrigin;
        float _renderScale;
        float _renderRotation;
        BlendState _blendState; // Used for rendering the mask
        float minRot = 0, maxRot = MathHelper.TwoPi;

        #region Values

        /// <summary>
        /// Duration of the transition (both in and out)
        /// </summary>
        public float Duration = 1f;

        /// <summary>
        /// Wait time in between the mask in and mask out
        /// </summary>
        public float DelayBeforeMaskOut = 0.2f;

        /// <summary>
        /// Minimum scale of the mask
        /// </summary>
        public float MinScale = 0.01f;
        /// <summary>
        /// Maximum scale of the mask
        /// </summary>
        public float MaxScale = 30f;

        /// <summary>
        /// Minimum rotation of the mask
        /// </summary>
        public float MinRotation
        {
            get { return minRot; }
            set { minRot = value * Calc.DegToRad; }
        }

        /// <summary>
        /// Maximum rotation of the mask
        /// </summary>
        public float MaxRotation
        {
            get { return maxRot; }
            set { maxRot = value * Calc.DegToRad; }
        }

        public EaseType ScaleEaseType = EaseType.ExpoOut;
        public EaseType RotationEaseType = EaseType.Linear;

        #endregion

        #endregion

        #region Ctors

        public ImageMaskTransition(Texture2D imageMask) : this(null,imageMask)
        {
        }

        public ImageMaskTransition(Func<Scene> loadSceneAction, Texture2D imageMask) : base(loadSceneAction)
        {
            maskTexture = imageMask.Clone();
            maskRenderTarget = new RenderTarget2D(Draw.SpriteBatch.GraphicsDevice, Base.ViewWidth, Base.ViewHeight,
                                                    false, SurfaceFormat.Color, DepthFormat.None);
            _maskPosition = new Vector2(Base.ViewWidth / 2, Base.ViewHeight / 2);
            _maskOrigin = new Vector2(maskTexture.Bounds.Width / 2, maskTexture.Bounds.Height / 2);
            
            _blendState = new BlendState
            {
                ColorSourceBlend = Blend.DestinationColor,
                ColorDestinationBlend = Blend.Zero,
                ColorBlendFunction = BlendFunction.Add
            };
        }

        #endregion

        #region Overriden

        protected override void PreRender()
        {
            if (maskTexture == null || maskRenderTarget == null)
                return;
            Base.Graphics.GraphicsDevice.SetRenderTarget(maskRenderTarget);
            //Base.Graphics.GraphicsDevice.Clear(Color.Red);
            Draw.SpriteBatch.Begin(SpriteSortMode.Texture, BlendState.AlphaBlend, SamplerState.LinearClamp);
            Draw.SpriteBatch.Draw(maskTexture, _maskPosition, null, Color.White, _renderRotation, _maskOrigin, _renderScale, SpriteEffects.None, 0);
            Draw.SpriteBatch.End();
            Base.Graphics.GraphicsDevice.SetRenderTarget(null);
        }

        protected override IEnumerator OnTransitionBegin()
        {
            startTexture = Base.SceneManager.CurrentScene.SceneTexture.Clone();
            
            var elapsed = 0f;
            while (elapsed < Duration)
            {
                elapsed += Base.DeltaTime;
                _renderScale = Lerps.ease(ScaleEaseType, MaxScale, MinScale, elapsed, Duration);
                _renderRotation = Lerps.ease(RotationEaseType, MinRotation, MaxRotation, elapsed, Duration);

                yield return null;
            }

            // load up the new Scene
            yield return Scheduler.StartCoroutine(LoadNextScene());

            // Dispose of current screen
            startTexture.Dispose();
            startTexture = null;
            yield return null;

            startTexture = Base.SceneManager.CurrentScene.SceneTexture;

            yield return Scheduler.WaitForSeconds(DelayBeforeMaskOut);
            
            elapsed = 0f;
            while (elapsed < Duration)
            {
                _renderScale = Lerps.ease(EaseHelper.OppositeEaseType(ScaleEaseType), MinScale, MaxScale, elapsed, Duration);
                _renderRotation = Lerps.ease(EaseHelper.OppositeEaseType(RotationEaseType), MaxRotation, MinRotation, elapsed, Duration);
                yield return null;
                elapsed += Base.DeltaTime;
            }

            didFinish = true;

            // Dispose of everything not needed
            _blendState?.Dispose();
            _blendState = null;
            maskTexture?.Dispose();
            maskTexture = null;
            maskRenderTarget.Dispose();
            maskRenderTarget = null;
            startTexture = null;

        }

        public override bool IsTransitionComplete()
        {
            return didFinish;
        }

        public override void OnDraw(RenderTarget2D texture)
        {
            if (didFinish)
                return;
            Draw.SpriteBatch.GraphicsDevice.SetRenderTarget(null);
            var destRect = new Rectangle(0, 0, Base.ViewWidth, Base.ViewHeight);
            
            // if we are scaling out we dont need to render the previous scene anymore since we want the new scene to be visible
            if (startTexture!=null)
            {
                Draw.SpriteBatch.Begin(SpriteSortMode.Deferred,BlendState.Opaque, SamplerState.LinearClamp, DepthStencilState.None, null);
                Draw.SpriteBatch.Draw(startTexture, Vector2.Zero, Color.White);
                Draw.SpriteBatch.End();
            }

            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, _blendState, SamplerState.LinearClamp, DepthStencilState.None, null);
            Draw.SpriteBatch.Draw(maskRenderTarget, Vector2.Zero, Color.White);
            Draw.SpriteBatch.End();
        }

        #endregion

    }
}
