using Microsoft.Xna.Framework;
using System;
using System.Collections;

namespace Plazma.UI
{
    public class UIButton : UIElement
    {

        #region Fields

        const float HOLDING_TIME_TRESHOLD = 0.2f; // Time that the button is held until it is not registered as holding, but clicking

        bool _dirtySprites; // Refreshes values if flag is true
        int defaultWid, defaultHei; // Default width and height when there is no sprite
        protected UIImage onNormalSprite, onMouseOverSprite, onMouseClickSprite; // Sprites that represent different states of the button
        protected DebugUIImage defaultSprite; // Shown when no sprite is added
        TriState btnHeld; // Tells whether the button is pressed/released okay or outside it's bounds (none-not held, false - pressed, true- held)
        protected float timeBtnHeld;
        protected float lastHeld = 0;
        protected Vector2 curScale = Vector2.One;

        #region Public fields

        public bool IsClickable; // Tells whether or not can the button recieve input
        public int Width { get; private set; } // Width of the button
        public int Height { get; private set; } // Height of the button
        public UILabel ButtonText { get; private set; } // Label containg the text of the button
        public Color ButtonColor { get; private set; } // Button color if the button has no sprites assigned

        public Vector2 GetScale
        {
            get { return curScale; }
        }

        public float LastHeldTime
        {
            get { return lastHeld; }
        }

        public float HoldTime
        {
            get { return timeBtnHeld; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Triggered every frame while the mouse is over button.
        /// </summary>
        public Action OnMouseOver { get; set; }
        /// <summary>
        /// Triggered once the button click is released after clicking (triggered only if the button is clickable).
        /// </summary>
        public Action OnMouseClicked { get; set; }
        /// <summary>
        /// Triggered once the button click is released after being held (triggered only if the button is clickable).
        /// </summary>
        public Action OnMouseHeld { get; set; }
        /// <summary>
        /// Triggered every frame while the button is being held (triggered only if the button is clickable).
        /// The float parameter represents the time the button is being held.
        /// </summary>
        public Action<float> OnMouseHolding { get; set; }

        /// <summary>
        /// Event called once the button was pressed and not yet released
        /// </summary>
        public Action<Vector2> OnInitHolding { get; set; }

        public Action<Vector2> OnMouseOverWithPosition { get; set; }
        public Action<Vector2> OnMouseClickedWithPosition { get; set; }
        public Action<Vector2> OnMouseHeldWithPosition { get; set; }

        #endregion

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a button with a given text and sprites at a given position. If no normal sprite is supplied, the default sprite will be drawn.
        /// </summary>
        public UIButton(Vector2 position, string text, UIImage normalSprite, UIImage mouseOverSprite, UIImage mouseClickSprite, int width = 16, int height = 16) : this((int)position.X, (int)position.Y, text, normalSprite, mouseOverSprite, mouseClickSprite, width, height)
        {
        }

        /// <summary>
        /// Creates a button with a given text and sprites at a given position. If no normal sprite is supplied, the default sprite will be drawn.
        /// </summary>
        public UIButton(int x, int y, string text, UIImage normalSprite, UIImage mouseOverSprite, UIImage mouseClickSprite, int width = 16, int height = 16) : base(x, y)
        {
            // Set the initial values
            _dirtySprites = true;
            IsClickable = true;
            defaultWid = width;
            defaultHei = height;
            Width = width;
            Height = height;
            timeBtnHeld = 0f;
            btnHeld = new TriState();

            // Set the button images
            onNormalSprite = normalSprite;
            if (onNormalSprite != null)
                onNormalSprite.Parent = this;
            onMouseOverSprite = mouseOverSprite;
            if (onMouseOverSprite != null)
                onMouseOverSprite.Parent = this;
            onMouseClickSprite = mouseClickSprite;
            if (onMouseClickSprite != null)
                onMouseClickSprite.Parent = this;

            // Other initialization
            defaultSprite = new DebugUIImage(Width, Height, 0, 0)
            {
                Position = Position,
                Parent = this
            };
            defaultSprite.SetColor(ButtonColor);

            // Set the button text
            ButtonText = new UILabel(new Vector2(x + Width / 2, y + Height / 2), text)
            {
                HAlign = Text.HorizontalAlign.Center,
                VAlign = Text.VerticalAlign.Center,
                Color = Color.Black,
                Parent = this
            };
            ButtonColor = Color.White;

        }

        #endregion

        #region Overriden

        public override void AfterUpdate()
        {
            base.AfterUpdate();

            // Check if any change to the sprites was made
            if (_dirtySprites)
            {
                Width = defaultWid;
                Height = defaultHei;

                // Set the button width/height according to the sprite
                if (onNormalSprite != null)
                {
                    onNormalSprite.Parent = this;
                    Width = onNormalSprite.Width;
                    Height = onNormalSprite.Height;
                }
                else if (onMouseOverSprite != null)
                {
                    onMouseOverSprite.Parent = this;
                    Width = onMouseOverSprite.Width;
                    Height = onMouseOverSprite.Height;
                }
                else if (onMouseClickSprite != null)
                {
                    onMouseClickSprite.Parent = this;
                    Width = onMouseClickSprite.Width;
                    Height = onMouseClickSprite.Height;
                }

                if (defaultSprite.Width != Width || defaultSprite.Height != Height)
                {
                    Scene.Remove(defaultSprite);
                    defaultSprite = new DebugUIImage(Width, Height, 0, 0)
                    {
                        Position = Position,
                        Parent = this
                    };
                    defaultSprite.SetColor(ButtonColor);
                    Scene.Add(defaultSprite);
                }

                _dirtySprites = false;
            }

            // Change the visibility of all the inner components
            {
                ButtonText.Visible = Visible;
                SetButtonVisibility(false);
            }

            // Check where the mouse is and draw different things according to it
            var mousePos = Input.MousePositionScaled;
            Rectangle rect = new Rectangle(Position.ToPoint(), new Point(Width, Height));
            RectBounds _bounds = new RectBounds(rect);
            var tch = Input.Touch.TouchesAtRegion(_bounds);

            // Check if any changes in input were made
            {

                bool pressed = Input.IsMouseKeyPressed(Input.MouseButton.Left) || Input.Touch.Pressed(_bounds);
                bool held = Input.IsMouseKeyDown(Input.MouseButton.Left) || Input.Touch.Held(_bounds);
                bool released = Input.IsMouseKeyReleased(Input.MouseButton.Left) || Input.Touch.Released(_bounds);
                bool regionInteracted = Input.Touch.IsAnyInsideRegion(_bounds);

                if (rect.Contains(mousePos) || regionInteracted)
                {
                    Vector2 touchPosition = new Vector2(-999, -999);
                    if (rect.Contains(mousePos))
                        touchPosition = mousePos.ToVector2();
                    else if (regionInteracted)
                    {
                        if (tch != null && tch.Count > 0)
                            touchPosition = tch[0].Position;
                    }

                    bool mp = pressed || held; // Is the mouse LK presseds
                    if (!mp)
                    {
                        // The mouse is over the button
                        if (onMouseOverSprite != null && IsClickable)
                            onMouseOverSprite.Visible = Visible;
                        else if (onNormalSprite != null)
                            onNormalSprite.Visible = Visible;
                        else if (defaultSprite != null)
                            defaultSprite.Visible = Visible;
                        OnMouseOver?.Invoke();
                    }
                    else
                    {
                        // Change the sprite of the button
                        {
                            if (onMouseClickSprite != null && IsClickable)
                            {
                                if (btnHeld.Value == TriState.TSValue.None)
                                {
                                    if (onMouseOverSprite != null)
                                        onMouseOverSprite.Visible = Visible;
                                    else if (onNormalSprite != null)
                                        onNormalSprite.Visible = Visible;
                                    else if (defaultSprite != null)
                                        defaultSprite.Visible = Visible;
                                }
                                else
                                    onMouseClickSprite.Visible = Visible;
                            }
                            else if (onNormalSprite != null)
                                onNormalSprite.Visible = Visible;
                            else if (defaultSprite != null)
                                defaultSprite.Visible = Visible;
                        }


                        if (btnHeld.Value == TriState.TSValue.False && held)
                        {
                            if (timeBtnHeld > HOLDING_TIME_TRESHOLD)
                                btnHeld.Value = TriState.TSValue.True;
                        }

                        if (btnHeld.Value == TriState.TSValue.None && pressed)
                        {
                            Scheduler.StartCoroutine(CheckTimePressed());
                            btnHeld.Value = TriState.TSValue.False;
                            OnInitHolding?.Invoke(touchPosition);
                        }
                    }

                    if (released)
                    {

                        lastHeld = timeBtnHeld;
                        if (IsClickable)
                        {
                            if (btnHeld == false)
                            {
                                if (OnMouseClickedWithPosition != null)
                                    OnMouseClickedWithPosition.Invoke(touchPosition);
                                else
                                {
                                    if (OnMouseClickedWithPosition != null)
                                        OnMouseClickedWithPosition.Invoke(touchPosition);
                                    else
                                        OnMouseClicked?.Invoke();
                                }

                            }
                            else if (btnHeld == true)
                            {
                                if (OnMouseHeldWithPosition != null)
                                    OnMouseHeldWithPosition.Invoke(touchPosition);
                                else
                                    OnMouseHeld?.Invoke();
                            }
                               
                        }

                        btnHeld.Value = TriState.TSValue.None;
                        timeBtnHeld = 0f;
                    }

                }
                else
                {
                    // Mouse/Touch is outside the button bounds
                    timeBtnHeld = 0f;
                    if (btnHeld.Value != TriState.TSValue.None)
                        btnHeld.Value = TriState.TSValue.None;
                    if (onNormalSprite != null)
                        onNormalSprite.Visible = Visible;
                    else
                        defaultSprite.Visible = Visible;
                }
            }

        }

        public override void DebugRender(Camera camera)
        {
            base.DebugRender(camera);

            if (!Base.Instance.IsUIDebugOn)
                return;
            // Console.WriteLine("" + Base.TargetResolutionScale);
            var np = Position;
            np.X = Position.X;
            np.Y = Position.Y;
            float wid = Width;
            float hei = Height;
            Draw.HollowRect(np, wid, hei, Color.IndianRed);

        }

        public override void Added(Scene scene)
        {
            base.Added(scene);

            // Add components after the button has been added to the scenes
            if (onNormalSprite != null)
                Scene.Add(onNormalSprite, renderer.depthLayer);
            if (onMouseOverSprite != null)
                Scene.Add(onMouseOverSprite, renderer.depthLayer);
            if (onMouseClickSprite != null)
                Scene.Add(onMouseClickSprite, renderer.depthLayer);
            if (defaultSprite != null)
                Scene.Add(defaultSprite, renderer.depthLayer);

            ButtonText.Depth = -5;
            scene.Add(ButtonText, renderer.depthLayer);
        }

        public override void Removed(Scene scene)
        {
            Scene.Remove(ButtonText);
            if (onNormalSprite != null)
                Scene.Remove(onNormalSprite);
            if (onMouseOverSprite != null)
                Scene.Remove(onMouseOverSprite);
            if (onMouseClickSprite != null)
                Scene.Remove(onMouseClickSprite);
            if (defaultSprite != null)
                Scene.Remove(defaultSprite);

            base.Removed(scene);
        }

        #endregion

        #region Private functions

        private void SetButtonVisibility(bool visible)
        {
            if (onNormalSprite != null)
                onNormalSprite.Visible = visible;
            if (onMouseOverSprite != null)
                onMouseOverSprite.Visible = visible;
            if (onMouseClickSprite != null)
                onMouseClickSprite.Visible = visible;
            if (defaultSprite != null)
                defaultSprite.Visible = visible;
        }

        /// <summary>
        /// Checks how much time has passed since the left mouse click was done, and stops counting if it was released
        /// </summary>
        private IEnumerator CheckTimePressed()
        {
            if (timeBtnHeld > 0)
                yield break;

            timeBtnHeld = 0;
            while (true)
            {
                timeBtnHeld += Base.DeltaTime;

                if (timeBtnHeld > HOLDING_TIME_TRESHOLD && IsClickable)
                    OnMouseHolding?.Invoke(timeBtnHeld);

                yield return null;

                if (Input.IsMouseKeyReleased(Input.MouseButton.Left) || timeBtnHeld == 0)
                    break;
            }

        }

        #endregion

        #region Functions

        /// <summary>
        /// Sets the current button text
        /// </summary>
        /// <param name="text"></param>
        public void SetText(string text)
        {
            ButtonText.Text = text;
        }

        /// <summary>
        /// Sets the current button text via the UILabel adding it to the scene automatically.
        /// </summary>
        /// <param name="label">The UILabel object to be set as the current button text.</param>
        public void SetText(UILabel label)
        {
            if (ButtonText != null)
            {
                if (Scene != null)
                    Scene.Remove(ButtonText);
                ButtonText = null;
            }
            ButtonText = label;
            //ButtonText.Depth = Depth - 5; // Should be assigned to UILabel automatically
            Scene.Add(ButtonText, renderer.depthLayer);
        }

        /// <summary>
        /// Sets the button color if there is no sprite assigned
        /// </summary>
        public void SetButtonColor(Color color)
        {
            ButtonColor = color;
        }

        /// <summary>
        /// Sets the sprite for normal display. If null is passed the previous sprite is removed.
        /// </summary>
        /// <param name="sprite">The new sprite to be set</param>
        public void SetSpriteOnNormal(UIImage sprite)
        {
            if (onNormalSprite != null)
            {
                Scene.Remove(onNormalSprite);
                onNormalSprite = null;
            }
            onNormalSprite = sprite;
            onNormalSprite.Position = Position;
            if (sprite != null)
                Scene.Add(onNormalSprite, renderer.depthLayer);
            _dirtySprites = true;
        }

        /// <summary>
        /// Sets the sprite for when mouse is over button. If null is passed the previous sprite is removed.
        /// </summary>
        /// <param name="sprite">The new sprite to be set</param>
        public void SetSpriteMouseOver(UIImage sprite)
        {
            if (onMouseOverSprite != null)
            {
                Scene.Remove(onMouseOverSprite);
                onMouseOverSprite = null;
            }
            onMouseOverSprite = sprite;
            onMouseOverSprite.Position = Position;
            if (sprite != null)
                Scene.Add(onMouseOverSprite, renderer.depthLayer);
            _dirtySprites = true;
        }

        /// <summary>
        /// Sets the sprite for when button is clicked. If null is passed the previous sprite is removed.
        /// </summary>
        /// <param name="sprite">The new sprite to be set</param>
        public void SetSpriteMouseClick(UIImage sprite)
        {
            if (onMouseClickSprite != null)
            {
                Scene.Remove(onMouseClickSprite);
                onMouseClickSprite = null;
            }
            onMouseClickSprite = sprite;
            onMouseClickSprite.Position = Position;
            if (sprite != null)
                Scene.Add(onMouseClickSprite, renderer.depthLayer);
            _dirtySprites = true;
        }

        /// <summary>
        /// Calling this method updates the position of the button as well the text.
        /// </summary>
        /// <param name="position">The new position of the button</param>
        public void SetPosition(int x,int y)
        {
            SetPosition(new Vector2(x, y));
        }
        
        /// <summary>
        /// Calling this method updates the position of the button as well the text.
        /// </summary>
        /// <param name="position">The new position of the button</param>
        public void SetPosition(Vector2 position)
        {
            Position = position;
            var txtPos = new Vector2(Width / 2, Height / 2); // ButtonText.Position;
            ButtonText.Position = this.Position + txtPos;
            ButtonText.UpdateText();

        }

        public void SetScale(float scale)
        {
            SetScale(new Vector2(scale));
        }

        public void SetScale(Vector2 scale)
        {
            curScale = scale;
            bool setVal = false;

            if (onNormalSprite != null)
            {
                onNormalSprite.Scale = scale;
                Width = onNormalSprite.Width;
                Height = onNormalSprite.Height;
                setVal = true;
            }

            if (onMouseOverSprite != null)
            {
                onMouseOverSprite.Scale = scale;
                if (!setVal)
                {
                    Width = onMouseOverSprite.Width;
                    Height = onMouseOverSprite.Height;
                    setVal = true;
                }
            }

            if (onMouseClickSprite != null)
            {
                onMouseClickSprite.Scale = scale;
                if (!setVal)
                {
                    Width = onMouseClickSprite.Width;
                    Height = onMouseClickSprite.Height;
                    setVal = true;
                }
            }

            if (defaultSprite != null)
            {
                defaultSprite.Scale = scale;
                if (!setVal)
                {
                    Width = defaultSprite.Width;
                    Height = defaultSprite.Height;
                    setVal = true;
                }
            }
            ButtonText.Scale *= scale;
            ButtonText.Position = new Vector2(X + Width / 2, Y + Height / 2);
        }

        #endregion

    }

}
