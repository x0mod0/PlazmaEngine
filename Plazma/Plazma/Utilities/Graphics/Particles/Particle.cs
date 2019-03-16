using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities.MathUtils;
using Plazma.Utilities.Universal.Easing;
using System;

namespace Plazma.Utilities
{
    public struct Particle
    {

        #region Fields

        /// <summary>
        /// Entity that is being followed by this particle
        /// </summary>
        public Entity Track;
        /// <summary>
        /// The particle type that defines the partice
        /// </summary>
        public ParticleType Type;
        /// <summary>
        /// The texture being used as the particle image (if none, default is used)
        /// </summary>
        public PTexture Source;

        /// <summary>
        /// Is the Particle active and visible
        /// </summary>
        public bool Active;
        /// <summary>
        /// The current color of the particle
        /// </summary>
        public Color Color;
        /// <summary>
        /// The starting color of the particle
        /// </summary>
        public Color StartColor;
        /// <summary>
        /// The position of the particle inside the world
        /// </summary>
        public Vector2 Position;
        /// <summary>
        /// The moving speed of the particle
        /// </summary>
        public Vector2 Speed;
        /// <summary>
        /// The size of the particle in px
        /// </summary>
        public float Size;
        /// <summary>
        /// The starting size of the particle in px
        /// </summary>
        public float StartSize;
        /// <summary>
        /// The particle life length in seconds
        /// </summary>
        public float Life;
        /// <summary>
        /// The minimum particle life length in seconds
        /// </summary>
        public float StartLife;
        public float ColorSwitch;
        public float Rotation;
        public float Spin;

        #endregion

        public bool SimulateFor(float duration)
        {
            if (duration > Life)
            {
                Life = 0;
                Active = false;
                return false;
            }
            else
            {
                var dt = Base.TimeRate * (Base.Instance.TargetElapsedTime.Milliseconds / 1000f);
                if (dt > 0)
                    for (var t = 0f; t < duration; t += dt)
                        Update(dt);

                return true;
            }
        }

        #region Behaviours

        public void Update(float? delta = null)
        {
            var dt = 0f;
            if (delta.HasValue)
                dt = delta.Value;
            else
                dt = (Type.UseActualDeltaTime ? Base.RawDeltaTime : Base.DeltaTime);

            var ease = Life / StartLife;

            //Life
            Life -= dt;
            if (Life <= 0)
            {
                Active = false;
                return;
            }

            //Spin
            if (Type.RotationMode == ParticleType.RotationModes.SameAsDirection)
            {
                if (Speed != Vector2.Zero)
                    Rotation = Speed.Angle();
            }
            else
                Rotation += Spin * dt;

            //Fade
            float alpha;
            if (Type.FadeMode == ParticleType.FadeModes.Linear)
                alpha = ease;
            else if (Type.FadeMode == ParticleType.FadeModes.Late)
                alpha = Math.Min(1f, ease / .25f);
            else if (Type.FadeMode == ParticleType.FadeModes.InAndOut)
            {
                if (ease > .75f)
                    alpha = 1 - ((ease - .75f) / .25f);
                else if (ease < .25f)
                    alpha = ease / .25f;
                else
                    alpha = 1f;
            }
            else
                alpha = 1f;


            //Color switch with alpha
            if (alpha == 0)
                Color = Color.Transparent;
            else
            {
                if (Type.ColorMode == ParticleType.ColorModes.Static)
                    Color = StartColor;
                else if (Type.ColorMode == ParticleType.ColorModes.Fade)
                    Color = Color.Lerp(Type.Color2, StartColor, ease);
                else if (Type.ColorMode == ParticleType.ColorModes.Blink)
                    Color = (Calc.BetweenInterval(Life, .1f) ? StartColor : Type.Color2);
                else if (Type.ColorMode == ParticleType.ColorModes.Choose)
                    Color = StartColor;

                if (alpha < 1f)
                    Color *= alpha;
            }

            //Speed
            Position += Speed * dt;
            Speed += Type.Acceleration * dt;
            Speed = Calc.Approach(Speed, Vector2.Zero, Type.Friction * dt);
            if (Type.SpeedMultiplier != 1)
                Speed *= (float)Math.Pow(Type.SpeedMultiplier, dt);

            //Scale Out
            if (Type.ScaleOut)
                Size = StartSize * EaseFunctions.CubeOut(ease);
        }

        public void Render()
        {
            var renderAt = new Vector2((int)Position.X, (int)Position.Y);
            if (Track != null)
                renderAt += Track.Position;

            Draw.SpriteBatch.Draw(Source.Texture, renderAt, Source.ClipRect, Color, Rotation, Source.Center, Size, SpriteEffects.None, 0);
        }

        public void Render(float alpha)
        {
            var renderAt = new Vector2((int)Position.X, (int)Position.Y);
            if (Track != null)
                renderAt += Track.Position;

            Draw.SpriteBatch.Draw(Source.Texture, renderAt, Source.ClipRect, Color * alpha, Rotation, Source.Center, Size, SpriteEffects.None, 0);
        }

        #endregion

    }
}
