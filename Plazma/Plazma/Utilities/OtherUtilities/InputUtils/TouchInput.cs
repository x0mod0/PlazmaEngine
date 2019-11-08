using System.Collections.Generic;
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
                Base.Instance.SetTouchSupport(true);
                // trigger onGraphicsDeviceReset() when the Graphics Device is reset and when orientation is changed
                onGraphicsDeviceReset();
            }
        }


        #endregion

        #region Public

        public void EnableGesture(GestureType gesture)
        {
            TouchPanel.EnabledGestures |= gesture;
        }

        #endregion

    }
}
