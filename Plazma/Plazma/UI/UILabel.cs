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
    [UndisablableEntity]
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

        public UILabel(int x, int y, string text=""): this(new Vector2(x, y), text)
        {
        }

        public UILabel(Vector2 position, string text=""): base(position)
        {
            _degAngle = 0;
            _text = text;
            _scale = Vector2.One;
            _offset = Vector2.Zero;
            col = Color.White;
            fnt = Draw.DefaultFont;
            halig = Plazma.Text.HorizontalAlign.Center;
            valig = Plazma.Text.VerticalAlign.Center;
            textRef = new Text(Font, _text, Position, Color, HAlign, VAlign);
        }

        public override void Awake(Scene scene)
        {
            base.Awake(scene);
            Add(textRef);
        }

        #endregion

        #region Properties

        public SpriteFont Font { get { return fnt; } set { fnt = value; textRef.Font = fnt; } }
        public string Text { get { return _text; } set { _text = value; textRef.DrawText = _text; } }
        public Color Color { get { return col; } set { col = value; textRef.Color = col; } }
        public Plazma.Text.HorizontalAlign HAlign { get { return halig; } set { halig = value; textRef.HorizontalOrigin = halig; } }
        public Plazma.Text.VerticalAlign VAlign { get { return valig; } set { valig = value; textRef.VerticalOrigin = valig; } }
        public Vector2 Scale { get { return _scale; } set { _scale = value; textRef.Scale = _scale; } }
        public Vector2 Offset { get { return _offset; } set { _offset = value; textRef.Origin = _offset; } }
        public int Angle { get { return _degAngle; } set { _degAngle = value; textRef.Rotation = Calc.DegToRad * _degAngle; } }

        #endregion

    }
}
