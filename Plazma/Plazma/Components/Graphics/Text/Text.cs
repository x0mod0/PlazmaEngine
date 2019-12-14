using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Text : RenderableComponent
    {
        public enum HorizontalAlign { Left, Center, Right };
        public enum VerticalAlign { Top, Center, Bottom };

        #region Fields

        private SpriteFont font;
        private string text;
        private HorizontalAlign horizontalOrigin;
        private VerticalAlign verticalOrigin;
        private Vector2 size;
        private Vector2 offset = Vector2.Zero;

        #endregion

        public Text(SpriteFont font, string text, Vector2 position, Color color, HorizontalAlign horizontalAlign = HorizontalAlign.Center, VerticalAlign verticalAlign = VerticalAlign.Center)
            : base(false)
        {
            this.font = font;
            this.text = text;
            Position = position;
            Color = color;
            this.horizontalOrigin = horizontalAlign;
            this.verticalOrigin = verticalAlign;
            UpdateSize();
        }

        public Text(SpriteFont font, string text, Vector2 position, HorizontalAlign horizontalAlign = HorizontalAlign.Center, VerticalAlign verticalAlign = VerticalAlign.Center)
            : this(font, text, position, Color.White, horizontalAlign, verticalAlign)
        {

        }

        #region Getters and setters

        

        public SpriteFont Font
        {
            get { return font; }
            set
            {
                font = value;
                UpdateSize();
            }
        }

        public string DrawText
        {
            get { return text; }
            set
            {
                text = value;
                UpdateSize();
            }
        }

        public HorizontalAlign HorizontalOrigin
        {
            get { return horizontalOrigin; }
            set
            {
                horizontalOrigin = value;
                UpdateCentering();
            }
        }

        public VerticalAlign VerticalOrigin
        {
            get { return verticalOrigin; }
            set
            {
                verticalOrigin = value;
                UpdateCentering();
            }
        }

        public float Width
        {
            get { return size.X; }
        }

        public float Height
        {
            get { return size.Y; }
        }

        public Vector2 Offset
        {
            get { return offset; }
            set { offset = value; }
        }

        #endregion

        private void UpdateSize()
        {
            UpdateCentering();
            if (font != null)
                size = font.MeasureString(text);
            else
                size = Vector2.Zero;
        }

        private void UpdateCentering()
        {
            if (horizontalOrigin == HorizontalAlign.Left)
                Origin.X = 0;
            else if (horizontalOrigin == HorizontalAlign.Center)
                Origin.X = size.X / 2;
            else
                Origin.X = size.X;


            if (verticalOrigin == VerticalAlign.Top)
                Origin.Y = 0;
            else if (verticalOrigin == VerticalAlign.Center)
                Origin.Y = size.Y / 2;
            else
                Origin.Y = size.Y;
            
            Origin = Calc.Floor(Origin);
        }

        public override void Render()
        {
            if (font != null)
                Draw.SpriteBatch.DrawString(font, text, Position + offset, Color, Rotation, Origin, Scale, Effects, 0);
        }

        public float GetCharacterWidth(char c)
        {
            foreach (var ch in font.GetGlyphs())
            {
                if (ch.Value.Character == c)
                {
                    return ch.Value.Width;
                }
            }
            return 0f;
        }
    }
}
