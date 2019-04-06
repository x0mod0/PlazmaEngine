using Microsoft.Xna.Framework;
using Plazma.Components;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class MovementModifier : Component
    {
        #region Fields
      
        /// <summary>
        /// The direction in which the movement is applied
        /// </summary>
        public Direction Direction { get; protected set; }
        /// <summary>
        /// The strength of the movement modifier.
        /// </summary>
        public float Strength { get; protected set; }
        /// <summary>
        /// The angle of the vector is making with the X-axis when a diagonal direction is chosen.
        /// </summary>
        public float DiagonalAngle { get; protected set; } = 75;

        #endregion

        #region Constructors

        public MovementModifier() : base(false, false)
        {
            Direction = Direction.Right;
            Strength = 0;
        }

        #endregion

        #region Functions

        /// <summary>
        /// Sets the direction of the movement modifier.
        /// </summary>
        public void SetDirection(Direction direction)
        {
            Direction = direction;
        }
        /// <summary>
        /// Sets the intensity of the movement modifier.
        /// </summary>
        public void SetStrength(float strength)
        {
            Strength = strength;
        }
        /// <summary>
        /// Sets the angle for the diagonal direction. Note that the angle should be inside the [0-90] range.
        /// </summary>
        /// <param name="angle">The angle that the direction makes with the X-axis</param>
        public void SetDiagonalAngle(float angle=75f)
        {
            DiagonalAngle = Calc.Clamp(DiagonalAngle, 0, 90);
        }

        public Vector2 GetStrengthVector()
        {
            Vector2 res = Vector2.Zero;
            int dir = (int)Direction;

            float h = 0, v = 0;
            if (dir < 4) 
            {
                // If the modifier is up, down, left or right 
                // Apply the strength to one axis and ignore the other
                switch (Direction)
                {
                    case Direction.Down:
                        v = Strength;
                        break;
                    case Direction.Up:
                        v = -Strength;
                        break;
                    case Direction.Left:
                        h = -Strength;
                        break;
                    case Direction.Right:
                    default:
                        h = Strength;
                        break;
                }
            }
            else
            {
                float ang = DiagonalAngle;
                switch (Direction)
                {
                    case Direction.TopRight:
                        ang *= -1;
                        break;
                    case Direction.TopLeft:
                        ang += 90;
                        break;
                    case Direction.BottomRight:
                        ang *=1;
                        break;
                    case Direction.BottomLeft:
                    default:
                        ang += 90;
                        ang *= -1;
                        break;
                }
                ang *= Calc.DegToRad;
                h = Strength * ((float)Math.Cos(ang));
                v = Strength * ((float)Math.Sin(ang));
            }

            res.X = h;
            res.Y = v;
            return res;
        }

        #endregion

    }
}
