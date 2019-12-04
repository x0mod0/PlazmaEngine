using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.UI
{
    
    public class UILabel : UIElement
    {

        #region Fields

        int _degAngle;
        string _text;
        Vector2 _scale, _offset;
        Plazma.Text textRef;
        Color col;
        SpriteFont fnt;
        Plazma.Text.HorizontalAlign halig;
        Plazma.Text.VerticalAlign valig;

        #endregion

        #region Constructors

        public UILabel(int x, int y, string text = "",float scale=1f) : this(new Vector2(x, y), text,scale)
        {
        }
        public UILabel(Vector2 position, string text = "", float scale=1f) : base(position)
        {
            _degAngle = 0;
            _text = text;
            _scale = new Vector2(scale);
            _offset = Vector2.Zero;
            col = Color.White;
            fnt = Draw.DefaultFont;
            halig = Plazma.Text.HorizontalAlign.Center;
            valig = Plazma.Text.VerticalAlign.Center;
            textRef = new Text(Font, _text, position, Color, HAlign, VAlign);
            textRef.Scale = _scale;
        }

        #endregion

        #region Properties

        public SpriteFont Font { get { return fnt; } set { fnt = value; textRef.Font = fnt; } }
        public string Text { get { return _text; } set { _text = value; textRef.DrawText = _text; } }
        public Color Color { get { return col; } set { col = value; textRef.Color = col; } }
        public Plazma.Text.HorizontalAlign HAlign { get { return halig; } set { halig = value; textRef.HorizontalOrigin = halig; } }
        public Plazma.Text.VerticalAlign VAlign { get { return valig; } set { valig = value; textRef.VerticalOrigin = valig; } }
        public Vector2 Scale { get { return _scale; } set { _scale = value; textRef.Scale = _scale; } }
        public Vector2 Offset { get { return _offset; } set { _offset = value; textRef.Offset = _offset; } }
        public int Angle { get { return _degAngle; } set { _degAngle = value; textRef.Rotation = Calc.DegToRad * _degAngle; } }

        public int TextWidth { get { return getTextWidth(); } }
        public int TextHeight { get { return getTextHeight(); } }

        #endregion

        #region Overriden

        public override void Awake(Scene scene)
        {
            base.Awake(scene);
            textRef.Position = Position;
            textRef.DrawText = Text;
            Add(textRef);
        }

        public override void DebugRender(Camera camera)
        {
            base.DebugRender(camera);

            if (!Base.Instance.IsUIDebugOn)
                return;
            Draw.HollowRect(Position +_offset - textRef.Origin*Scale , TextWidth, TextHeight, Color.IndianRed);
        }

        public override void Render()
        {
            base.Render();
        }

        #endregion

        #region Private Functions

        int getTextWidth()
        {
            int wid = (int)((textRef.Width) * textRef.Scale.X);
            return wid;
        }

        int getTextHeight()
        {
            int hei = (int)(textRef.Height * textRef.Scale.Y);

            return hei;
        }

        internal void UpdateText()
        {
            textRef.Position = this.Position;
        }

        #endregion

    }
}
