using System;
using System.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Plazma.Utilities.Graphics.Transitions
{
    public class FadeTransition : TransitionEffect
    {
        #region Fields

        bool halfwayThere = false;
        float elapsed;
        float percent;
        Texture2D overlayTexture;

        /// <summary>
        /// Fade out duration
        /// </summary>
        public float FadeOutDuration { get; set; } = 0.2f;

        /// <summary>
        /// Fade in duration
        /// </summary>
        public float FadeInDuration { get; set; } = 0.2f;
        /// <summary>
        /// Time in between fades, before the fade in starts
        /// </summary>
        public float InBetweenFadesDurations { get; set; } = 1f;
        /// <summary>
        /// The fade color
        /// </summary>
        public Color FadeColor = Color.Black;

        #endregion

        #region Ctors

        public FadeTransition() : this(null)
        {
        }

        public FadeTransition(Func<Scene> loadSceneAction) : base(loadSceneAction)
        {
            elapsed = 0;
            percent = 0;
        }

        #endregion

        #region Overriden

        public override void OnDraw(RenderTarget2D texture)
        {
            Base.Graphics.GraphicsDevice.SetRenderTarget(null);
            Base.Graphics.GraphicsDevice.Viewport = Base.Viewport;
            var destRect = new Rectangle(0, 0, Base.ViewWidth, Base.ViewHeight);

            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.LinearClamp);            
            Draw.SpriteBatch.Draw(overlayTexture, Vector2.Zero, destRect, Color.White*percent);
            Draw.SpriteBatch.End(); 
        }

        public override bool IsTransitionComplete()
        {
            return halfwayThere && elapsed <= 0;
        }

        protected override IEnumerator OnTransitionBegin()
        {
            overlayTexture = Draw.CreateSingleColorTexture(1, 1, FadeColor);
            
            // Fade out
            while (elapsed < FadeOutDuration)
            {
                elapsed += Base.DeltaTime;
                percent = elapsed / FadeOutDuration;
                yield return null;        
            }

            // Load next scene if any
            yield return Scheduler.StartCoroutine(LoadNextScene());

            // In between duration
            percent = 1;
            elapsed = 0f;
            while(elapsed< InBetweenFadesDurations)
            {
                yield return null;
                elapsed += Base.DeltaTime;
            }

            halfwayThere = true;

            // Start fade in
            percent = 1;
            elapsed = FadeInDuration;
            while (elapsed > 0)
            {
                elapsed -= Base.DeltaTime;
                percent = elapsed / FadeInDuration;
                yield return null;
            }
            percent = 0;
            elapsed = 0;

            // Yield here, so we can remove the created texture in the next frame
            yield return null;
            overlayTexture.Dispose();
            overlayTexture = null;
        }

        #endregion

    }
}
