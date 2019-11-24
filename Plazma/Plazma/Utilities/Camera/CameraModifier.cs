using Microsoft.Xna.Framework;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities
{
    public class CameraModifier
    {

        #region Fields

        public enum FlipOrientation { None = 1, Vertical, Horizontal, Both };

        #region References

        Camera Camera;

        #endregion

        #endregion

        public CameraModifier(Camera camera)
        {
            Camera = camera;
        }

        #region Functions

        /// <summary>
        /// Sets the camera angle. Values will be wrapped if outside range [0-359].
        /// </summary>
        /// <param name="angle">The angle of the camera. Default is 0.</param>
        public void SetCameraAngle(int angle)
        {
            float val = angle % 360;
            Camera.Angle = val.ToRad();
        }

        /// <summary>
        /// Sets the camera zoom. Smaller values mean zooming out, while bigger values mean zooming in.
        /// Zoom amount can be inside range [0.1 , 5] .
        /// </summary>
        /// <param name="zoom">The zoom amount. Default is 1f.</param>
        public void SetCameraZoom(float zoom)
        {
            var val = Calc.Clamp(zoom, 0.1f, 5);
            Camera.Zoom = val;
        }

        /// <summary>
        /// Sets the camera orientation flipped in a direction or none.
        /// </summary>
        /// <param name="orientation"></param>
        public void SetCameraFlipOrientation(FlipOrientation orientation)
        {
            switch (orientation)
            {
                case FlipOrientation.None:
                    Camera.Orientation = Vector2.One;
                    break;
                case FlipOrientation.Vertical:
                    Camera.Orientation = new Vector2(1,-1);
                    break;
                case FlipOrientation.Horizontal:
                    Camera.Orientation = new Vector2(-1, 1);
                    break;
                case FlipOrientation.Both:
                    Camera.Orientation = Vector2.One*(-1);
                    break;
            }
        }

        /// <summary>
        /// Makes the camera shake for a certain duration of time with the given strength.
        /// Additionaly, you can define the decreaseFactor that lets the shake strength fade over time.
        /// </summary>
        /// <param name="duration">The length of the screen shake</param>
        /// <param name="strength">The strength of the screen shake</param>
        /// <param name="decreaseFactor">The decrementing of the strength each frame</param>
        /// <param name="shakeDirection">The direction in which the camera will be shaked. If no value is specified, a random direction will be chosen</param>
        public void SetCameraShake(float duration, int strength, float decreaseFactor=0, Vector2? shakeDirection=null)
        {
            if (!Camera.cameraShaking)
            {
                Camera.cameraShaking = true;
                Scheduler.StartCoroutine(DoCameraShake(duration, strength, decreaseFactor,shakeDirection));
            }
        }

        #endregion

        #region Internal

        private IEnumerator DoCameraShake(float duration, int strength, float decreaseFactor, Vector2? shakeDir=null)
        {
            float elapsed = 0f;
            float shakeAmount = strength;
            float sceneIntervalCheck = 0.037f; // Perform after this much seconds pass

            while (elapsed <= duration && Camera.cameraShaking)
            {
                if (Camera.Target.Scene.IntervalCheck.OnInterval(sceneIntervalCheck))
                {
                    var sd = shakeDir ?? Calc.Random.ShakeVector();
                    Camera.Target.CameraShakeAmount = sd * shakeAmount;
                    shakeAmount -= decreaseFactor;
                    if (shakeAmount < 0)
                        shakeAmount = 0;
                }
                yield return null;
                elapsed += Base.DeltaTime;
            }

            Camera.Target.CameraShakeAmount = Vector2.Zero;
            Camera.cameraShaking = false;
        }

        #endregion

    }
}
