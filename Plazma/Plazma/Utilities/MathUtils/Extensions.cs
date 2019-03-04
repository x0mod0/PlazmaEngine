using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public static class Extensions
    {

        #region Rectangle extensions

        public static bool IsInsideRectangle(this Rectangle r, Vector2 point)
        {
            return (r.X <= point.X && (r.X + r.Width) >= point.X) && (r.Y <= point.Y && (r.Y + r.Height) >= point.Y);
        }

        public static bool IsInsideRectangle(this Rectangle r, Point p)
        {
            return IsInsideRectangle(r, new Vector2(p.X, p.Y));
        }

        public static bool IsInsideRectangle(this Rectangle r, Rectangle rect)
        {
            bool has = false;

            // First look if we can find a point of intersection along the X axis
            for (int i = 0; i < rect.Width; i++)
            {
                int nx = rect.X + i;
                if (r.X <= nx && nx <= (r.X + r.Width))
                {
                    has = true;
                    break;
                }
            }

            // If after first loop we didn't find a point, that means there are no points to look further
            if (!has)
                return false;

            // If we found at least one, we need to check if we can find another but along Y axis
            has = false;
            for (int i = 0; i < rect.Height; i++)
            {
                int ny = rect.Y + i;
                if (r.Y <= ny && ny <= (r.Y + r.Height))
                {
                        has = true;
                    break;
                }
            }

            return has;
        }

        #endregion

        #region Vector2 extensions

        public static float DistanceTo(this Vector2 v, Vector2 vec)
        {
            return (float)Math.Sqrt((v.X - vec.X) * (v.X - vec.X) + (v.Y - vec.Y) * (v.Y - vec.Y));
        }

        #endregion


    }
}
