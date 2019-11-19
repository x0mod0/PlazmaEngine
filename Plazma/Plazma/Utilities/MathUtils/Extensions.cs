using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{

    /// <summary>
    /// General extension class
    /// </summary>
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

        public static Vector2 Round(this Vector2 v)
        {
            Vector2 vek = new Vector2((float)Math.Round(v.X), (float)Math.Round(v.Y));
            return vek;
        }

        public static bool AreSame(this Vector2 v, Vector2 vec)
        {
            bool same = false;

            var v1 = Round(v);// v.Round();
            var v2 = Round(vec);// vec.Round();

            if (v1.X == v2.X && v1.Y == v2.Y)
                same = true;

            return same;
        }

        #endregion

        #region Byte extension

        public static bool IsBitSet(this byte b, int pos)
        {
            if (pos < 0 || pos > 7)
                throw new ArgumentOutOfRangeException("pos", "Index must be in the range of 0-7.");

            return (b & (1 << pos)) != 0;
        }

        public static byte ToggleBit(this byte b, int pos)
        {
            if (pos < 0 || pos > 7)
                throw new ArgumentOutOfRangeException("pos", "Index must be in the range of 0-7.");

            return (byte)(b ^ (1 << pos));
        }

        public static byte SetBit(this byte b, int pos)
        {
            if (pos < 0 || pos > 7)
                throw new ArgumentOutOfRangeException("pos", "Index must be in the range of 0-7.");

            return (byte)(b | (1 << pos));
        }

        public static byte UnsetBit(this byte b, int pos)
        {
            if (pos < 0 || pos > 7)
                throw new ArgumentOutOfRangeException("pos", "Index must be in the range of 0-7.");

            return (byte)(b & ~(1 << pos));
        }

        public static string ToBinaryString(this byte b)
        {
            return Convert.ToString(b, 2).PadLeft(8, '0');
        }

        #endregion

        #region Other extensions

        /// <summary>
        /// Returns a Texture2D as a new object. 
        /// Note: This new object should be disposed when not used anymore,
        /// to prevent memory leaks.
        /// </summary>
        public static Texture2D Clone(this Texture2D texture)
        {
            var pxls = new byte[texture.Width * texture.Height * 4];
            texture.GetData(pxls);
            var nt = new Texture2D(Draw.SpriteBatch.GraphicsDevice, texture.Width, texture.Height);
            nt.SetData(pxls);
            return nt;
        }

        public static Texture2D CloneSubtexture(this Texture2D texture, Rectangle region)
        {
            var origPxls = new byte[texture.Width * texture.Height * 4];
            texture.GetData(origPxls);
            var nt = new Texture2D(Draw.SpriteBatch.GraphicsDevice, region.Width, region.Height);
            var pxls = new byte[region.Width * region.Height * 4];
            texture.GetData(0, region, pxls, 0, pxls.Length);
            nt.SetData(pxls);
            return nt;
        }

        #endregion

    }

    /// <summary>
    /// Color extension class
    /// </summary>
    public static class ColorExt
    {
        private const string HEX = "0123456789ABCDEF";


        static public byte hexToByte(char c)
        {
            return (byte)HEX.IndexOf(char.ToUpper(c));
        }


        static public Color invert(this Color color)
        {
            return new Color(255 - color.R, 255 - color.G, 255 - color.B, color.A);
        }


        static public Color hexToColor(string hex)
        {
            float r = (hexToByte(hex[0]) * 16 + hexToByte(hex[1])) / 255.0f;
            float g = (hexToByte(hex[2]) * 16 + hexToByte(hex[3])) / 255.0f;
            float b = (hexToByte(hex[4]) * 16 + hexToByte(hex[5])) / 255.0f;

            return new Color(r, g, b);
        }


        public static Color hexToColor(int hex)
        {
            var r = (byte)(hex >> 16);
            var g = (byte)(hex >> 8);
            var b = (byte)(hex >> 0);

            return new Color(r, g, b);
        }


        static public Color grayscale(this Color color)
        {
            return new Color((int)(color.R * 0.3 + color.G * 0.59 + color.B * 0.11),
                (int)(color.R * 0.3 + color.G * 0.59 + color.B * 0.11),
                (int)(color.R * 0.3 + color.G * 0.59 + color.B * 0.11),
                color.A);
        }


        public static Color add(this Color color, Color second)
        {
            return new Color(color.R + second.R, color.G + second.G, color.B + second.B, color.A + second.A);
        }


        /// <summary>
        /// first - second
        /// </summary>
        /// <param name="first">First.</param>
        /// <param name="second">Second.</param>
        public static Color subtract(this Color color, Color second)
        {
            return new Color(color.R - second.R, color.G - second.G, color.B - second.B, color.A - second.A);
        }


        public static Color multiply(this Color self, Color second)
        {
            return new Color
            {
                R = (byte)(self.R * second.R / 255),
                G = (byte)(self.G * second.G / 255),
                B = (byte)(self.B * second.B / 255),
                A = (byte)(self.A * second.A / 255)
            };
        }


        /// <summary>
        /// linearly interpolates Color from - to
        /// </summary>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <param name="t">T.</param>
        public static Color lerp(Color from, Color to, float t)
        {
            var t255 = (int)(t * 255);
            return new Color(from.R + (to.R - from.R) * t255 / 255, from.G + (to.G - from.G) * t255 / 255, from.B + (to.B - from.B) * t255 / 255, from.A + (to.A - from.A) * t255 / 255);
        }


        /// <summary>
        /// linearly interpolates Color from - to
        /// </summary>
        /// <param name="from">From.</param>
        /// <param name="to">To.</param>
        /// <param name="t">T.</param>
        public static void lerp(ref Color from, ref Color to, out Color result, float t)
        {
            result = new Color();
            var t255 = (int)(t * 255);
            result.R = (byte)(from.R + (to.R - from.R) * t255 / 255);
            result.G = (byte)(from.G + (to.G - from.G) * t255 / 255);
            result.B = (byte)(from.B + (to.B - from.B) * t255 / 255);
            result.A = (byte)(from.A + (to.A - from.A) * t255 / 255);
        }

    }

}
