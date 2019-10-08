using Microsoft.Xna.Framework;
using Plazma.UI;

namespace Plazma
{
    public class DebugUIImage : UIImage
    {

        #region Fields

        new Color Color;
        new int Width;
        new int Height;
        int originX;
        int originY;

        #endregion

        #region Constructors

        public DebugUIImage() : this(16, 16, 0, 0)
        {
        }

        public DebugUIImage(int width, int height, bool shouldCenterOrigin) : this(width, height, 0, 0)
        {
            if (shouldCenterOrigin)
                CenterOrigin();
        }

        public DebugUIImage(int width, int height, Color color) : this(width, height, false)
        {
            this.SetColor(color);
        }

        public DebugUIImage(int width = 16, int height = 16, int originX = 0, int originY = 0) : base(0,0, Draw.Pixel.Texture)
        {
            Position = Vector2.Zero;
            Width = width;
            Height = height;
            Color = Color.White;
            SetTexture(new PTexture(Width, Height, Color));
            SetOrigin(originX, originY);
        }

        #endregion

        #region Functions

        public void SetColor(Color color)
        {
            if (color == Color)
                return;
            Color = color;
            SetTexture(null as PTexture);
            SetTexture(new PTexture(Width, Height, Color));
        }

        public void SetSize(int width, int height)
        {
            if (width == Width && height == Height)
                return;
            Width = width;
            Height = height;
            SetTexture(null as PTexture);
            SetTexture(new PTexture(Width, Height, Color));
            Origin = new Vector2(width, height) / 2;
        }

        public void SetOrigin(Vector2 origin)
        {
            originX = (int)origin.X;
            originY = (int)origin.Y;
            Origin = origin;
        }

        public void SetOrigin(int xorigin, int yorigin)
        {
            SetOrigin(new Vector2(xorigin, yorigin));
        }

        public void CenterOrigin()
        {
            Origin = new Vector2(-Width, -Height) / 2;
        }

        public Vector2 GetOrigin()
        {
            return Origin;
        }

        public Vector2 GetSize()
        {
            return new Vector2(Width, Height);
        }

        #endregion

    }
    
}
