using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Plazma.Utilities.Universal;
using System.Runtime.CompilerServices;
using Plazma.Utilities.MathUtils;
using Plazma.Utilities.InputUtils;
using Plazma.Utilities.InputUtils.Virtual;
using System;
#if !FNA
using Microsoft.Xna.Framework.Input.Touch;
#endif

namespace Plazma
{
    /// Source: https://github.com/prime31/Nez/tree/master/Nez.Portable
    public static class Input
    {
        public static Emitter<InputEventType, InputEvent> emitter;

        public static GamePadData[] gamePads;
        public const float DEFAULT_DEADZONE = 0.1f;

        /// <summary>
        /// set by the Scene and used to scale mouse input
        /// </summary>
        internal static Vector2 _resolutionScale;
        /// <summary>
        /// set by the Scene and used to scale input
        /// </summary>
        internal static Point _resolutionOffset;
        static KeyboardState _previousKbState;
        static KeyboardState _currentKbState;
        static MouseState _previousMouseState;
        static MouseState _currentMouseState;
        static internal FastList<VirtualInput> _virtualInputs = new FastList<VirtualInput>();
        static int _maxSupportedGamePads;

        public static TouchInput touch;
        
        public static int maxSupportedGamePads
        {
            get { return _maxSupportedGamePads; }
            set
            {
                _maxSupportedGamePads = Mathf.clamp(value, 1, GamePad.MaximumGamePadCount);
                gamePads = new GamePadData[_maxSupportedGamePads];
                for (var i = 0; i < _maxSupportedGamePads; i++)
                    gamePads[i] = new GamePadData((PlayerIndex)i);
            }
        }

        static Input()
        {
            _resolutionOffset = Point.Zero;
            _resolutionScale = Vector2.One;


            emitter = new Emitter<InputEventType, InputEvent>();
            touch = new TouchInput();

            _previousKbState = new KeyboardState();
            _currentKbState = Keyboard.GetState();

            _previousMouseState = new MouseState();
            _currentMouseState = Mouse.GetState();

            maxSupportedGamePads = 1;
        }
        
        public static void update()
        {
            touch.update();

            _previousKbState = _currentKbState;
            _currentKbState = Keyboard.GetState();

            _previousMouseState = _currentMouseState;
            _currentMouseState = Mouse.GetState();

            for (var i = 0; i < _maxSupportedGamePads; i++)
                gamePads[i].update();

            for (var i = 0; i < _virtualInputs.length; i++)
                _virtualInputs.buffer[i].update();
        }
        
        #region Keyboard

        public static KeyboardState previousKeyboardState { get { return _previousKbState; } }

        public static KeyboardState currentKeyboardState { get { return _currentKbState; } }

        #region Key state checks

        /// <summary>
        /// only true if down this frame
        /// </summary>
        /// <returns><c>true</c>, if key pressed was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyPressed(Keys key)
        {
            return _currentKbState.IsKeyDown(key) && !_previousKbState.IsKeyDown(key);
        }


        /// <summary>
        /// true the entire time the key is down
        /// </summary>
        /// <returns><c>true</c>, if key down was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyDown(Keys key)
        {
            return _currentKbState.IsKeyDown(key);
        }


        /// <summary>
        /// true only the frame the key is released
        /// </summary>
        /// <returns><c>true</c>, if key up was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyReleased(Keys key)
        {
            return !_currentKbState.IsKeyDown(key) && _previousKbState.IsKeyDown(key);
        }


        /// <summary>
        /// only true if one of the keys is down this frame
        /// </summary>
        /// <returns><c>true</c>, if key pressed was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyPressed(Keys keyA, Keys keyB)
        {
            return isKeyPressed(keyA) || isKeyPressed(keyB);
        }

        /// <summary>
        /// only true if one of the keys is down this frame
        /// </summary>
        /// <returns><c>true</c>, if key pressed was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyPressed(Keys keyA, Keys keyB, Keys keyC)
        {
            return isKeyPressed(keyA) || isKeyPressed(keyB) || isKeyPressed(keyC);
        }


        /// <summary>
        /// true while either of the keys are down
        /// </summary>
        /// <returns><c>true</c>, if key down was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyDown(Keys keyA, Keys keyB)
        {
            return isKeyDown(keyA) || isKeyDown(keyB);
        }

        /// <summary>
        /// true while either of the keys are down
        /// </summary>
        /// <returns><c>true</c>, if key down was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyDown(Keys keyA, Keys keyB, Keys keyC)
        {
            return isKeyDown(keyA) || isKeyDown(keyB) || isKeyDown(keyC);
        }


        /// <summary>
        /// true only the frame one of the keys are released
        /// </summary>
        /// <returns><c>true</c>, if key up was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyReleased(Keys keyA, Keys keyB)
        {
            return isKeyReleased(keyA) || isKeyReleased(keyB);
        }

        /// <summary>
        /// true only the frame one of the keys are released
        /// </summary>
        /// <returns><c>true</c>, if key up was gotten, <c>false</c> otherwise.</returns>
        public static bool isKeyReleased(Keys keyA, Keys keyB, Keys keyC)
        {
            return isKeyReleased(keyA) || isKeyReleased(keyB) || isKeyReleased(keyC);
        }

        
        #endregion

        #region Multi keys check

        public static bool isShiftDown()
        {
            return isKeyDown(Keys.LeftShift, Keys.RightShift);
        }

        public static bool isControlDown()
        {
            return isKeyDown(Keys.RightControl, Keys.LeftControl);
        }

        public static bool isAltDown()
        {
            return isKeyDown(Keys.LeftAlt, Keys.RightAlt);
        }

        public static bool isShiftPressed()
        {
            return isKeyPressed(Keys.LeftShift, Keys.RightShift);
        }

        public static bool isControlPressed()
        {
            return isKeyPressed(Keys.LeftControl, Keys.RightControl);
        }

        public static bool isAltPressed()
        {
            return isKeyPressed(Keys.LeftAlt, Keys.RightAlt);
        }

        public static bool isShiftReleased()
        {
            return isKeyReleased(Keys.LeftShift, Keys.RightShift);
        }

        public static bool isControlReleased()
        {
            return isKeyReleased(Keys.LeftControl, Keys.RightControl);
        }

        public static bool isAltReleased()
        {
            return isKeyReleased(Keys.LeftAlt, Keys.RightAlt);
        }

        /// <summary>
        /// Checks if one of the f1-f12 keys is pressed.
        /// </summary>
        /// <param name="num">The key to check.</param>
        /// <returns>True if the key is pressed</returns>
        public static bool isFKeyPressed(int num)
        {
            if (num < 1 || num > 12)
            {
                ErrorLogger.WriteAndOpen("Input: Invalid index " + num + " for the pressed f key.");
                return false;
            }
            Keys key = GetF1to12KeyByNum(num);

            return isKeyPressed(key);
        }

        /// <summary>
        /// Checks if one of the f1-f12 keys is released.
        /// </summary>
        /// <param name="num">The key to check.</param>
        /// <returns>True if the key is released</returns>
        public static bool isFKeyReleased(int num)
        {
            if (num < 1 || num > 12)
            {
                ErrorLogger.WriteAndOpen("Input: Invalid index " + num + " for the released f key.");
                return false;
            }
            Keys key = GetF1to12KeyByNum(num);

            return isKeyReleased(key);
        }

        /// <summary>
        /// Checks if one of the f1-f12 keys is held down.
        /// </summary>
        /// <param name="num">The key to check.</param>
        /// <returns>True if the key is down</returns>
        public static bool isFKeyDown(int num)
        {
            if (num < 1 || num > 12)
            {
                ErrorLogger.WriteAndOpen("Input: Invalid index " + num + " for the held f key.");
                return false;
            }
            Keys key = GetF1to12KeyByNum(num);

            return isKeyDown(key);
        }

        private static Keys GetF1to12KeyByNum(int num)
        {
            Keys key;
            switch (num)
            {
                case 1:
                    key = Keys.F1;
                    break;
                case 2:
                    key = Keys.F2;
                    break;
                case 3:
                    key = Keys.F1;
                    break;
                case 4:
                    key = Keys.F1;
                    break;
                case 5:
                    key = Keys.F1;
                    break;
                case 6:
                    key = Keys.F1;
                    break;
                case 7:
                    key = Keys.F1;
                    break;
                case 8:
                    key = Keys.F1;
                    break;
                case 9:
                    key = Keys.F1;
                    break;
                case 10:
                    key = Keys.F1;
                    break;
                case 11:
                    key = Keys.F1;
                    break;
                case 12:
                default:
                    key = Keys.F1;
                    break;
            }
            return key;
        }
        
        #endregion

        #endregion
        
        #region Axis checks

        /// <summary>
        /// Checks if the horizontal axis keys (Left,A or Right,D)are pressed and returns the appropriate value.
        /// </summary>
        /// <returns>Returns 1 if only right axis keys are pressed (Right,D), -1 if only left axis keys are pressed (Left,A) or 0 if none or both are pressed.</returns>
        public static int HorizontalAxisKeyboardValue()
        {
            bool left = isKeyDown(Keys.Left, Keys.A);
            bool right = isKeyDown(Keys.Right, Keys.D);

            if ((left && right) || (!left && !right))
                return 0;

            if (left)
                return -1;

            return 1;
        }

        /// <summary>
        /// Checks if the vertical axis keys (Up,W or Down,S)are pressed and returns the appropriate value.
        /// </summary>
        /// <returns>Returns 1 if only bottom axis keys are pressed (Down,S), -1 if only top axis keys are pressed (Up,W) or 0 if none or both are pressed.</returns>
        public static int VerticalAxisKeyboardValue()
        {
            bool up = isKeyDown(Keys.Up, Keys.W);
            bool down = isKeyDown(Keys.Down, Keys.S);

            if ((up && down) || (!up && !down))
                return 0;

            if (up)
                return -1;

            return 1;
        }

        /// <summary>
        /// Checks for a custom axis where two keys are provided.
        /// </summary>
        /// <param name="KeyRepresentingMinValueOfRange">The key representing the min value of the range of the axis</param>
        /// <param name="KeyRepresentingMaxValueOfRange">The key representing the max value of the range of the axis</param>
        /// <returns>Returns 0 if both or none keys are pressed, 1 if second provided key is pressed or -1 if first provided key is pressed.</returns>
        public static int CustomAxisKeyboardValue(Keys KeyRepresentingMinValueOfRange, Keys KeyRepresentingMaxValueOfRange)
        {
            bool k1 = isKeyDown(KeyRepresentingMinValueOfRange);
            bool k2 = isKeyDown(KeyRepresentingMaxValueOfRange);

            if ((k1 && k2) || (!k1 && k2))
                return 0;
            if (k1)
                return -1;
            return 1;
        }

        /// <summary>
        /// Checks for a custom axis where two sets of keys are provided.
        /// </summary>
        /// <param name="KeyRepresentingMinValueOfRange">The keys representing the min value of the range of the axis</param>
        /// <param name="KeyRepresentingMaxValueOfRange">The keys representing the max value of the range of the axis</param>
        /// <returns>Returns 0 if keys of both or none axis are pressed, 1 if any of the second provided keys is pressed or -1 if any of the first provided keys is pressed.</returns>
        public static int CustomAxisKeyboardValue(Keys[] KeysRepresentingMinValueOfRange, Keys[] KeysRepresentingMaxValueOfRange)
        {
            bool k1 = false;
            bool k2 = false;

            foreach (Keys key in KeysRepresentingMinValueOfRange)
                if (isKeyDown(key))
                {
                    k1 = true;
                    break;
                }
            foreach (Keys key in KeysRepresentingMaxValueOfRange)
                if (isKeyDown(key))
                {
                    k2 = true;
                    break;
                }

            if ((k1 && k2) || (!k1 && k2))
                return 0;
            if (k1)
                return -1;
            return 1;
        }

        #endregion

        #region Mouse

        /// <summary>
        /// returns the previous mouse state. Use with caution as it only contains raw data and does not take camera scaling into affect like
        /// Input.mousePosition does.
        /// </summary>
        /// <value>The state of the previous mouse.</value>
        public static MouseState previousMouseState { get { return _previousMouseState; } }

        /// <summary>
        /// only true if down this frame
        /// </summary>
        public static bool leftMouseButtonPressed
        {
            get { return _currentMouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton == ButtonState.Released; }
        }

        /// <summary>
        /// true while the button is down
        /// </summary>
        public static bool leftMouseButtonDown
        {
            get { return _currentMouseState.LeftButton == ButtonState.Pressed; }
        }

        /// <summary>
        /// true only the frame the button is released
        /// </summary>
        public static bool leftMouseButtonReleased
        {
            get
            {
                return _currentMouseState.LeftButton == ButtonState.Released && _previousMouseState.LeftButton == ButtonState.Pressed;
            }
        }

        /// <summary>
        /// only true if pressed this frame
        /// </summary>
        public static bool rightMouseButtonPressed
        {
            get
            {
                return _currentMouseState.RightButton == ButtonState.Pressed && _previousMouseState.RightButton == ButtonState.Released;
            }
        }

        /// <summary>
        /// true while the button is down
        /// </summary>
        public static bool rightMouseButtonDown
        {
            get { return _currentMouseState.RightButton == ButtonState.Pressed; }
        }

        /// <summary>
        /// true only the frame the button is released
        /// </summary>
        public static bool rightMouseButtonReleased
        {
            get
            {
                return _currentMouseState.RightButton == ButtonState.Released && _previousMouseState.RightButton == ButtonState.Pressed;
            }
        }

        /// <summary>
        /// only true if down this frame
        /// </summary>
        public static bool middleMouseButtonPressed
        {
            get { return _currentMouseState.MiddleButton == ButtonState.Pressed && _previousMouseState.MiddleButton == ButtonState.Released; }
        }

        /// <summary>
        /// true while the button is down
        /// </summary>
        public static bool middleMouseButtonDown
        {
            get { return _currentMouseState.MiddleButton == ButtonState.Pressed; }
        }

        /// <summary>
        /// true only the frame the button is released
        /// </summary>
        public static bool middleMouseButtonReleased
        {
            get
            {
                return _currentMouseState.MiddleButton == ButtonState.Released && _previousMouseState.MiddleButton == ButtonState.Pressed;
            }
        }

        /// <summary>
        /// only true if down this frame
        /// </summary>
        public static bool firstExtendedMouseButtonPressed
        {
            get { return _currentMouseState.XButton1 == ButtonState.Pressed && _previousMouseState.XButton1 == ButtonState.Released; }
        }

        /// <summary>
        /// true while the button is down
        /// </summary>
        public static bool firstExtendedMouseButtonDown
        {
            get { return _currentMouseState.XButton1 == ButtonState.Pressed; }
        }

        /// <summary>
        /// true only the frame the button is released
        /// </summary>
        public static bool firstExtendedMouseButtonReleased
        {
            get { return _currentMouseState.XButton1 == ButtonState.Released && _previousMouseState.XButton1 == ButtonState.Pressed; }
        }

        /// <summary>
        /// only true if down this frame
        /// </summary>
        public static bool secondExtendedMouseButtonPressed
        {
            get { return _currentMouseState.XButton2 == ButtonState.Pressed && _previousMouseState.XButton2 == ButtonState.Released; }
        }

        /// <summary>
        /// true while the button is down
        /// </summary>
        public static bool secondExtendedMouseButtonDown
        {
            get { return _currentMouseState.XButton2 == ButtonState.Pressed; }
        }

        /// <summary>
        /// true only the frame the button is released
        /// </summary>
        public static bool secondExtendedMouseButtonReleased
        {
            get { return _currentMouseState.XButton2 == ButtonState.Released && _previousMouseState.XButton2 == ButtonState.Pressed; }
        }

        /// <summary>
        /// Gets the raw ScrollWheelValue
        /// </summary>
        /// <value>The mouse wheel.</value>
        public static int MouseWheel
        {
            get { return _currentMouseState.ScrollWheelValue; }
        }

        /// <summary>
        /// Gets the delta (difference from previous) ScrollWheelValue
        /// </summary>
        /// <value>The mouse wheel delta.</value>
        public static int MouseWheelDelta
        {
            get { return _currentMouseState.ScrollWheelValue - _previousMouseState.ScrollWheelValue; }
        }

        /// <summary>
        /// Unscaled mouse position. This is the actual screen space value
        /// </summary>
        /// <value>The raw mouse position.</value>
        public static Point RawMousePosition
        {
            get { return new Point(_currentMouseState.X, _currentMouseState.Y); }
        }

        /// <summary>
        /// Gets the delta (difference from previous) of the mouse position
        /// </summary>
        public static Point MousePositionDelta
        {
            get { return new Point(_currentMouseState.X, _currentMouseState.Y) - new Point(_previousMouseState.X, _previousMouseState.Y); }
        }

        public static Point ScaledMousePosition
        {
            get
            {

                var ms = Mouse.GetState();
                var mp = ms.Position.ToVector2();
                var pt = (Vector2.Transform(mp, Matrix.Invert(Base.ScreenMatrix))).ToPoint();

                return pt;
            }
        }
        
        /// <summary>
        /// Tells whether any of the mouse buttons is pressed this frame.
        /// </summary>
        public static bool MouseButtonPressed()
        {
            return leftMouseButtonPressed || rightMouseButtonPressed || middleMouseButtonPressed;
        }

        /// <summary>
        /// Tells whether any of the mouse buttons is being held.
        /// </summary>
        public static bool MouseButtonDown()
        {
            return leftMouseButtonDown || rightMouseButtonDown || middleMouseButtonDown;
        }

        /// <summary>
        /// Tells whether any of the mouse buttons is pressed or held down.
        /// </summary>
        public static bool AnyMouseKeyPressed()
        {
            return MouseButtonPressed() || MouseButtonDown();
        }

        /// <summary>
        /// Tells whether any of the mouse buttons is released.
        /// </summary>
        public static bool MouseButtonReleased()
        {
            return leftMouseButtonReleased || rightMouseButtonReleased || middleMouseButtonReleased;
        }


        #endregion

    }


    public enum InputEventType
    {
        GamePadConnected,
        GamePadDisconnected
    }


    public struct InputEvent
    {
        public int gamePadIndex;
    }


    /// <summary>
    /// comparer that should be passed to a dictionary constructor to avoid boxing/unboxing when using an enum as a key
    /// on Mono
    /// </summary>
    public struct InputEventTypeComparer : IEqualityComparer<InputEventType>
    {
        public bool Equals(InputEventType x, InputEventType y)
        {
            return x == y;
        }


        public int GetHashCode(InputEventType obj)
        {
            return (int)obj;
        }
    }
    
}
