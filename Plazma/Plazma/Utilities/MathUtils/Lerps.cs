using Microsoft.Xna.Framework;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Plazma.EaseHelper;

namespace Plazma
{
    /// <summary>
	/// Series of static methods to handle all common tween type structs along with unclamped lerps for them.
	/// unclamped lerps are required for bounce, elastic or other tweens that exceed the 0 - 1 range.
	/// </summary>
	public static class Lerps
    {

        #region Lerps

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static float lerp(float from, float to, float percent)
        {
            return from + (to - from) * percent;
        }

        /// <summary>
        /// remainingFactorPerSecond is the percentage of the distance it covers every second. should be between 0 and 1.
        /// if it's 0.25 it means it covers 75% of the remaining distance every second independent of the framerate
        /// </summary>
        /// <returns>The towards.</returns>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <param name="remainingFactorPerSecond">Remaining factor per second.</param>
        /// <param name="deltaTime">Delta time.</param>
        public static float lerpTowards(float from, float to, float remainingFactorPerSecond, float deltaTime)
        {
            return lerp(from, to, 1f - Mathf.pow(remainingFactorPerSecond, deltaTime));
        }

        /// <summary>
        /// A smoothing rate of zero will give you back the target value (i.e. no smoothing), and a rate of 1 is technically not allowed,
        /// but will just give you back the source value (i.e. infinite smoothing). Note that this is the opposite of the way a lerp
        /// parameter works, but if you so desire, you can just use additive inverse of the smoothing parameter inside the Pow.
        /// Smoothing rate dictates the proportion of source remaining after one second
        /// </summary>
        /// <param name="source">Source.</param>
        /// <param name="target">Target.</param>
        /// <param name="smoothing">Smoothing.</param>
        /// <param name="dt">Dt.</param>
        public static float lerpDamp(float source, float target, float smoothing)
        {
            return MathHelper.Lerp(source, target, 1 - Mathf.pow(smoothing, Base.DeltaTime));
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Vector2 lerp(Vector2 from, Vector2 to, float percent)
        {
            return new Vector2(from.X + (to.X - from.X) * percent, from.Y + (to.Y - from.Y) * percent);
        }

        // remainingFactorPerSecond is the percentage of the distance it covers every second. should be between 0 and 1.
        // if it's 0.25 it means it covers 75% of the remaining distance every second independent of the framerate
        public static Vector2 lerpTowards(Vector2 from, Vector2 to, float remainingFactorPerSecond, float deltaTime)
        {
            return lerp(from, to, 1f - Mathf.pow(remainingFactorPerSecond, deltaTime));
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Vector3 lerp(Vector3 from, Vector3 to, float percent)
        {
            return new Vector3(from.X + (to.X - from.X) * percent, from.Y + (to.Y - from.Y) * percent, from.Z + (to.Z - from.Z) * percent);
        }

        // remainingFactorPerSecond is the percentage of the distance it covers every second. should be between 0 and 1.
        // if it's 0.25 it means it covers 75% of the remaining distance every second independent of the framerate
        public static Vector3 lerpTowards(Vector3 from, Vector3 to, float remainingFactorPerSecond, float deltaTime)
        {
            return lerp(from, to, 1f - Mathf.pow(remainingFactorPerSecond, deltaTime));
        }

        // a different variant that requires the target details to calculate the lerp
        public static Vector3 lerpTowards(Vector3 followerCurrentPosition, Vector3 targetPreviousPosition, Vector3 targetCurrentPosition, float smoothFactor, float deltaTime)
        {
            var targetDiff = targetCurrentPosition - targetPreviousPosition;
            var temp = followerCurrentPosition - targetPreviousPosition + targetDiff / (smoothFactor * deltaTime);
            return targetCurrentPosition - targetDiff / (smoothFactor * deltaTime) + temp * Mathf.exp(-smoothFactor * deltaTime);
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Vector2 angleLerp(Vector2 from, Vector2 to, float percent)
        {
            // we calculate the shortest difference between the angles for this lerp
            var toMinusFrom = new Vector2(Mathf.deltaAngle(from.X, to.X), Mathf.deltaAngle(from.Y, to.Y));
            return new Vector2(from.X + toMinusFrom.X * percent, from.Y + toMinusFrom.Y * percent);
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Vector4 lerp(Vector4 from, Vector4 to, float percent)
        {
            return new Vector4(from.X + (to.X - from.X) * percent, from.Y + (to.Y - from.Y) * percent, from.Z + (to.Z - from.Z) * percent, from.W + (to.W - from.W) * percent);
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Color lerp(Color from, Color to, float percent)
        {
            var t255 = (int)(percent * 255);
            return new Color(from.R + (to.R - from.R) * t255 / 255, from.G + (to.G - from.G) * t255 / 255, from.B + (to.B - from.B) * t255 / 255, from.A + (to.A - from.A) * t255 / 255);
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Color lerp(ref Color from, ref Color to, float percent)
        {
            var t255 = (int)(percent * 255);
            return new Color(from.R + (to.R - from.R) * t255 / 255, from.G + (to.G - from.G) * t255 / 255, from.B + (to.B - from.B) * t255 / 255, from.A + (to.A - from.A) * t255 / 255);
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Rectangle lerp(Rectangle from, Rectangle to, float percent)
        {
            return new Rectangle
                (
                    (int)(from.X + (to.X - from.X) * percent),
                    (int)(from.Y + (to.Y - from.Y) * percent),
                    (int)(from.Width + (to.Width - from.Width) * percent),
                    (int)(from.Height + (to.Height - from.Height) * percent)
                );
        }

        /// <summary>
        /// Lerps a value.
        /// </summary>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current progress)</param>
        /// <returns></returns>
        public static Rectangle lerp(ref Rectangle from, ref Rectangle to, float percent)
        {
            return new Rectangle
                (
                    (int)(from.X + (to.X - from.X) * percent),
                    (int)(from.Y + (to.Y - from.Y) * percent),
                    (int)(from.Width + (to.Width - from.Width) * percent),
                    (int)(from.Height + (to.Height - from.Height) * percent)
                );
        }

        #endregion

        #region Easers

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static float ease(EaseType easeType, float from, float to, float percent, float duration)
        {
            return lerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Vector2 ease(EaseType easeType, Vector2 from, Vector2 to, float percent, float duration)
        {
            return lerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Vector3 ease(EaseType easeType, Vector3 from, Vector3 to, float percent, float duration)
        {
            return lerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Vector2 easeAngle(EaseType easeType, Vector2 from, Vector2 to, float percent, float duration)
        {
            return angleLerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Vector4 ease(EaseType easeType, Vector4 from, Vector4 to, float percent, float duration)
        {
            return lerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Quaternion ease(EaseType easeType, Quaternion from, Quaternion to, float percent, float duration)
        {
            return Quaternion.Lerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Color ease(EaseType easeType, Color from, Color to, float percent, float duration)
        {
            return lerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Color ease(EaseType easeType, ref Color from, ref Color to, float percent, float duration)
        {
            return lerp(ref from, ref to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Rectangle ease(EaseType easeType, Rectangle from, Rectangle to, float percent, float duration)
        {
            return lerp(from, to, EaseHelper.ease(easeType, percent, duration));
        }

        /// <summary>
        /// Eases a value.
        /// </summary>
        /// <param name="easeType">The name of the easing</param>
        /// <param name="from">Start value</param>
        /// <param name="to">End value</param>
        /// <param name="percent">Percentage (current time/duration)</param>
        /// <param name="duration">The duration of the easing</param>
        /// <returns></returns>
        public static Rectangle ease(EaseType easeType, ref Rectangle from, ref Rectangle to, float percent, float duration)
        {
            return lerp(ref from, ref to, EaseHelper.ease(easeType, percent, duration));
        }

        #endregion

        #region Springs

        /// <summary>
        /// uses the semi-implicit euler method. faster, but not always stable.
        /// see http://allenchou.net/2015/04/game-math-more-on-numeric-springing/
        /// </summary>
        /// <returns>The spring.</returns>
        /// <param name="currentValue">Current value.</param>
        /// <param name="targetValue">Target value.</param>
        /// <param name="velocity">Velocity by reference. Be sure to reset it to 0 if changing the targetValue between calls</param>
        /// <param name="dampingRatio">lower values are less damped and higher values are more damped resulting in less springiness.
        /// should be between 0.01f, 1f to avoid unstable systems.</param>
        /// <param name="angularFrequency">An angular frequency of 2pi (radians per second) means the oscillation completes one
        /// full period over one second, i.e. 1Hz. should be less than 35 or so to remain stable</param>
        public static float fastSpring(float currentValue, float targetValue, ref float velocity, float dampingRatio, float angularFrequency)
        {
            velocity += -2.0f * Base.DeltaTime * dampingRatio * angularFrequency * velocity + Base.DeltaTime * angularFrequency * angularFrequency * (targetValue - currentValue);
            currentValue += Base.DeltaTime * velocity;

            return currentValue;
        }


        /// <summary>
        /// uses the implicit euler method. slower, but always stable.
        /// see http://allenchou.net/2015/04/game-math-more-on-numeric-springing/
        /// </summary>
        /// <returns>The spring.</returns>
        /// <param name="currentValue">Current value.</param>
        /// <param name="targetValue">Target value.</param>
        /// <param name="velocity">Velocity by reference. Be sure to reset it to 0 if changing the targetValue between calls</param>
        /// <param name="dampingRatio">lower values are less damped and higher values are more damped resulting in less springiness.
        /// should be between 0.01f, 1f to avoid unstable systems.</param>
        /// <param name="angularFrequency">An angular frequency of 2pi (radians per second) means the oscillation completes one
        /// full period over one second, i.e. 1Hz. should be less than 35 or so to remain stable</param>
        public static float stableSpring(float currentValue, float targetValue, ref float velocity, float dampingRatio, float angularFrequency)
        {
            var f = 1f + 2f * Base.DeltaTime * dampingRatio * angularFrequency;
            var oo = angularFrequency * angularFrequency;
            var hoo = Base.DeltaTime * oo;
            var hhoo = Base.DeltaTime * hoo;
            var detInv = 1.0f / (f + hhoo);
            var detX = f * currentValue + Base.DeltaTime * velocity + hhoo * targetValue;
            var detV = velocity + hoo * (targetValue - currentValue);

            currentValue = detX * detInv;
            velocity = detV * detInv;

            return currentValue;
        }


        /// <summary>
        /// uses the semi-implicit euler method. slower, but always stable.
        /// see http://allenchou.net/2015/04/game-math-more-on-numeric-springing/
        /// </summary>
        /// <returns>The spring.</returns>
        /// <param name="currentValue">Current value.</param>
        /// <param name="targetValue">Target value.</param>
        /// <param name="velocity">Velocity by reference. Be sure to reset it to 0 if changing the targetValue between calls</param>
        /// <param name="dampingRatio">lower values are less damped and higher values are more damped resulting in less springiness.
        /// should be between 0.01f, 1f to avoid unstable systems.</param>
        /// <param name="angularFrequency">An angular frequency of 2pi (radians per second) means the oscillation completes one
        /// full period over one second, i.e. 1Hz. should be less than 35 or so to remain stable</param>
        public static Vector2 fastSpring(Vector2 currentValue, Vector2 targetValue, ref Vector2 velocity, float dampingRatio, float angularFrequency)
        {
            velocity += -2.0f * Base.DeltaTime * dampingRatio * angularFrequency * velocity + Base.DeltaTime * angularFrequency * angularFrequency * (targetValue - currentValue);
            currentValue += Base.DeltaTime * velocity;

            return currentValue;
        }


        /// <summary>
        /// uses the implicit euler method. faster, but not always stable.
        /// see http://allenchou.net/2015/04/game-math-more-on-numeric-springing/
        /// </summary>
        /// <returns>The spring.</returns>
        /// <param name="currentValue">Current value.</param>
        /// <param name="targetValue">Target value.</param>
        /// <param name="velocity">Velocity by reference. Be sure to reset it to 0 if changing the targetValue between calls</param>
        /// <param name="dampingRatio">lower values are less damped and higher values are more damped resulting in less springiness.
        /// should be between 0.01f, 1f to avoid unstable systems.</param>
        /// <param name="angularFrequency">An angular frequency of 2pi (radians per second) means the oscillation completes one
        /// full period over one second, i.e. 1Hz. should be less than 35 or so to remain stable</param>
        public static Vector2 stableSpring(Vector2 currentValue, Vector2 targetValue, ref Vector2 velocity, float dampingRatio, float angularFrequency)
        {
            var f = 1f + 2f * Base.DeltaTime * dampingRatio * angularFrequency;
            var oo = angularFrequency * angularFrequency;
            var hoo = Base.DeltaTime * oo;
            var hhoo = Base.DeltaTime * hoo;
            var detInv = 1.0f / (f + hhoo);
            var detX = f * currentValue + Base.DeltaTime * velocity + hhoo * targetValue;
            var detV = velocity + hoo * (targetValue - currentValue);

            currentValue = detX * detInv;
            velocity = detV * detInv;

            return currentValue;
        }

        #endregion

    }
}
