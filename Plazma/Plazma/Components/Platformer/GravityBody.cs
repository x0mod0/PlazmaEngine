using Microsoft.Xna.Framework;
using Plazma.Utilities.MathUtils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{

    /// <summary>
    /// When attached to an Entity it enables basic gravity behaviour
    /// </summary>
    [Tracked]
    public class GravityBody : UpdatableComponent, Interfaces.ILateUpdatable
    {

        #region Fields

        #region Classes

        public class CollisionData
        {

            public bool Left { get; set; }
            public bool Right { get; set; }
            public bool Above { get; set; }
            public bool Below { get; set; }

            internal void Reset()
            {
                Left = Right = false;
                Above = Below = false;
            }

            public bool HasCollided()
            {
                return Left || Right || Above || Below;
            }

        }

        #endregion

        #region Calculations

        float timeInThisGravity = 0f; // How much time has the object spent in this gravity direction

        float xRemainder = 0;
        float yRemainder = 0;

        float gravity = 0;
        float jumpVelocity = 0;

        Vector2 userInput = Vector2.Zero;
        bool performJump = false;
        int gravSwitched = 0;

        bool needsGround = true;
        float customJumpVelocity = 0f;
        float? customGravity = null;
        bool onGround = false;
        bool sideTouchingWall = false;
        Vector2? customSpecialVelocity = null;
        
        #endregion

        public bool UpdateSelf { get; set; } = true;
        public bool UpdateVerticalSpeed { get; set; } = true;
        public bool UpdateHorizontalSpeed { get; set; } = true;

        private Vector2 CurrentVelocity = Vector2.Zero;
        public Vector2 PreviousPosition = Vector2.Zero;
        public GravityBodyConfig Config { get; protected set; }
        public CollisionData CollisionInfo { get; internal set; }

        private List<string> collisionTags;

        #endregion

        #region Constructors

        public GravityBody() : this(new GravityBodyConfig())
        {
        }

        public GravityBody(GravityBodyConfig bodyConfig)
        {
            Config = bodyConfig;
            CollisionInfo = new CollisionData();
            CollisionInfo.Reset();
            collisionTags = new List<string>();

            RecalculatePhysics();
        }

        #endregion

        #region Functions

        #region Setting stuff

        #region Adding/Removing collision tags

        public void AddCollisionTag(string tag)
        {
            if (!collisionTags.Contains(tag))
                collisionTags.Add(tag);
        }
        public void AddCollisionTag(BitTag tag)
        {
            if (!collisionTags.Contains(tag.Name))
                collisionTags.Add(tag.Name);
        }
        public void AddCollisionTags(params string[] tags)
        {
            for (int i = 0; i < tags.Length; i++)
                AddCollisionTag(tags[i]);
        }
        public void AddCollisionTags(params BitTag[] tags)
        {
            for (int i = 0; i < tags.Length; i++)
                AddCollisionTag(tags[i]);
        }

        public void RemoveCollisionTag(string tag)
        {
            if (collisionTags.Contains(tag))
                collisionTags.Remove(tag);
        }
        public void RemoveCollisionTag(BitTag tag)
        {
            if (collisionTags.Contains(tag.Name))
                collisionTags.Remove(tag.Name);
        }
        public void RemoveCollisionTags(params string[] tags)
        {
            for (int i = 0; i < tags.Length; i++)
                RemoveCollisionTag(tags[i]);
        }
        public void RemoveCollisionTags(params BitTag[] tags)
        {
            for (int i = 0; i < tags.Length; i++)
                RemoveCollisionTag(tags[i]);
        }

        #endregion

        #endregion

        #region Internal

        #region Secure move

        private void MoveX(float amount)
        {
            if (collisionTags.Count < 1)
                return;

            xRemainder += amount;
            int move = (int)Math.Round(amount);
            if (move != 0)
            {
                xRemainder -= move;
                int sign = Math.Sign(move);
                Entity ent, ent2; // This is so we dont reallocate memory in each iteration

                while (move != 0)
                {
                    bool didCollide = false;
                    // Check against every tag
                    foreach (string tag in collisionTags)
                    {
                        if (Entity.CheckCollision.CollideCheck(BitTag.Get(tag), Entity.Position + new Vector2(sign, 0)))
                        {
                            ent = Entity.CheckCollision.CollideFirst(BitTag.Get(tag), Entity.Position + new Vector2(sign, 0));
                            
                            #region Jump through checking
                            // If we collide with an entity that has a JumpThrough tag
                            if (ent != null && ent.Get<JumpThrough>() != null)
                                continue;
                            #endregion

                            #region One-Wayer checking
                            
                            // If we collide with an entity that has a One-wayer item
                            if (ent != null && ent.Get<OneWayer>() != null)
                            {
                                // Check if we are inside that item
                                ent2 = Entity.CheckCollision.CollideFirst(BitTag.Get(tag), Entity.Position);

                                var ow = ent.Get<OneWayer>();
                                int dir = (int)ow.Direction;
                                if (dir == 1 || dir == 2) // If we are moving through the left or right one-wayer
                                {

                                    if (dir == 2) // dir==2 means that the one-wayer is left blocking
                                        dir = -1; // So we fix the direction to -1 (meaning left)

                                    bool goThrough = true;

                                    // Fix for entity getting stuck in ground when falling from height and entering a solid while inside a one-wayer
                                    // Still, it is possible to get stuck for only one pixel if done very quickly
                                    if (ent2 == null)
                                    {
                                        var pos = Entity.Position;

                                        if (sign == 1)
                                            pos.X = Entity.Right;
                                        else if (sign == -1)
                                            pos.X = Entity.Left;

                                        pos.Y = Entity.Top + 1;
                                        var e = Entity.CheckCollision.CollideFirstByEntityWithComponent<Entity, OneWayer>(pos);
                                        bool c1 = Entity.CheckCollision.CollideCheck(BitTag.Get(tag), pos) && ((e != null) ? !e.Collider.ColliderToRectBounds.Contains(pos) : true);
                                        pos.Y = Entity.Bottom - 1;
                                        e = Entity.CheckCollision.CollideFirstByEntityWithComponent<Entity, OneWayer>(pos);
                                        bool c2 = Entity.CheckCollision.CollideCheck(BitTag.Get(tag), pos) && ((e != null) ? !e.Collider.ColliderToRectBounds.Contains(pos) : true);

                                        if (c1 || c2)
                                            goThrough = false;
                                    }

                                    if (goThrough && (sign == dir || ent2 != null))
                                        continue;
                                }
                                else // We are moving through the up or down one-wayer
                                {
                                    if (ent2 != null) // if we are inside the up or down one-wayer
                                    {
                                        bool hitSolid = false;
                                        
                                        // Dont let the entity enter solids horizontally when inside one-wayer
                                        if ((sign == 1 && Entity.X < ent.Collider.AbsoluteRight) || (sign == -1 && Entity.X > ent.Collider.AbsoluteLeft))
                                        {
                                            var pos = Entity.Position;
                                            if (sign == 1)
                                                pos.X = Entity.Right;
                                            else if (sign == -1)
                                                pos.X = Entity.Left;

                                            pos.Y = Entity.Top;
                                            bool ts = Entity.CheckCollision.CollideCheck(BitTag.Get(tag), pos) && !Entity.CheckCollision.CollideCheckByEntityWithComponent<Entity, OneWayer>(pos);
                                            pos.Y = Entity.Bottom;
                                            bool bs = Entity.CheckCollision.CollideCheck(BitTag.Get(tag), pos) && !Entity.CheckCollision.CollideCheckByEntityWithComponent<Entity, OneWayer>(pos);

                                            if (ts || bs)
                                                hitSolid = true;
                                        }
                                        else
                                            hitSolid = true;

                                        if (!hitSolid)
                                            continue; // move freely until we exit that object
                                    }
                                }
                            }
                            
                            #endregion
                            
                            #region Wall checking
                            didCollide = true;
                            CollisionInfo.Left = sign == -1;
                            CollisionInfo.Right = sign == 1;
                            #endregion

                        }

                        if (didCollide)
                            break;
                    }

                    // If no solid in our way
                    if (!didCollide)
                    {
                        Entity.Position.X += sign;
                        move -= sign;
                        sideTouchingWall = false;
                    }
                    else
                    {
                        sideTouchingWall = true;
                        break;
                    }
                }
            }
        }
        private void MoveY(float amount)
        {
            if (collisionTags.Count < 1)
                return;

            yRemainder += amount;
            int move = (int)Math.Round(amount);
            if (move != 0)
            {
                yRemainder -= move;
                int sign = Math.Sign(move);
                Entity ent, ent2; // This is so we dont reallocate memory each time

                while (move != 0)
                {
                    bool didCollide = false;

                    foreach (string tag in collisionTags)
                    {
                        if (Entity.CheckCollision.CollideCheck(BitTag.Get(tag), Entity.Position + new Vector2(0, sign)))
                        {
                            ent = Entity.CheckCollision.CollideFirst(BitTag.Get(tag), Entity.Position + new Vector2(0, sign));
                            
                            #region Jump through checking
                            // If we collide with an entity that has a JumpThrough tag
                            if (ent != null && ent.Get<JumpThrough>() != null)
                            {
                                if (sign != (int)Config.GravityDirection && timeInThisGravity > 0.5f)
                                    continue; // we can go through, if our directions dont match
                                else  // If we are going in the same direction as the gravity, we may stop
                                {
                                    ent2 = Entity.CheckCollision.CollideFirst(BitTag.Get(tag), Entity.Position);
                                    // If we're inside the jump through object, continue moving
                                    if (ent2 != null && ent2.Get<JumpThrough>() != null) // Unstuck (by checking) if we are inside the jump through object
                                        continue;
                                }
                            }
                            #endregion

                            #region One-wayer checking

                            if (ent!=null && ent.Get<OneWayer>() != null)
                            {
                                // Check if we are inside that object
                                ent2 = Entity.CheckCollision.CollideFirst(BitTag.Get(tag), Entity.Position);
                                var ow = ent.Get<OneWayer>();
                                int dir = (int)ow.Direction;

                                if (dir == 3 || dir == 4) // If we are interacting with a up or down one-wayer
                                {
                                    bool canGoThrough = true;

                                    // If partialy on solid ground and one-wayer, dont fall through
                                    if (ent2 == null)
                                    {
                                        var pos = Entity.Position + new Vector2(0, sign);
                                        pos.X = Entity.Left;
                                        bool ls = Entity.CheckCollision.CollideCheck(BitTag.Get(tag), pos) && !Entity.CheckCollision.CollideCheckByEntityWithComponent<Entity, OneWayer>(pos);
                                        pos.X = Entity.Right;
                                        bool rs = Entity.CheckCollision.CollideCheck(BitTag.Get(tag), pos) && !Entity.CheckCollision.CollideCheckByEntityWithComponent<Entity, OneWayer>(pos);

                                        if (ls || rs)
                                            canGoThrough = false;
                                    }

                                    dir = (dir == 3) ? dir = -1 : dir = 1; // 3 is up, 4 is down
                                    if (canGoThrough && (sign == dir || ent2 != null))
                                        continue;
                                }
                                else // We are interacting with a left or right one-wayer
                                {
                                    bool goThrough = true;

                                    if (ent2 != null)
                                    {
                                        if ((sign == 1 && Entity.Y < ent.Collider.AbsoluteBottom) || (sign == -1 && Entity.Y > ent.Collider.AbsoluteTop))
                                        {
                                            // If we are inside a left or right one-wayer
                                            var pos = Entity.Position;

                                            // Check the left/right side that is inside the block (if we are peeking out a bit)
                                            if (dir == 1) // If right-blocking
                                                pos.X = Entity.Left; // Take the most left position
                                            else if (dir == 2) // if left-blocking
                                                pos.X = Entity.Right; // take the most right position

                                            if (sign == 1)
                                                pos.Y = Entity.Bottom;
                                            else if (sign == -1)
                                                pos.Y = Entity.Top;

                                            bool chk = Entity.CheckCollision.CollideCheck(BitTag.Get(tag), pos) && !Entity.CheckCollision.CollideCheckByEntityWithComponent<Entity, OneWayer>(pos);
                                            // Check position to see if there is a solid, but no one-wayer
                                            if (chk)
                                                goThrough = false;
                                        }
                                        else
                                            goThrough = false;

                                    }
                                    else
                                        goThrough = false;

                                    if (goThrough)
                                        continue; // Move freely until we exit that object
                                }
                            }

                            #endregion

                            #region Floor and ceiling checking

                            didCollide = true;
                            // Depending on the gravity direction, the below and above are different contexts
                            if (Config.GravityDirection == GravityBodyConfig.GravitySide.Down)
                            {
                                CollisionInfo.Below = sign == 1;
                                CollisionInfo.Above = sign == -1;
                            }
                            else if (Config.GravityDirection == GravityBodyConfig.GravitySide.Up)
                            {
                                CollisionInfo.Below = sign == -1;
                                CollisionInfo.Above = sign == 1;
                            }

                            #endregion
                        }

                        if (didCollide)
                            break;
                    }

                    // If no solid in our way
                    if (!didCollide)
                    {
                        Entity.Position.Y += sign;
                        move -= sign;
                        onGround = false;
                    }
                    else
                    {
                        onGround = true;
                        break;
                    }
                }
            }
        }

        #endregion

        #region Other

        public void ResetVelocity()
        {
            CurrentVelocity = Vector2.Zero;
        }

        private void PerformMovement(Vector2 movement)
        {
            CollisionInfo.Reset();

            float vx, vy;
            vx = movement.X;
            vy = movement.Y;

            PreviousPosition = Entity.Position;
            if (UpdateHorizontalSpeed)
                MoveX(vx);
            if (UpdateVerticalSpeed)
                MoveY(vy);

            ResetPassedInputs();
        }

        private Vector2 GetMovementModifierVelocity()
        {
            Vector2 res = Vector2.Zero;

            var mmobj = Entity.CheckCollision.CollideFirstByEntityWithComponent<Entity, MovementModifier>();
            if (mmobj != null)
            {
                var mm = mmobj.Get<MovementModifier>();
                res = mm.GetStrengthVector();
            }
            
            return res;
        }
        
        private void ResetPassedInputs()
        {
            userInput = Vector2.Zero;
            performJump = false;
            gravSwitched = 0;
            customJumpVelocity = 0;
            customGravity = null;
            needsGround = true;
            customSpecialVelocity = null;
        }
    
        #endregion

        #endregion

        #region Input and property manipulations

        public void RecalculatePhysics()
        {
            gravity = (2 * Config.JumpHeight) / Mathf.Pow(Config.TimeToReachApex, 2);
            jumpVelocity = Math.Abs(gravity) * Config.TimeToReachApex;
        }

        /// <summary>
        /// Returns the velocity of the gravity body.
        /// </summary>
        public Vector2 GetCurrentVelocity()
        {
            return CurrentVelocity;
        }

        /// <summary>
        /// Sets the current velocity to the specified value.
        /// </summary>
        public void ForceSetVelocity(Vector2 veloc)
        {
            CurrentVelocity = veloc;
        }
        /// <summary>
        /// Sets the special velocity that influences the calculations of the current velocity
        /// </summary>
        /// <param name="velocity"></param>
        public void ForceSetSpecialVelocity(Vector2 velocity)
        {
            customSpecialVelocity = velocity;
        }
        /// <summary>
        /// Adds amount to the current velocity
        /// </summary>
        /// <param name="amount">The amount to add</param>
        public void AddToVelocity(Vector2 amount)
        {
            if (CurrentVelocity == null)
                CurrentVelocity = new Vector2(0, 0);
            CurrentVelocity += amount;
        }
        /// <summary>
        /// Adds amount to the special velocity
        /// </summary>
        /// <param name="amount">The amount to add</param>
        public void AddToSpecialVelocity(Vector2 amount)
        {
            if (customSpecialVelocity == null)
                customSpecialVelocity = new Vector2(0, 0);
            customSpecialVelocity += amount;
        }

        /// <summary>
        /// Sets the horizontal and vertical directions of the object.
        /// </summary>
        /// <param name="directions">The Vector2 representing the movement directions of each axis.</param>
        public void SetDirections(Vector2 directions)
        {
            userInput = directions;
        }
        /// <summary>
        /// Sets the horizontal and vertical directions of the object.
        /// </summary>
        /// <param name="directions">The Vector2 representing the movement directions of each axis.</param>
        public void SetDirections(int horizontalAxis, int verticalAxis)
        {
            userInput = new Vector2(horizontalAxis, verticalAxis);
        }
        /// <summary>
        /// Perform a jump.
        /// </summary>
        public void Jump(bool groundNeeded = true)
        {
            performJump = true;
            needsGround = groundNeeded;
        }
        public void Jump(float height, bool groundNeeded = true)
        {
            Jump(height, Config.TimeToReachApex, groundNeeded);
        }
        public void Jump(float height, float timeUntilApex, bool groundNeeded = true)
        {
            customGravity = (2 * height) / Mathf.Pow(timeUntilApex, 2);
            customJumpVelocity = Math.Abs((float)customGravity) * timeUntilApex;
            performJump = true;
            needsGround = groundNeeded;
        }
        
        /// <summary>
        /// Switch the gravity of the object
        /// </summary>
        /// <param name="gravityDirection">The direction in which the gravity should be applied (1 is down, -1 is up). If 0 is provided, gravity will switch to opposite.</param>
        public void SwitchGravity(int gravityDirection = 0)
        {
            timeInThisGravity = 0;

            gravSwitched = gravityDirection;
            if (gravSwitched != 0)
                Config.SetGravitySide(gravityDirection == 1 ? GravityBodyConfig.GravitySide.Down : GravityBodyConfig.GravitySide.Up);
            else
                Config.SwitchGravitySide();
        }

        #endregion

        #region Other

        public bool IsOnGround()
        {
            return onGround;
        }

        public bool IsSideTouchingWall()
        {
            return sideTouchingWall;
        }

        #endregion

        #endregion

        #region Overriden

        public override void Added(Entity entity)
        {
            base.Added(entity);
            PreviousPosition = Entity.Position;
        }

        public void LateBeforeUpdate()
        {
        }

        public void LateUpdate()
        {
            if (!Entity.Active || !UpdateSelf)
                return;

            // If we hit the wall above or below, stop the vertical movement
            if (UpdateVerticalSpeed)
            {
                if (CollisionInfo.Above || CollisionInfo.Below)
                    CurrentVelocity.Y = 0;
            }
            int gravityDir = (int)Config.GravityDirection;

            // If we are on the ground, and can do a jump, change the vertical velocity
            if (UpdateVerticalSpeed)
            {
                if (performJump && ((CollisionInfo.Below && needsGround) || !needsGround))
                    CurrentVelocity.Y = -1 * gravityDir * (customJumpVelocity == 0 ? jumpVelocity : customJumpVelocity);
            }
            var specVelocity = GetMovementModifierVelocity();

            // Recalculate the new values
            float finalGravity = customGravity != null ? (float)customGravity : gravity;
            float verticalAffector = Config.VerticalSpeedAmplifier;
            if (CurrentVelocity.Y != 0 && Math.Sign(CurrentVelocity.Y) != gravityDir)
                verticalAffector = Config.VerticalSpeedAgainstAmplifier;
            float smoothFactor = (CollisionInfo.Below) ? Config.AirAccelerationTime : Config.GroundAccelerationTime;
            
            // Calculate the X and Y
            float targetVelocityX = userInput.X * Config.MoveSpeed;
            if (UpdateHorizontalSpeed)
                CurrentVelocity.X = Lerps.lerpDamp(CurrentVelocity.X, targetVelocityX, smoothFactor);
            if (UpdateVerticalSpeed)
            {
                CurrentVelocity.Y += gravityDir * finalGravity * Base.DeltaTime * verticalAffector;
               //CurrentVelocity.Y = Calc.Approach(CurrentVelocity.Y, gravityDir*Config.MaxFallSpeed, finalGravity * Base.DeltaTime * verticalAffector) ;
            }
            // Add special velocity (induced by movement modifiers)
            if (UpdateHorizontalSpeed)
                CurrentVelocity.X += specVelocity.X;
            if (UpdateVerticalSpeed)
                CurrentVelocity.Y += specVelocity.Y;

            // Prepare special velocity (induced by other factors)
            if (customSpecialVelocity != null )
            {
                if (UpdateHorizontalSpeed)
                    CurrentVelocity.X += ((Vector2)customSpecialVelocity).X;
                if (UpdateVerticalSpeed)
                    CurrentVelocity.Y += ((Vector2)customSpecialVelocity).Y;
            }

            if (UpdateVerticalSpeed)
                CurrentVelocity.Y = Math.Sign(CurrentVelocity.Y) * Math.Min(Math.Abs(CurrentVelocity.Y), Math.Abs(Config.MaxFallSpeed));
            
            // Finally, perform the movement of the object
            PerformMovement(CurrentVelocity * Base.DeltaTime);
        }

        public void LateAfterUpdate()
        {
            if (UpdateSelf)
                timeInThisGravity += Base.DeltaTime;
        }

        #endregion

    }

    /// <summary>
    /// Helper class that stores all the data used for gravity calculations
    /// </summary>
    public class GravityBodyConfig
    {

        #region Fields

        #region Enums

        /// <summary>
        /// Defines the direction of vertical attraction of the object
        /// </summary>
        public enum GravitySide { Up = -1, Down = 1 };

        #endregion

        /// <summary>
        /// The Gravity direction the object is falling
        /// </summary>
        public GravitySide GravityDirection { get; protected set; } = GravitySide.Down;

        /// <summary>
        /// How much is the object moving in a direction.
        /// </summary>
        public float MoveSpeed { get; protected set; } = 0;
        /// <summary>
        /// The height of a single jump.
        /// </summary>
        public float JumpHeight { get; protected set; } = 0;
        /// <summary>
        /// Time required to reach the apex of a single jump
        /// </summary>
        public float TimeToReachApex { get; protected set; } = 1f;

        /// <summary>
        /// How much is the object accelerating when falling or rising in air
        /// </summary>
        public float AirAccelerationTime { get; protected set; } = 0.025f;
        /// <summary>
        /// How much is the object accelerating when on ground
        /// </summary>
        public float GroundAccelerationTime { get; protected set; } = 0.125f;

        /// <summary>
        /// How much of the actual gravity is converted into velocity when falling in gravity direction
        /// </summary>
        public float VerticalSpeedAmplifier { get; protected set; } = 1f;
        /// <summary>
        /// How much of the actual gravity is converted into velocity when falling against gravity direction
        /// </summary>
        public float VerticalSpeedAgainstAmplifier { get; protected set; } = 1f;

        /// <summary>
        /// The maximum vertical speed of the object
        /// </summary>
        public float MaxFallSpeed { get; protected set; } = 0;

        #endregion

        #region Setters

        public void SetGravitySide(GravitySide direction)
        {
            GravityDirection = direction;
        }
        public void SwitchGravitySide()
        {
            int gs = (int)GravityDirection;
            gs *= -1;
            GravityDirection = (GravitySide)gs;
        }

        public void SetMoveSpeed(int speed)
        {
            MoveSpeed = speed;
        }
        public void SetMoveSpeed(float speed)
        {
            MoveSpeed = speed;
        }

        public void SetJumpHeight(int height)
        {
            JumpHeight = height;
        }
        public void SetJumpHeight(float height)
        {
            JumpHeight = height;
        }

        public void SetJumpTime(int seconds)
        {
            TimeToReachApex = seconds;
        }
        public void SetJumpTime(float seconds)
        {
            TimeToReachApex = seconds;
        }

        public void SetAirAccelerationTime(float time)
        {
            AirAccelerationTime = time;
        }
        public void SetGroundAccelerationTime(float time)
        {
            GroundAccelerationTime = time;
        }

        public void SetMaxFallSpeed(int speed)
        {
            MaxFallSpeed = speed;
        }
        public void SetMaxFallSpeed(float speed)
        {
            MaxFallSpeed = speed;
        }

        public void SetVerticalSpeedAmplification(int amount)
        {
            VerticalSpeedAmplifier = amount;
        }
        public void SetVerticalSpeedAmplification(float amount)
        {
            VerticalSpeedAmplifier = amount;
        }

        public void SetVerticalSpeedAgainstAmplification(int amount)
        {
            VerticalSpeedAgainstAmplifier = amount;
        }
        public void SetVerticalSpeedAgainstAmplification(float amount)
        {
            VerticalSpeedAgainstAmplifier = amount;
        }
        
        #endregion

    }

}
