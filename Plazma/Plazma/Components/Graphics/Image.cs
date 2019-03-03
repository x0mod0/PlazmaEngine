using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Image : RenderableComponent
    {
        public MTexture Texture;

        public Image(MTexture texture)
            : base(false)
        {
            Texture = texture;
        }

        internal Image(MTexture texture, bool active)
            : base(active)
        {
            Texture = texture;
        }

        public override void Render()
        {
            if (Texture != null)
                Texture.Draw(RenderPosition, Origin, Color, Scale, Rotation, Effects);
        }
        

        #region Dimensions

        public virtual float Width
        {
            get { return Texture.Width; }
        }

        public virtual float Height
        {
            get { return Texture.Height; }
        }

        #endregion

        #region Setting origin

        public Image SetOrigin(float x, float y)
        {
            Origin.X = x;
            Origin.Y = y;
            return this;
        }

        public Image CenterOrigin()
        {
            Origin.X = Width / 2f;
            Origin.Y = Height / 2f;
            return this;
        }

        public Image JustifyOrigin(Vector2 at)
        {
            Origin.X = Width * at.X;
            Origin.Y = Height * at.Y;
            return this;
        }

        public Image JustifyOrigin(float x, float y)
        {
            Origin.X = Width * x;
            Origin.Y = Height * y;
            return this;
        }

        #endregion

    }
}
