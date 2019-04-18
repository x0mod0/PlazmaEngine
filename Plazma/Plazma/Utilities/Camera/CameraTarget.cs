using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Utilities
{
    /// <summary>
    /// Holds the information on the object that is being followed by the currently active camera.
    /// </summary>
    [UndisablableEntity]
    [UntrackFromInheritance]
    public class CameraTarget: Entity
    {

        #region Fields

        // Referenes
        Camera Camera; // The parent object where this object belongs
        Actor following; // The following target
        Level level;

        // Values
        Vector2 _position;
        new public Vector2 Position
        {
            get
            {
                return _position;
            }
            set
            {
                _position = value;
                awakePositionSet = true;
            }
        } // Overriden property
        Vector2 Destination;
        bool awakePositionSet = false; // Flag that tells if the camera position was set on initialization or not
        bool CancelApproach = false; // Should we cancel the coroutine
        bool isFollowing; // Whether we are following the target or not
        private bool isApproachingDestination=false; // Flag to secure coroutine from firing multiple times
        private float approachTime = 1f; // The time we need to go to the target
        EaseHelper.EaseType easer = EaseHelper.EaseType.Linear; // The easing method applied while approaching
        internal Vector2 CameraShakeAmount = Vector2.Zero;
        public Action OnGetToDestination;

        /// <summary>
        /// Should the view be locked inside the room dimensions. Enabled by default.
        /// </summary>
        public bool LimitViewInsideRoomEnabled { get; set; }
        /// <summary>
        /// The padding that stops the view from moving further on a specific border of the room. Default value: (0,0,0,0).
        /// </summary>
        public Rectangle cameraPad { get; protected set; } // Level view padding is saved in the following format (left_side,top,right_side,bottom).

        // Collections
        List<CameraViewLocker> viewLockers;

        #endregion

        public CameraTarget(Camera camera)
        {
            Collidable = false; // Dont collide with this
            Visible = false; // Dont render this
            following = null;
            isFollowing = false; // Initially we are not following
            Position = new Vector2(Base.Width / 2, Base.Height / 2);
            Destination = Position;
            Camera = camera;
            viewLockers = new List<CameraViewLocker>();
            cameraPad = new Rectangle(0,0,0,0);
            LimitViewInsideRoomEnabled = true;
        }

        #region Getters and setters

        public void SetTarget(Actor actor, bool spawnAtPlace = false)
        {
            following = actor;
            if (following != null)
            {
                Destination = actor.Position;

                if (spawnAtPlace)
                {
                    Position = Destination;
                    //PlaceAtCenter();
                    CheckDestinationPosition();
                    Camera.Position = Position;
                    awakePositionSet = true;
                }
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

        public void SetFollowing(bool enabled=true)
        {
            isFollowing = enabled;
        }

        public void SetApproachTime(float time)
        {
            approachTime = time;
        }

        public float GetApproachTime()
        {
            return approachTime;
        }

        public void SetEasingMethod(EaseHelper.EaseType ease = EaseHelper.EaseType.Linear)
        {
            easer = ease;
        }

        public EaseHelper.EaseType GetEasingMethod()
        {
            return easer;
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

        /// <summary>
        /// Sets the padding for the level view so it is inside the level
        /// </summary>
        public void FitLevelPaddingToView()
        {
            SetLevelViewPadding((int)Camera.ViewportSize.X / 2, (int)Camera.ViewportSize.Y / 2);
        }

        #endregion


        #endregion

        #region Room behaviours

        public override void Awake(Scene scene)
        {
            base.Awake(scene);
            if (level == null)
            {
                if (Scene != null)
                {
                    level = Scene as Level;
                    viewLockers = level.GetEntitiesOfType<CameraViewLocker>();

                    PlaceAtCenter();
                    if (!awakePositionSet)
                        Position = level.TopLeft + level.RoomSize / 2;

                    Camera.Position = Position;
                }
            }
        }

        public override void Update()
        {
            base.Update();
            
            // Go towards the destination
            StartApproachTowardsDestination(approachTime,easer);

            // Check if we are following an objects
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
            
            if (LimitViewInsideRoomEnabled)
                CheckDestinationPosition();
            
        }

        public override void DebugRender(Camera camera)
        {
            base.DebugRender(camera);

            int rectSize = 8;
            Draw.HollowRect(Camera.Position - new Vector2(rectSize / 2), rectSize, rectSize, Color.Yellow);
            if (!AtDestination())
                Draw.HollowRect(Destination - new Vector2(rectSize / 2), rectSize, rectSize, Color.DarkOrange);

        }

        #endregion

        #region Functions

        public bool AtDestination()
        {
            return Camera.Position == Destination;
        }

        private void StartApproachTowardsDestination(float time=1f, EaseHelper.EaseType easeType = EaseHelper.EaseType.QuadInOut)
        {
            // Only approach if we are enabled to do and if the
            // position of the camera doesn't match the destination
            if (!isApproachingDestination)
            {
                if (Camera.Position != Destination)
                    Base.StartCoroutine(ApproachDestination(time, easeType));
                else if (Camera.cameraShaking)
                    Camera.Position = Position + CameraShakeAmount;
            }
                   
        }

        /// <summary>
        /// Coroutine to go directly towards the destination.
        /// </summary>
        /// <param name="time">The time of the approach.</param>
        /// <param name="easeType">The easing that is applied</param>
        /// <returns></returns>
        IEnumerator ApproachDestination(float time, EaseHelper.EaseType easeType)
        {
            if (isApproachingDestination)
                yield break;
            isApproachingDestination = true;

            float elapsed = 0;
            var startPos = Camera.Position;
            var endPos = Destination;
            while (elapsed <= time && !CancelApproach)
            {
                elapsed += Base.DeltaTime;
                var easedPosition = Lerps.ease(easeType, startPos, Destination, elapsed / time, 1);
                Camera.Position = new Vector2((int)easedPosition.X, (int)easedPosition.Y) + CameraShakeAmount;
                yield return null;
            }
            Position = endPos;

            if (Camera.Position == Destination)
            {
                OnGetToDestination?.Invoke();
                OnGetToDestination = null;
            }

            CancelApproach = false;
            isApproachingDestination = false;
        }

        /// <summary>
        /// Check that is performed to secure that the view is inside the room.
        /// </summary>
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

        internal void InstantPosition()
        {
            Camera.Position = Destination;
            Position = Destination;
            CancelApproach = true;
        }

        private void PlaceAtCenter()
        {
            if (level == null)
                return;
            // Preserve the destination
            var d1 = Destination;

            // Calculate the new position
            Destination = Position;// - Camera.ViewportSize/2;
            CheckDestinationPosition();
            Position = Destination;

            // Restore the destination
            Destination = d1;
        }

        #endregion

    }
}
