using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Plazma.Utilities.Universal;
using System.Runtime.CompilerServices;
using Plazma.Utilities.MathUtils;
using Plazma.Utilities.InputUtils;
using System;
#if !FNA
using Microsoft.Xna.Framework.Input.Touch;
#endif

namespace Plazma
{
    
    /// <summary>
    /// Class that manages all the Mouse and Keyboard input
    /// </summary>
    public static class Input
    {
        #region Fields

        #region Mouse and keyboard

        public enum MouseButton { None = 0, Left, Right, Middle }

        static KeyboardState _prevKbState;
        static KeyboardState _curKbState;
        static MouseState _prevMouseState;
        static MouseState _curMouseState;

        #endregion

        #region Gamepads and touch

        public const float DEFAULT_GAMEPAD_DEADZONE = 0.1f;
        public static Emitter<InputEventType, InputEvent> emitter;
        public static GamePadData[] gamePads;
        public static TouchInput Touch;

        static int _maxSupportedGamePads;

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

        #endregion

        #endregion

        #region Properties

        public static KeyboardState PreviousKeyboardState
        {
            get { return _prevKbState; }
        }
        public static KeyboardState CurrentKeyboardState
        {
            get { return _curKbState; }
        }

        #endregion

        #region Internal

        static Input()
        {
            _prevKbState = new KeyboardState();
            _curKbState = Keyboard.GetState();

            _prevMouseState = new MouseState();
            _curMouseState = Mouse.GetState();

            // Other inputs
            emitter = new Emitter<InputEventType, InputEvent>();
            Touch = new TouchInput();

            maxSupportedGamePads = 1;
        }

        public static void Update()
        {
            Touch.update();

            _prevKbState = _curKbState;
            _curKbState = Keyboard.GetState();

            _prevMouseState = _curMouseState;
            _curMouseState = Mouse.GetState();

            for (var i = 0; i < _maxSupportedGamePads; i++)
                gamePads[i].update();

        }

        /// <summary>
        /// Gets key from provided number.
        /// </summary>
        /// <param name="number">The number to return</param>
        /// <param name="numPad">If true, NumPad key is returned, else Digit key (above the letters) is returned.</param>
        /// <returns>The key for the provided number, or none if the number is not in range [0-9].</returns>
        public static Keys GetKeyFromNumber(int number, bool numPad = true)
        {
            Keys key = Keys.None;

            switch (number)
            {
                case 0:
                    if (numPad)
                        key = Keys.NumPad0;
                    else
                        key = Keys.D0;
                    break;
                case 1:
                    if (numPad)
                        key = Keys.NumPad1;
                    else
                        key = Keys.D1;
                    break;
                case 2:
                    if (numPad)
                        key = Keys.NumPad2;
                    else
                        key = Keys.D2;
                    break;
                case 3:
                    if (numPad)
                        key = Keys.NumPad3;
                    else
                        key = Keys.D3;
                    break;
                case 4:
                    if (numPad)
                        key = Keys.NumPad4;
                    else
                        key = Keys.D4;
                    break;
                case 5:
                    if (numPad)
                        key = Keys.NumPad5;
                    else
                        key = Keys.D5;
                    break;
                case 6:
                    if (numPad)
                        key = Keys.NumPad6;
                    else
                        key = Keys.D6;
                    break;
                case 7:
                    if (numPad)
                        key = Keys.NumPad7;
                    else
                        key = Keys.D7;
                    break;
                case 8:
                    if (numPad)
                        key = Keys.NumPad8;
                    else
                        key = Keys.D8;
                    break;
                case 9:
                    if (numPad)
                        key = Keys.NumPad9;
                    else
                        key = Keys.D9;
                    break;
            }

            return key;
        }

        /// <summary>
        /// Gets the key of the provided letter.
        /// </summary>
        /// <param name="letter">The letter to get the key from</param>
        /// <returns>The key for the provided letter, or None if a faulty character was provided.</returns>
        public static Keys GetKeyFromLetter(char letter)
        {
            if (!Char.IsLetter(letter))
                return Keys.None;
            // Because there might be platform specific conversions of letters,
            // we calculate the position in the alphabet and add it to the enum key
            int letterAmnt = Char.ToLower(letter) - 'a';
            Keys key = (Keys)((int)Keys.A + letterAmnt);
            return key;
        }

        #endregion

        #region Functions

        #region Keyboard

        #region General Checks

        /// <summary>
        /// Checks if a key was pressed this frame.
        /// </summary>
        public static bool IsKeyPressed(Keys key)
        {
            return _curKbState.IsKeyDown(key) && !_prevKbState.IsKeyDown(key);
        }

        /// <summary>
        /// Checks if a key is being held down.
        /// </summary>
        public static bool IsKeyDown(Keys key)
        {
            return _curKbState.IsKeyDown(key);
        }

        /// <summary>
        /// Checks if a key was released this frame.
        /// </summary>
        public static bool IsKeyReleased(Keys key)
        {
            return !_curKbState.IsKeyDown(key) && _prevKbState.IsKeyDown(key);
        }

        /// <summary>
        /// Checks if any of the keys is pressed.
        /// </summary>
        public static bool IsKeyPressed(params Keys[] keys)
        {
            foreach (Keys key in keys)
                if (IsKeyPressed(key))
                    return true;
            return false;
        }

        /// <summary>
        /// Checks if any of the keys is released.
        /// </summary>
        public static bool IsKeyReleased(params Keys[] keys)
        {
            foreach (Keys key in keys)
                if (IsKeyReleased(key))
                    return true;
            return false;
        }

        /// <summary>
        /// Checks if any of the keys is down.
        /// </summary>
        public static bool IsKeyDown(params Keys[] keys)
        {
            foreach (Keys key in keys)
                if (IsKeyDown(key))
                    return true;
            return false;
        }

        /// <summary>
        /// Checks if all of the keys are being held down.
        /// </summary>
        public static bool AreAllKeysDown(params Keys[] keys)
        {
            if (keys.Length == 0)
                return false;
            for (int i = 0; i < keys.Length; i++)
                if (!IsKeyDown(keys[i]))
                    return false;
            return true;
        }

        #endregion

        #region Button-specific Checks

        #region Shift

        public static bool IsShiftPressed()
        {
            return IsKeyPressed(Keys.LeftShift, Keys.RightShift);
        }

        public static bool IsShiftDown()
        {
            return IsKeyDown(Keys.LeftShift, Keys.RightShift);
        }

        public static bool IsShiftReleased()
        {
            return IsKeyReleased(Keys.LeftShift, Keys.RightShift);
        }

        #endregion

        #region Control

        public static bool IsControlPressed()
        {
            return IsKeyPressed(Keys.LeftControl, Keys.RightControl);
        }

        public static bool IsControlDown()
        {
            return IsKeyDown(Keys.LeftControl, Keys.RightControl);
        }

        public static bool IsControlReleased()
        {
            return IsKeyReleased(Keys.LeftControl, Keys.RightControl);
        }

        #endregion

        #region Alt

        public static bool IsAltPressed()
        {
            return IsKeyPressed(Keys.LeftAlt, Keys.RightAlt);
        }

        public static bool IsAltDown()
        {
            return IsKeyDown(Keys.LeftAlt, Keys.RightAlt);
        }

        public static bool IsAltReleased()
        {
            return IsKeyReleased(Keys.LeftAlt, Keys.RightAlt);
        }

        #endregion

        #region Windows

        public static bool IsWindowsPressed()
        {
            return IsKeyPressed(Keys.LeftWindows, Keys.RightWindows);
        }

        public static bool IsWindowsDown()
        {
            return IsKeyDown(Keys.LeftWindows, Keys.RightWindows);
        }

        public static bool IsWindowsReleased()
        {
            return IsKeyReleased(Keys.LeftWindows, Keys.RightWindows);
        }

        #endregion

        #region Enter

        public static bool IsEnterPressed()
        {
            return IsKeyPressed(Keys.Enter);
        }

        public static bool IsEnterDown()
        {
            return IsKeyDown(Keys.Enter);
        }

        public static bool IsEnterReleased()
        {
            return IsKeyReleased(Keys.Enter);
        }

        #endregion

        #region Numpad keys

        /// <summary>
        /// Checks if a numpad number (0-9) is pressed.
        /// </summary>
        /// <param name="num">The number to check</param>
        public static bool IsNumPadKeyPressed(int num)
        {
            if (num < 0 || num > 9)
                return false;
            return IsKeyPressed(GetKeyFromNumber(num));
        }
        /// <summary>
        /// Checks if a numpad number (0-9) is down.
        /// </summary>
        /// <param name="num">The number to check</param>
        public static bool IsNumPadKeyDown(int num)
        {
            if (num < 0 || num > 9)
                return false;
            return IsKeyDown(GetKeyFromNumber(num));
        }
        /// <summary>
        /// Checks if a numpad number (0-9) is released.
        /// </summary>
        /// <param name="num">The number to check</param>
        public static bool IsNumPadKeyReleased(int num)
        {
            if (num < 0 || num > 9)
                return false;
            return IsKeyReleased(GetKeyFromNumber(num));
        }

        #endregion

        #region Digit keys

        /// <summary>
        /// Checks if a digit number (0-9) is pressed (the number above the letters).
        /// </summary>
        /// <param name="num">The number to check</param>
        public static bool IsDigitKeyPressed(int num)
        {
            if (num < 0 || num > 9)
                return false;
            return IsKeyPressed(GetKeyFromNumber(num, false));
        }
        /// <summary>
        /// Checks if a digit number (0-9) is down (the number above the letters).
        /// </summary>
        /// <param name="num">The number to check</param>
        public static bool IsDigitKeyDown(int num)
        {
            if (num < 0 || num > 9)
                return false;
            return IsKeyDown(GetKeyFromNumber(num, false));
        }
        /// <summary>
        /// Checks if a digit number (0-9) is released (the number above the letters).
        /// </summary>
        /// <param name="num">The number to check</param>
        public static bool IsDigitKeyReleased(int num)
        {
            if (num < 0 || num > 9)
                return false;
            return IsKeyReleased(GetKeyFromNumber(num, false));
        }

        #endregion

        #region Letter keys

        public static bool IsLetterKeyPressed(char letter)
        {
            if (!Char.IsLetter(letter))
                return false;

            return IsKeyPressed(GetKeyFromLetter(letter));
        }

        public static bool IsLetterKeyDown(char letter)
        {
            if (!Char.IsLetter(letter))
                return false;

            return IsKeyDown(GetKeyFromLetter(letter));
        }

        public static bool IsLetterKeyReleased(char letter)
        {
            if (!Char.IsLetter(letter))
                return false;

            return IsKeyReleased(GetKeyFromLetter(letter));
        }

        #endregion

        #endregion

        #region Other

        #region Axis checks


        /// <summary>
        /// Checks if the horizontal axis keys (Left,A or Right,D)are pressed and returns the appropriate value.
        /// </summary>
        /// <param name="checkPressedNotHeld">If true, the keys are checked for being pressed in the current frame. If false, keys are cheked for being held down.</param>
        /// <returns>Returns 1 if only right axis keys are pressed (Right,D), -1 if only left axis keys are pressed (Left,A) or 0 if none or both are pressed.</returns>
        public static int HorizontalAxisKeyboardValue(bool checkPressedNotHeld=false)
        {
            bool left = !checkPressedNotHeld ? IsKeyDown(Keys.Left, Keys.A) : IsKeyPressed(Keys.Left, Keys.A);
            bool right = !checkPressedNotHeld ? IsKeyDown(Keys.Right, Keys.D) : IsKeyPressed(Keys.Right, Keys.D);

            if ((left && right) || (!left && !right))
                return 0;

            if (left)
                return -1;

            return 1;
        }

        /// <summary>
        /// Checks if the vertical axis keys (Up,W or Down,S)are pressed and returns the appropriate value.
        /// </summary>
        /// /// <param name="checkPressedNotHeld">If true, the keys are checked for being pressed in the current frame. If false, keys are cheked for being held down.</param>
        /// <returns>Returns 1 if only bottom axis keys are pressed (Down,S), -1 if only top axis keys are pressed (Up,W) or 0 if none or both are pressed.</returns>
        public static int VerticalAxisKeyboardValue(bool checkPressedNotHeld=false)
        {
            bool up = !checkPressedNotHeld ? IsKeyDown(Keys.Up, Keys.W) : IsKeyPressed(Keys.Up, Keys.W);
            bool down = !checkPressedNotHeld ? IsKeyDown(Keys.Down, Keys.S) : IsKeyPressed(Keys.Down, Keys.S);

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
            bool k1 = IsKeyDown(KeyRepresentingMinValueOfRange);
            bool k2 = IsKeyDown(KeyRepresentingMaxValueOfRange);

            if ((k1 && k2) || (!k1 && !k2))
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
                if (IsKeyDown(key))
                {
                    k1 = true;
                    break;
                }
            foreach (Keys key in KeysRepresentingMaxValueOfRange)
                if (IsKeyDown(key))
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

        #endregion

        #endregion

        #region Mouse

        public static bool IsMouseKeyPressed(MouseButton mb)
        {
            if (mb == MouseButton.Left)
                return _curMouseState.LeftButton == ButtonState.Pressed && _prevMouseState.LeftButton == ButtonState.Released;
            else if (mb == MouseButton.Right)
                return _curMouseState.RightButton == ButtonState.Pressed && _prevMouseState.RightButton == ButtonState.Released;
            else if (mb == MouseButton.Middle)
                return _curMouseState.MiddleButton == ButtonState.Pressed && _prevMouseState.MiddleButton == ButtonState.Released;
            else
                return false;
        }

        public static bool IsMouseKeyDown(MouseButton mb)
        {
            if (mb == MouseButton.Left)
                return _curMouseState.LeftButton == ButtonState.Pressed;
            else if (mb == MouseButton.Right)
                return _curMouseState.RightButton == ButtonState.Pressed;
            else if (mb == MouseButton.Middle)
                return _curMouseState.MiddleButton == ButtonState.Pressed;
            else
                return false;
        }

        public static bool IsMouseKeyReleased(MouseButton mb)
        {
            if (mb == MouseButton.Left)
                return _curMouseState.LeftButton == ButtonState.Released;
            else if (mb == MouseButton.Right)
                return _curMouseState.RightButton == ButtonState.Released;
            else if (mb == MouseButton.Middle)
                return _curMouseState.MiddleButton == ButtonState.Released;
            else
                return false;
        }

        /// <summary>
        /// Returns the raw amount of the scroll wheel.
        /// </summary>
        public static int ScrollAmount
        {
            get { return _curMouseState.ScrollWheelValue; }
        }

        /// <summary>
        /// Returns the delta (difference) between the scroll amount of the previous and current frame.
        /// </summary>
        /// <returns></returns>
        public static int ScrollAmountDelta
        {
            get { return _curMouseState.ScrollWheelValue - _prevMouseState.ScrollWheelValue; }
        }

        /// <summary>
        /// Gets the current position of the mouse
        /// </summary>
        public static Point MousePosition
        {
            get { return new Point(_curMouseState.X, _curMouseState.Y); }
        }

        /// <summary>
        /// Gets the delta (difference) between the mouse positions of the previous and current frame.
        /// </summary>
        public static Point MousePositionDelta
        {
            get { return new Point(_curMouseState.X, _curMouseState.Y) - new Point(_prevMouseState.X, _prevMouseState.Y); }
        }

        /// <summary>
        /// Gets the current position of the mouse, scaled to the world coordinates
        /// </summary>
        public static Point MousePositionScaled
        {
            get
            {
                var mp = Mouse.GetState().Position.ToVector2();
                var pt = (Vector2.Transform(mp, Matrix.Invert(Base.ScreenMatrix))).ToPoint();

                return pt;
            }
        }

        #endregion

        #region Key Checks

        /// <summary>
        /// Checks whether the provided key is a letter or not
        /// </summary>
        public static bool CheckIfLetterKey(Keys key)
        {
            bool isLK = false;

            if (key >= Keys.A && key <= Keys.Z)
                isLK = true;

            return isLK;
        }

        /// <summary>
        /// Checks whether the provided key is a number or not.
        /// (Note: if a num key is checked, the function will return true ONLY if num lock is turned on).
        /// </summary>
        public static bool CheckIfNumberKey(Keys key)
        {
            bool isNK = false;

            if ((key >= Keys.D0 && key <= Keys.D9) || 
                (key >= Keys.NumPad0 && key <= Keys.NumPad9 && CurrentKeyboardState.NumLock))
                isNK = true;

            return isNK;
        }

        /// <summary>
        /// Checks whether the provided key is one of the following modifier keys: ctrl, shift, alt, windows.
        /// </summary>
        public static bool CheckIfModifierKey(Keys key)
        {
            var mkeys = new Keys[] {Keys.LeftAlt,Keys.RightAlt, Keys.LeftControl, Keys.RightControl,
                                    Keys.LeftShift, Keys.RightShift, Keys.LeftWindows, Keys.RightWindows};
            foreach (Keys ki in mkeys)
                if (key == ki)
                    return true;
            return false;
        }

        /// <summary>
        /// Checks whether the provided key is one of the following navigation keys: arrow keys, home, end, page up/down.
        /// </summary>
        public static bool CheckIfNavigationKey(Keys key)
        {
            var nkeys = new Keys[] {Keys.Left,Keys.Right, Keys.Up, Keys.Down, Keys.Home,
                                    Keys.End, Keys.PageUp, Keys.PageDown};
            foreach (Keys ki in nkeys)
                if (key == ki)
                    return true;

            return false;
        }

        /// <summary>
        /// Checks whether the provided key is one of the following lock keys: num lock, caps lock.
        /// </summary>
        public static bool CheckIfLockKey(Keys key)
        {
            var lkeys = new Keys[] { Keys.NumLock, Keys.CapsLock };
            foreach (Keys ki in lkeys)
                if (key == ki)
                    return true;

            return false;
        }

        /// <summary>
        /// Checks whether the provided key is one of the following editing keys: enter, space, backspace, tab, insert, delete
        /// </summary>
        public static bool CheckIfEditingKey(Keys key)
        {
            var ekeys = new Keys[] { Keys.Enter, Keys.Space, Keys.Back, Keys.Tab, Keys.Insert, Keys.Delete };
            foreach (Keys ki in ekeys)
                if (key == ki)
                    return true;
            return false;
        }

        /// <summary>
        /// Compares two keys and returns if they are the same key.
        /// </summary>
        public static bool CompareKeys(Keys k1, Keys k2)
        {
            return k1 == k2;
        }

        #endregion

        #endregion

    }

    #region Input stuff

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

    #endregion
}
