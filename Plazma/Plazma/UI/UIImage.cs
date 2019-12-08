using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.UI
{
    public class UIImage : UIElement
    {

        #region Fields

        private Vector2 _position = Vector2.Zero;
        private Vector2 _offset;
        private SpriteEffects _flipping;

        public PTexture Texture { get; private set; }
        public Color Color;
        public Vector2 Origin;
        public Vector2 Scale;
        public float Rotation;

        #region Properties

        public Vector2 Offset { get { return _offset; } set { _offset = value; Texture?.SetOffset(_offset); } }

        public SpriteEffects Flipping
        {
            get { return _flipping; }
            set
            {
                _flipping = value;
            }
        }

        public new Vector2 Position {
            get { return Parent!=null ? Parent.Position + _position : _position; }
            set
            {
                _position = value;
                if (Parent != null)
                    _position += Parent.Position;
            }
        }

        public Vector2 RenderPosition
        {
            get { return Position + Offset; }
        }

        #endregion

        #endregion

        #region Ctors

        public UIImage(int x, int y, Texture2D texture): this(new Vector2(x,y), new PTexture(texture))
        {
        }

        public UIImage(Vector2 position, Texture2D texture): this(position, new PTexture(texture))
        {
        }

        public UIImage(Vector2 position, PTexture texture):base(position)
        {
            Offset = Vector2.Zero;
            SetTexture(texture);
            Color = Color.White;
            Origin = Vector2.Zero;
            Scale = Vector2.One;
            Rotation = 0;
            Flipping = SpriteEffects.None;
        }

        #endregion

        #region Functions

        public void SetTexture(Texture2D texture)
        {
            SetTexture(new PTexture(texture));
        }

        public void SetTexture(PTexture texture)
        {
            Texture = texture;
        }

        #endregion

        #region Overriden

        public override void Render()
        {
            if (Texture != null && Visible)
                Texture.Draw(RenderPosition, Origin, Color, Scale, Rotation, _flipping);
        }

        public override void Removed(Scene scene)
        {
            Texture.Unload();
            base.Removed(scene);
        }

        #endregion

        #region Properties

        public int Width
        {
            get { return (int)(Texture!=null?Texture.Width*Scale.X:0); }
        }

        public int Height {
            get { return (int)(Texture!=null?Texture.Height* Scale.Y:0); }
        }

        #endregion

    }
}
