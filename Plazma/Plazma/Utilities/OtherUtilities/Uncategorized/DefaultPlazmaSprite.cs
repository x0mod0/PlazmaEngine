using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Plazma
{
    public class DefaultPlazmaSprite : Sprite
    {

        #region Fields

        new Color Color;
        new int Width;
        new int Height;
        int originX;
        int originY;

        #endregion

        #region Constructors

        public DefaultPlazmaSprite() : this(16, 16, 0, 0)
        {
        }

        public DefaultPlazmaSprite(int width, int height, bool shouldCenterOrigin) : this(width, height, 0, 0)
        {
            if (shouldCenterOrigin)
                CenterOrigin();
        }

        public DefaultPlazmaSprite(int width, int height, Color color): this(width,height,false)
        {
            this.SetColor(color);
        }

        public DefaultPlazmaSprite(int width = 16, int height = 16, int originX = 0, int originY = 0):base(null as PTexture)
        {
            Width = width;
            Height = height;
            Color = Color.White;
            Texture = new PTexture(Width,Height,Color);
            SetOrigin(originX, originY);
        }

        #endregion

        #region Functions

        public void SetColor(Color color)
        {
            if (color == Color)
                return;
            Color = color;
            Texture = null;
            Texture = new PTexture(Width, Height, Color);
        }

        public void SetSize(int width, int height)
        {
            if (width == Width && height == Height)
                return;
            Width = width;
            Height = height;
            Texture = null;
            Texture = new PTexture(Width, Height, Color);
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

        public new void CenterOrigin()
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
