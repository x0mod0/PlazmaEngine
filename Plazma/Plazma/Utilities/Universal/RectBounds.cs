using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class RectBounds
    {

        int x, y, x2, y2;

        #region Constructors and setters

        public RectBounds()
        {
            x = y = x2 = y2 = 0;
        }

        public RectBounds(Rectangle rect)
        {
            SetBounds(rect);
        }

        public void SetBounds(Rectangle rect)
        {
            x = rect.X;
            y = rect.Y;
            x2 = rect.X + rect.Width;
            y2 = rect.Y + rect.Height;
        }

        #endregion

        #region Getters

        public int Left { get { return x; } private set { x = value; } }
        public int Right { get { return x2; } private set { x2 = value; } }
        public int Up { get { return y; } private set { y = value; } }
        public int Down { get { return y2; } private set { y2 = value; } }

        public int Width { get { return x2 - x; } }
        public int Height { get { return y2 - y; } }

        public Vector2 TopLeft
        {
            get { return new Vector2(x, y); }
        }
        public Vector2 TopRight
        {
            get { return new Vector2(x2, y); }
        }
        public Vector2 BottomLeft
        {
            get { return new Vector2(x, y2); }
        }
        public Vector2 BottomRight
        {
            get { return new Vector2(x2, y2); }
        }

        public Rectangle BoundsRaw
        {
            get { return new Rectangle(Left, Up, Right, Down); }
        }

        #endregion

        #region Functions

        /// <summary>
        /// Returns a new bound that encapsulates all the bounds
        /// </summary>
        /// <param name="rects">The bounds to be encapsulated</param>
        /// <returns>A new bound with maximum dimensions in all directions</returns>
        public RectBounds Expand(params RectBounds[] rects)
        {
            RectBounds rb = this.Clone();
            foreach (RectBounds rc in rects)
            {
                if (rb.Left > rc.Left)
                    rb.Left = rc.Left;
                if (rb.Right < rc.Right)
                    rb.Right = rc.Right;
                if (rb.Up > rc.Up)
                    rb.Up = rc.Up;
                if (rb.Down < rc.Down)
                    rb.Down = rc.Down;
            }

            return rb;
        }

        /// <summary>
        /// Returns a bound that encapsulates all the bounds
        /// </summary>
        /// <param name="rects">The bounds to be encapsulated</param>
        /// <returns></returns>
        public RectBounds Expand(params Rectangle[] rects)
        {
            RectBounds[] bnds = new RectBounds[rects.Length];
            for (int i = 0; i < rects.Length; i++)
                bnds[i] = new RectBounds(rects[i]);
            return Expand(bnds);
        }

        /// <summary>
        /// Checks if a point is inside the bound
        /// </summary>
        /// <param name="point">The point represented as a Vector2 value</param>
        /// <param name="includeBorders">Should the borders be included in the check</param>
        /// <returns>Whether the point is inside the bounds or not</returns>
        public bool Contains(Vector2 point, bool includeBorders = true)
        {
            if (includeBorders && point.X >= Left && point.X <= Right && point.Y >= Up && point.Y <= Down)
                return true;
            if (!includeBorders && point.X > Left && point.X < Right && point.Y > Up && point.Y < Down)
                return true;
            return false;
        }

        public Rectangle ToRectangle()
        {
            return new Rectangle(Left, Up, Width, Height);
        }

        public RectBounds Clone()
        {
            RectBounds tmp = new RectBounds();
            tmp.SetBounds(this.ToRectangle());
            return tmp;
        }

        #endregion

    }
}
