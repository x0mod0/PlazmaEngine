using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    public class Actor : Entity
    {

        #region Fields

        #region Calculations
        
        protected float xRemainder = 0;
        protected float yRemainder = 0;

        #endregion

        // Properties
        Vector2 Velocity = Vector2.Zero;

        // References
        Level Level;

        #endregion

        #region Behaviour

        public Actor() : base()
        {
        }
        public Actor(Vector2 position) : base(position)
        {
        }
        public override void Awake(Scene scene)
        {
            base.Awake(scene);
            Level = scene as Level;
        }

        #endregion

        #region Movement Functions
        
        /// <summary>
        /// Moves Actor by specified amount along X axis. Stops if an entity with solid tag was hit.
        /// </summary>
        public void MoveX(float amount, Action onCollide)
        {
            if (Level == null)
                return;

            xRemainder += amount;
            int move = (int)Math.Round(amount);
            if (move != 0)
            {
                xRemainder -= move;
                int sign = Math.Sign(move);

                while (move != 0)
                {
                    if (!CheckCollision.CollideCheck(GAccess.SolidTag, Position + new Vector2(sign, 0)))
                    {
                        // No solid in our way
                        Position.X += sign;
                        move -= sign;
                    }
                    else
                    {
                        onCollide?.Invoke();
                        break;
                    }
                }
            }
        }
        /// <summary>
        /// Moves Actor by specified amount along Y axis. Stops if an entity with solid tag was hit.
        /// </summary>
        public void MoveY(float amount, Action onCollide)
        {
            if (Level == null)
                return;

            yRemainder += amount;
            int move = (int)Math.Round(amount);
            if (move != 0)
            {
                yRemainder -= move;
                int sign = Math.Sign(move);

                while (move != 0)
                {
                    if (!CheckCollision.CollideCheck(GAccess.SolidTag, Position + new Vector2(0, sign)) )
                    {
                        // No solid in our way
                        Position.Y += sign;
                        move -= sign;
                    }
                    else
                    {
                        onCollide?.Invoke();
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Moves towards the speified X position with a given speed. Stops if an entity with solid tag was hit.
        /// </summary>
        public void MoveToX(float xdest, float speed, Action onCollide)
        {
            float dist = xdest - X;
            float amnt = Math.Min(Math.Abs(speed), Math.Abs(dist));
            if (amnt > 0)
                MoveX(amnt * Math.Sign(dist), onCollide);
        }
        /// <summary>
        /// Moves towards the speified Y position with a given speed. Stops if an entity with solid tag was hit.
        /// </summary>
        public void MoveToY(float ydest, float speed, Action onCollide)
        {
            float dist = ydest - Y;
            float amnt = Math.Min(Math.Abs(speed), Math.Abs(dist));
            if (amnt > 0)
                MoveY(amnt * Math.Sign(dist), onCollide);
        }

        /// <summary>
        /// Moves Actor by specified amount along X axis ignoring any solids.
        /// </summary>
        public void MoveXExact(float amount)
        {
            xRemainder += amount;
            int move = (int)Math.Round(amount);
            if (move != 0)
            {
                xRemainder -= move;
                X += move;
            }
        }
        /// <summary>
        /// Moves Actor by specified amount along Y axis ignoring any solids.
        /// </summary>
        public void MoveYExact(float amount)
        {
            yRemainder += amount;
            int move = (int)Math.Round(amount);
            if (move != 0)
            {
                yRemainder -= move;
                Y += move;
            }
        }

        #region Virtual

        public virtual bool IsRiding(Solid solid)
        {
            return CheckCollision.CollideCheck(solid, BottomCenter + new Vector2(0, 1));
        }
        public virtual void Squish()
        {
        }

        #endregion

        #endregion

    }
}
