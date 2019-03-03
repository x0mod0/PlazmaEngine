using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities
{
    /// <summary>
    /// Holds the information on the object that is being followed by the currently active camera.
    /// </summary>
    public class CameraTarget : Entity
    {

        #region Fields

        // Referenes
        Camera Camera; // The parent object where this object belongs
        Actor following;
        Level level;

        // Values
        Rectangle cameraPad; // Level view padding is saved in the following format (left_side,top,right_side,bottom).
        Vector2 Destination;
        bool isFollowing;
        float easeSpeed;

        // Collections
        List<CameraViewLocker> viewLockers;

        #endregion

        public CameraTarget(Camera camera)
        {
            following = null;
            Position = new Vector2(Base.Width / 2, Base.Height / 2);
            Destination = Position;
            Camera = camera;
            viewLockers = new List<CameraViewLocker>();
            cameraPad = new Rectangle(0,0,0,0);
            isFollowing = false;
            easeSpeed = 0.1f;
        }

        #region Getters and setters

        public void SetTarget(Actor actor)
        {
            following = actor;
            if (following != null)
            {
                Destination = actor.Position;
            }

            isFollowing = following != null;
        }

        public Actor GetTarget()
        {
            return following;
        }

        public bool IsFollowing()
        {
            return isFollowing;
        }

        public void SetApproachEase(float speed)
        {
            easeSpeed = speed;
        }

        public float GetApproachEase()
        {
            return easeSpeed;
        }

        #region Level view padding

        /// <summary>
        /// Sets the padding for the level view.
        /// </summary>
        /// <param name="value">The amount of the padding.</param>
        /// <param name="sides">If true, padding is set on sides, else on top and bottom.</param>
        public void SetLevelViewPadding(int value, bool sides=true)
        {
            if (sides)
                cameraPad = new Rectangle(value, 0, value, 0);
            else
                cameraPad = new Rectangle(0, value, 0, value);
        }

        /// <summary>
        /// Sets the padding for the level view.
        /// </summary>
        /// <param name="sides">The padding amount applied to the sides</param>
        /// <param name="topAndBottom">The padding amount applied to the top and the bottom</param>
        public void SetLevelViewPadding(int sides, int topAndBottom)
        {
            cameraPad = new Rectangle(sides, topAndBottom, sides, topAndBottom);
        }

        /// <summary>
        /// Sets the padding for the level view.
        /// </summary>
        /// <param name="left">Left padding</param>
        /// <param name="right">Right padding</param>
        /// <param name="top">Top padding</param>
        /// <param name="bottom">Bottom padding</param>
        public void SetLevelViewPadding(int left,int right, int top, int bottom)
        {
            cameraPad = new Rectangle(left, top, right, bottom);
        }

        /// <summary>
        /// Sets the padding for the level view
        /// </summary>
        /// <param name="padding">Padding values are saved in following order: left, top , right, bottom.</param>
        public void SetLevelViewPadding(Rectangle padding)
        {
            cameraPad = padding;
        }

        /// <summary>
        /// Returns the padding for the level view.
        /// </summary>
        /// <returns></returns>
        public Rectangle GetLevelViewPadding()
        {
            return cameraPad;
        }

        #endregion


        #endregion

        public override void Awake(Scene scene)
        {
            base.Awake(scene);
            if (level == null)
            {
                if (Scene != null)
                {
                    level = Scene as Level;
                    viewLockers = level.GetEntitiesOfType<CameraViewLocker>();
                }
            }
        }

        public override void Update()
        {
            base.Update();

            level.Camera.Approach(Destination, easeSpeed);

            // Check if we are following an objectss
            if (following == null || !isFollowing)
                return;

            // Look for any view lockers that may obstruct our view
            bool isInsideViewLocker = false;
            foreach (CameraViewLocker lck in viewLockers)
            {
                if (lck.InsideRegion(following.Position))
                {
                    var ls = lck.GetLockState();
                    if (ls == CameraViewLocker.LockState.LockAndCenterView)
                        Destination = lck.GetLockPosition();
                    isInsideViewLocker = true;
                    break;
                }
            }
            if (isInsideViewLocker)
                return;

            // If not inside a view locker, limit the view to the level size
            Destination = following.Position;
            CheckDestinationPosition();
            
        }

        private void CheckDestinationPosition()
        {
            if (Destination.X < level.TopLeft.X+cameraPad.X)
                Destination.X = level.TopLeft.X+ cameraPad.X;
            else if (Destination.X > level.TopLeft.X + level.RoomWidth - cameraPad.Width)
                Destination.X = level.TopLeft.X + level.RoomWidth - cameraPad.Width;

            if (Destination.Y < level.TopLeft.Y + cameraPad.Y)
                Destination.Y = level.TopLeft.Y + cameraPad.Y;
            else if (Destination.Y > level.TopLeft.Y + level.RoomHeight - cameraPad.Height)
                Destination.Y = level.TopLeft.Y + level.RoomHeight - cameraPad.Height;
        }

    }
}
