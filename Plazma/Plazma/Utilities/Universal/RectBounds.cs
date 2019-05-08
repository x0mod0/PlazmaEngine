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

        public RectBounds(int x1, int y1, int x2, int y2) : this(new Rectangle(x1, y1, x2 - x1, y2 - y1))
        {
        }

        public RectBounds(float x1, float y1, float x2, float y2) : this(new Rectangle((int)x1, (int)y1, (int)(x2 - x1), (int)(y2 - y1)))
        {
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

        #region Checks

        /// <summary>
        /// Checks if a rectangle bounds is inside another bounds
        /// </summary>
        /// <param name="bounds">The RectBounds to be checked</param>
        /// <param name="includeBorders">Should the borders be included in the check</param>
        /// <returns>Whether the bounds is inside the current bounds</returns>
        public bool Contains(RectBounds bounds, bool includeBorders=true)
        {
            bool has = false;
            Vector2 pos = Vector2.Zero;
            for (int i = bounds.Left; i <= bounds.Right && !has; i++)
            {
                if (includeBorders && (i == bounds.Left || i == bounds.Right))
                    continue;
                pos.X = i;
                for (int j = bounds.Up; j <= bounds.Down && !has; j++)
                {
                    if (includeBorders && (j== bounds.Up || j== bounds.Down))
                        continue;
                    pos.Y = j;
                    if (Contains(pos, includeBorders))
                        has = true;
                }
            }

            return has;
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

        /// <summary>
        /// Checks whether the point is above the bounds but not inside.
        /// </summary>
        public bool IsAboveBounds(Vector2 point)
        {
            if (y > point.Y)
                return true;

            return false;
        }

        /// <summary>
        /// Checks whether the point is below the bounds but not inside.
        /// </summary>
        public bool IsBelowBounds(Vector2 point)
        {
            if (y2 < point.Y)
                return true;

            return false;
        }

        /// <summary>
        /// Checks whether the point is left of the bounds but not inside.
        /// </summary>
        public bool IsLeftOfBounds(Vector2 point)
        {
            if (x > point.X)
                return true;

            return false;
        }

        /// <summary>
        /// Checks whether the point is right of the bounds but not inside.
        /// </summary>
        public bool IsRightOfBounds(Vector2 point)
        {
            if (x2 < point.X)
                return true;

            return false;
        }

        /// <summary>
        /// Returns a 2D vector that tells whether the point is on/inside the bounds on an axis (the component has a value of 0).
        /// If the component has a value of -1, it means the point is above or left, depending on the axis. If the value is 1,
        /// depending on the axis, it means that the point is right or below the bounds.
        /// </summary>
        /// <param name="point">The point to be checked</param>
        /// <returns>The check vector containing 0, -1 or 1 values.</returns>
        public Vector2 GetCheckVector(Vector2 point)
        {
            Vector2 check = Vector2.Zero;

            if (IsLeftOfBounds(point))
                check.X = -1;
            else if (IsRightOfBounds(point))
                check.X = 1;

            if (IsAboveBounds(point))
                check.Y = -1;
            else if (IsBelowBounds(point))
                check.Y = 1;

            return check;
        }

        #endregion

    }
}
