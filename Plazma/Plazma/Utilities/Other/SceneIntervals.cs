using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities.Other
{
    public class SceneIntervals
    {
        Scene Scene;

        public SceneIntervals(Scene scene)
        {
            Scene = scene;
        }

        public void SetScene(Scene scene)
        {
            Scene = scene;
        }

        #region Functions

        /// <summary>
        /// Returns whether the Scene timer has passed the given time interval since the last frame. Ex: given 2.0f, this will return true once every 2 seconds
        /// </summary>
        /// <param name="interval">The time interval to check for</param>
        /// <returns></returns>
        public bool OnInterval(float interval)
        {
            return (int)((Scene.TimeActive - Base.DeltaTime) / interval) < (int)(Scene.TimeActive / interval);
        }

        /// <summary>
        /// Returns whether the Scene timer has passed the given time interval since the last frame. Ex: given 2.0f, this will return true once every 2 seconds
        /// </summary>
        /// <param name="interval">The time interval to check for</param>
        /// <returns></returns>
        public bool OnInterval(float interval, float offset)
        {
            return Math.Floor((Scene.TimeActive - offset - Base.DeltaTime) / interval) < Math.Floor((Scene.TimeActive - offset) / interval);
        }

        public bool BetweenInterval(float interval)
        {
            return Mathf.BetweenInterval(Scene.TimeActive, interval);
        }

        public bool OnRawInterval(float interval)
        {
            return (int)((Scene.RawTimeActive - Base.RawDeltaTime) / interval) < (int)(Scene.RawTimeActive / interval);
        }

        public bool OnRawInterval(float interval, float offset)
        {
            return Math.Floor((Scene.RawTimeActive - offset - Base.RawDeltaTime) / interval) < Math.Floor((Scene.RawTimeActive - offset) / interval);
        }

        public bool BetweenRawInterval(float interval)
        {
            return Mathf.BetweenInterval(Scene.RawTimeActive, interval);
        }

        #endregion

    }
}
