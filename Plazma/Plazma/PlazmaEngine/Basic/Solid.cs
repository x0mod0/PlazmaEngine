using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Plazma
{
    [UndisablableEntity]
    [UntrackFromInheritance]
    public class Solid : Entity
    {
        #region Fields

        // Values
        protected float xRemainder = 0;
        protected float yRemainder = 0;

        // References
        Level Level;
        public Action OnCollide;

        #endregion

        #region Behaviours

        public Solid():this(Vector2.Zero)
        {
        }

        public Solid(Vector2 position) : base(position)
        {
            Level = null;
            AddTag(GAccess.SolidTag);
        }

        public override void Awake(Scene scene)
        {
            base.Awake(scene);
            Level = Scene as Level;
        }

        #endregion

        #region Functions

        public void Move(float x, float y)
        {
            if (Level == null)
                return;

            xRemainder += x;
            yRemainder += y;
            int moveX = (int)Math.Round(x);
            int moveY = (int)Math.Round(y);

            if (moveX != 0 || moveY != 0)
            {
                List<Actor> LevelActors = Level.GetAllActors();
                List<Actor> AllActorsRiding = new List<Actor>();
                foreach (Actor a in LevelActors)
                    if (a.IsRiding(this))
                        AllActorsRiding.Add(a);

                // Make sure that Actors dont get stuck inside this
                bool lastCollideState = Collidable;
                Collidable = false;

                if (moveX != 0)
                {
                    xRemainder -= moveX;
                    Position.X += moveX;

                    foreach (Actor actor in LevelActors)
                    {

                        if ((!Has<JumpThrough>() && CheckCollision.CollideCheck(actor)) ||
                            (Has<JumpThrough>() && CheckCollision.CollideCheckOutside(actor, Position + new Vector2(Math.Sign(moveX), 0))))
                        { // Squish the actor
                            if (moveX > 0)
                                actor.MoveX(this.Right - actor.Left, actor.Squish);
                            else
                                actor.MoveX(this.Left - actor.Right, actor.Squish);
                        }
                        else if (AllActorsRiding.Contains(actor))
                            actor.MoveX(moveX, null);
                    }

                }

                if (moveY != 0)
                {
                    yRemainder -= moveY;
                    Position.Y += moveY;

                    foreach (Actor actor in LevelActors)
                    {
                        //if (CheckCollision.CollideCheck(actor))
                        if ((!Has<JumpThrough>() && CheckCollision.CollideCheck(actor)) ||
                            (Has<JumpThrough>() && CheckCollision.CollideCheckOutside(actor, Position + new Vector2(0, Math.Sign(moveY)))))
                        { // Squish the actor
                            if (moveY > 0)
                                actor.MoveY(this.Bottom - actor.Top, actor.Squish);
                            else
                                actor.MoveY(this.Top - actor.Bottom, actor.Squish);
                        }
                        else if (AllActorsRiding.Contains(actor))
                            actor.MoveY(moveY, null);
                    }
                }

                // Re-enable collision for this solid
                Collidable = lastCollideState;
            }
        }

        #endregion

    }
}
