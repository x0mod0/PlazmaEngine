using Microsoft.Xna.Framework;
using Plazma.Renderers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.UI
{
    /*
    [UndisablableEntity]
    public class UIButtonOLD : UIElement
    {

        #region Fields

        const float HOLDING_TIME_CONSTANT = 0.2f; // Time that the button is held until it is not registered as holding, but clicking

        bool _dirtySprites; // Refreshes values if flag is true
        int defaultWid, defaultHei; // Default width and height when there is no sprite
        Sprite onNormalSprite, onMouseOverSprite, onMouseClickSprite; // Sprites that represent different states of the button
        DefaultPlazmaSprite defaultSprite; // Shown when no sprite is added
        TriState btnHeld; // Tells whether the button is pressed/released okay or outside it's bounds (none-not held, false - pressed, true- held)
        float timeBtnHeld;

        public bool IsClickable; // Tells whether or not can the button recieve input
        public new int Width { get; private set; } // Width of the button
        public new int Height { get; private set; } // Height of the button
        public UILabelOLD ButtonText { get; private set; } // Label containg the text of the button
        public Color ButtonColor { get; private set; } // Button color if the button has no sprites assigned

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

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a button with a given text and sprites at a given position. If no normal sprite is supplied, the default sprite will be drawn.
        /// </summary>
        public UIButtonOLD(Vector2 position, string text, Sprite normalSprite, Sprite mouseOverSprite, Sprite mouseClickSprite, int width = 16, int height = 16) : this((int)position.X, (int)position.Y, text, normalSprite, mouseOverSprite, mouseClickSprite, width, height)
        {
        }

        /// <summary>
        /// Creates a button with a given text and sprites at a given position. If no normal sprite is supplied, the default sprite will be drawn.
        /// </summary>
        public UIButtonOLD(int x, int y, string text, Sprite normalSprite, Sprite mouseOverSprite, Sprite mouseClickSprite, int width=16, int height=16) : base(x,y)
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

            // Set the button text
            ButtonText = new UILabelOLD(new Vector2(x + width / 2, y + height / 2), text)
            {
                HAlign = Text.HorizontalAlign.Center,
                VAlign = Text.VerticalAlign.Center,
                Color = Color.Black
            };
            ButtonColor = Color.White;

            // Set the button images
            onNormalSprite = normalSprite;
            onMouseOverSprite = mouseOverSprite;
            onMouseClickSprite = mouseClickSprite;

            // Other initialization
            defaultSprite = new DefaultPlazmaSprite(Width, Height, 0, 0);
            defaultSprite.SetColor(ButtonColor);
        }
        
        #endregion

        #region Overriden

        public override void Awake(Scene scene)
        {
            base.Awake(scene);

            // Add components after the button has been added to the scenes
            if (onNormalSprite != null)
                Add(onNormalSprite);
            if (onMouseOverSprite != null)
                Add(onMouseOverSprite);
            if (onMouseClickSprite != null)
                Add(onMouseClickSprite);
            if (defaultSprite != null)
                Add(defaultSprite);

        }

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
                    Width = onNormalSprite.Texture.Width;
                    Height = onNormalSprite.Texture.Height;
                }
                else if (onMouseOverSprite != null)
                {
                    Width = onMouseOverSprite.Texture.Width;
                    Height = onMouseOverSprite.Texture.Height;
                }
                else if (onMouseClickSprite != null)
                {
                    Width = onMouseClickSprite.Texture.Width;
                    Height = onMouseClickSprite.Texture.Height;
                }

                if (defaultSprite.Width!=Width || defaultSprite.Height != Height)
                {
                    Remove(defaultSprite);
                    defaultSprite = new DefaultPlazmaSprite(Width, Height, 0, 0);
                    defaultSprite.SetColor(ButtonColor);
                    Add(defaultSprite);
                }

                _dirtySprites = false;
            }

            // Change the visibility of all the inner components
            {
                ButtonText.Visible = Visible;
                SetButtonVisibility(false);
            }

            // Check where the mouse is and draw different things according to it
            var mousePos = Input.ScaledMousePosition;
            Rectangle rect = new Rectangle(Position.ToPoint(), new Point(Width, Height));
            if (rect.Contains(mousePos))
            {
                bool mp = Input.leftMouseButtonPressed || Input.leftMouseButtonDown; // Is the mouse LK presseds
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


                    if (btnHeld.Value == TriState.TSValue.False && Input.leftMouseButtonDown && timeBtnHeld> HOLDING_TIME_CONSTANT)
                        btnHeld.Value = TriState.TSValue.True;

                    if (btnHeld.Value == TriState.TSValue.None && Input.leftMouseButtonPressed)
                    {
                        Base.StartCoroutine(CheckTimePressed());
                        btnHeld.Value = TriState.TSValue.False;
                    }
                }

                if (Input.leftMouseButtonReleased)
                {
                    if (IsClickable)
                    {
                        if (btnHeld == false)
                            OnMouseClicked?.Invoke();
                        else if (btnHeld == true)
                            OnMouseHeld?.Invoke();
                    }

                    btnHeld.Value = TriState.TSValue.None;
                    timeBtnHeld = 0f;
                }

            }
            else
            {
                // Mouse is outside the button bounds
                timeBtnHeld = 0f;
                if (btnHeld.Value != TriState.TSValue.None)
                    btnHeld.Value = TriState.TSValue.None;
                if (onNormalSprite != null)
                    onNormalSprite.Visible = Visible;
                else
                    defaultSprite.Visible = Visible;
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

        protected override void SetRendererForChildren(GUILayerRenderer rend)
        {
            base.SetRendererForChildren(rend);
            
            ButtonText.Depth = Depth - 5;          
            rend.Add(ButtonText);
            
        }

        internal override void RemoveChildrenFromRenderer(GUILayerRenderer rend)
        {
            
            rend.Remove(ButtonText);
            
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

                if (timeBtnHeld > HOLDING_TIME_CONSTANT && IsClickable)
                    OnMouseHolding?.Invoke(timeBtnHeld);

                yield return null;

                if (Input.leftMouseButtonReleased || timeBtnHeld == 0)
                    break;
            }

        }
        
        #endregion

        #region Functions

        /// <summary>
        /// Sets the renderer of the button (used to display text. If no text is used, renderer is not needed).
        /// </summary>
        public void SetUIRenderer(GUILayerRenderer renderer)
        {
            if (this.renderer != null)
                return;
            this.renderer = renderer;
            this.renderer.Add(ButtonText);
        }
        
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
        public void SetText(UILabelOLD label)
        {
            if (ButtonText != null)
            {
                if (Scene != null)
                    Scene.Remove(ButtonText);
                ButtonText = null;
            }
            ButtonText = label;
            //ButtonText.Depth = Depth - 2;
            Scene.Add(ButtonText);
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
        public void SetSpriteOnNormal(Sprite sprite)
        {
            if (onNormalSprite != null)
            {
                Remove(onNormalSprite);
                onNormalSprite = null;
            }
            onNormalSprite = sprite;
            if (sprite != null)
                Add(onNormalSprite);
            _dirtySprites = true;
        }

        /// <summary>
        /// Sets the sprite for when mouse is over button. If null is passed the previous sprite is removed.
        /// </summary>
        /// <param name="sprite">The new sprite to be set</param>
        public void SetSpriteMouseOver(Sprite sprite)
        {
            if (onMouseOverSprite != null)
            {
                Remove(onMouseOverSprite);
                onMouseOverSprite = null;
            }
            onMouseOverSprite = sprite;
            if (sprite != null)
                Add(onMouseOverSprite);
            _dirtySprites = true;
        }

        /// <summary>
        /// Sets the sprite for when button is clicked. If null is passed the previous sprite is removed.
        /// </summary>
        /// <param name="sprite">The new sprite to be set</param>
        public void SetSpriteMouseClick(Sprite sprite)
        {
            if (onMouseClickSprite != null)
            {
                Remove(onMouseClickSprite);
                onMouseClickSprite = null;
            }
            onMouseClickSprite = sprite;
            if (sprite != null)
                Add(onMouseClickSprite);
            _dirtySprites = true;
        }

        #endregion

    }
    */
}
