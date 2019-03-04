using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Plazma
{
    public class DefaultPlazmaSprite : Image
    {

        #region Fields

        Color Color;
        int Width;
        int Height;
        int originX;
        int originY;

        #endregion

        public DefaultPlazmaSprite(int width = 16, int height = 16, int originX = 0, int originY = 0):base(null)
        {
            Width = width;
            Height = height;
            Color = Color.White;
            Texture = new MTexture(Width,Height,Color);
            if (originX == originY && originX == 0)
                CenterOrigin();
            else
                SetOrigin(originX, originY);
        }

        #region Functions
        
        public void SetColor(Color color)
        {
            if (color == Color)
                return;
            Color = color;
            Texture = null;
            Texture = new MTexture(Width, Height, Color);
        }

        public void SetSize(int width, int height)
        {
            if (width == Width && height == Height)
                return;
            Width = width;
            Height = height;
            Texture = null;
            Texture = new MTexture(Width, Height, Color);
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
