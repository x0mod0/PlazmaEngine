using System.Collections.Generic;
using Microsoft.Xna.Framework;
#if !FNA
using Microsoft.Xna.Framework.Input.Touch;
#endif

namespace Plazma.Utilities.InputUtils
{

    /// <summary>
    /// TouchInput class that manages gestures and touch locations.
    /// To enable touch input you must first call EnableTouchSupport()
    /// </summary>
    public class TouchInput
    {

        #region Fields

        public readonly int MouseTouchID = 99;

        public bool IsConnected
        {
            get { return _isConnected; }
        }

        public TouchCollection CurrentTouches
        {
            get { return _currentTouches; }
        }

        public TouchCollection PreviousTouches
        {
            get { return _previousTouches; }
        }

        public List<GestureSample> PreviousGestures
        {
            get { return _previousGestures; }
        }

        public List<GestureSample> CurrentGestures
        {
            get { return _currentGestures; }
        }

        TouchCollection _previousTouches;
        TouchCollection _currentTouches;
        List<GestureSample> _previousGestures = new List<GestureSample>();
        List<GestureSample> _currentGestures = new List<GestureSample>();


#pragma warning disable 0649
        bool _isConnected;
#pragma warning restore 0649

        public readonly List<TouchLocation> GlobalTouches = new List<TouchLocation>(4);
        readonly List<TouchLocation> prevTouches = new List<TouchLocation>(4);

        #endregion

        public TouchInput()
        {
            TouchPanel.EnabledGestures = GestureType.Tap;
        }

        #region Internal

        void onGraphicsDeviceReset()
        {
            Base.Instance.onResetTouchInputReset();
        }

        internal void update()
        {
            if (!_isConnected)
                return;

            _previousTouches = _currentTouches;
            _currentTouches = TouchPanel.GetState();

            // Back up and refresh the locations of touches
            prevTouches.Clear();
            prevTouches.AddRange(GlobalTouches);

            // We need to fix the position of new touches, because they are not
            // scaled for the backbuffer which is
            Vector2 pos;
            GlobalTouches.Clear();
            foreach (var tch in _currentTouches)
            {
                // HERE IS THE PROBLEM
                pos = tch.Position / Base.TargetResolutionScale;

                // can check if the screen sizes are swapped with
                // Base.SwappedScreenSizes

                GlobalTouches.Add(new TouchLocation(tch.Id, tch.State, pos));
            }

            // Gestures
            _previousGestures = _currentGestures;
            _currentGestures.Clear();
            while (TouchPanel.IsGestureAvailable)
                _currentGestures.Add(TouchPanel.ReadGesture());
        }

        public void EnableTouchSupport()
        {
            _isConnected = TouchPanel.GetCapabilities().IsConnected;

            if (_isConnected)
            {
                TouchPanel.DisplayWidth = Base.Graphics.PreferredBackBufferWidth;
                TouchPanel.DisplayHeight = Base.Graphics.PreferredBackBufferHeight;
                Base.Instance.SetTouchSupport(true);
                // trigger onGraphicsDeviceReset() when the Graphics Device is reset and when orientation is changed
                onGraphicsDeviceReset();
            }
        }

        internal TouchLocation? TranslateToScene(TouchLocation touch, Scene scene)
        {
            var worldPoint = scene.Camera.ScreenToCamera(touch.Position);
            if (!scene.Camera.InsideCameraView(worldPoint))
                return null;
            return new TouchLocation(touch.Id, touch.State, worldPoint);
        }
        

        #endregion

        #region Public

        public void EnableGesture(GestureType gesture)
        {
            TouchPanel.EnabledGestures |= gesture;
        }

        #endregion

        #region Checks

        #region Pressed

        /// <summary>
        /// Tells whether a touch was registered pressing the screen in the current frame
        /// </summary>
        public bool Pressed()
        {
            bool pressed = false;

            foreach (var tch in GlobalTouches)
            {
                if (IsPressed(tch))
                    pressed = true;
            }

            return pressed;
        }

        /// <summary>
        /// Tells whether a touch was registered pressing the screen in the given bounds
        /// </summary>
        public bool Pressed(RectBounds bounds)
        {
            bool pressed = false;

            foreach (var tch in GlobalTouches)
                if (IsPressed(tch) &&
                    bounds.Contains(tch.Position, true))
                {
                    pressed = true;
                    break;
                }
            
            return pressed;
        }

        /// <summary>
        /// Checks and returns the list of touches within the given bounds
        /// </summary>
        public List<TouchLocation> PressedTouches(RectBounds bounds)
        {
            List<TouchLocation> touches = new List<TouchLocation>();
            foreach (var tch in GlobalTouches)
                if (IsPressed(tch) &&
                    bounds.Contains(tch.Position, true))
                    touches.Add(tch);
            return touches;
        }

        #endregion

        #region Released

        /// <summary>
        /// Tells whether a touch was registered releasing the screen in the current frame
        /// </summary>
        public bool Released()
        {
            bool released = false;

            foreach (var tch in GlobalTouches)
            {
                if (IsReleased(tch))
                    released = true;
            }

            return released;
        }

        /// <summary>
        /// Tells whether a touch was registered releasing the screen in the given bounds
        /// </summary>
        public bool Released(RectBounds bounds)
        {
            bool released = false;

            foreach (var tch in GlobalTouches)
                if (IsReleased(tch) && 
                    bounds.Contains(tch.Position, true))
                {
                    released = true;
                    break;
                }

            return released;
        }

        /// <summary>
        /// Checks and returns the list of touches within the given bounds
        /// </summary>
        public List<TouchLocation> ReleasedTouches(RectBounds bounds)
        {
            List<TouchLocation> touches = new List<TouchLocation>();
            foreach (var tch in GlobalTouches)
                if (IsReleased(tch) &&
                    bounds.Contains(tch.Position, true))
                    touches.Add(tch);
            return touches;
        }

        #endregion

        #region Held

        /// <summary>
        /// Tells whether a touch was registered moving on the screen in the current frame
        /// </summary>
        public bool Held()
        {
            bool held = false;

            foreach (var tch in GlobalTouches)
            {
                if (IsHeld(tch))
                    held = true;
            }

            return held;
        }

        /// <summary>
        /// Tells whether a touch was registered moving the screen in the given bounds
        /// </summary>
        public bool Held(RectBounds bounds)
        {
            bool held = false;

            foreach (var tch in GlobalTouches)
                if (IsHeld(tch) &&
                    bounds.Contains(tch.Position, true))
                {
                    held = true;
                    break;
                }

            return held;
        }

        /// <summary>
        /// Checks and returns the list of touches within the given bounds
        /// </summary>
        public List<TouchLocation> HeldTouches(RectBounds bounds)
        {
            List<TouchLocation> touches = new List<TouchLocation>();
            foreach (var tch in GlobalTouches)
                if (IsHeld(tch) &&
                    bounds.Contains(tch.Position, true))
                    touches.Add(tch);
            return touches;
        }

        #endregion

        #region Touch Specific checks

        public bool IsPressed(TouchLocation touch)
        {
            return touch.State == TouchLocationState.Pressed;
        }

        public bool IsPressed(int touchID)
        {
            foreach (var tch in GlobalTouches)
            {
                if (tch.Id == touchID && IsPressed(tch))
                    return true;
            }
            return false;
        }

        public bool IsReleased(TouchLocation touch)
        {
            return touch.State == TouchLocationState.Released;
        }

        public bool IsReleased(int touchID)
        {
            foreach (var tch in GlobalTouches)
            {
                if (tch.Id == touchID && IsReleased(tch))
                    return true;
            }
            return false;
        }

        public bool IsHeld(TouchLocation touch)
        {
            return touch.State == TouchLocationState.Moved;
        }

        public bool IsHeld(int touchID)
        {
            foreach (var tch in GlobalTouches)
            {
                if (tch.Id == touchID && IsHeld(tch))
                    return true;
            }
            return false;
        }

        public bool IsInsideRegion(RectBounds bounds, TouchLocation touch)
        {
            return bounds.Contains(touch.Position, true);
        }

        public bool IsInsideRegion(Rectangle bounds, TouchLocation touch)
        {
            RectBounds rb = new RectBounds(bounds);
            return rb.Contains(touch.Position, true);
        }

        public bool ExistsTouchWithID(int touchID)
        {
            foreach (var tch in GlobalTouches)
                if (tch.Id == touchID)
                    return true;
            return false;
        }

        public List<TouchLocation> TouchesAtRegion(RectBounds bounds)
        {
            List<TouchLocation> touches = new List<TouchLocation>();
            foreach (var tch in GlobalTouches)
                if (bounds.Contains(tch.Position))
                    touches.Add(tch);
            return touches;
        }

        public bool IsAnyInsideRegion(RectBounds bounds)
        {
            foreach (var tch in GlobalTouches)
                if (bounds.Contains(tch.Position))
                    return true;
            return false;
        }

        #endregion

        #endregion

    }
}
