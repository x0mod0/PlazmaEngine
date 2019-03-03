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

        #endregion

        public DefaultPlazmaSprite(int width=16,int height=16):base(null)
        {
            Width = width;
            Height = height;
            Color = Color.White;
            Texture = new MTexture(Width,Height,Color);
            Origin = new Vector2(-width, -height) / 2;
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

        #endregion

    }
}
