using Microsoft.Xna.Framework;
using Plazma.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Colliders
{
    public abstract class Collider
    {

        #region Fields

        #region References

        /// <summary>
        /// The Entity that has this collider.
        /// </summary>
        public Entity Entity { get; internal set; }
        /// <summary>
        /// The reference of the Component that holds the collider.
        /// </summary>
        public Component Component { get; private set; }
        /// <summary>
        /// The position of the collider.
        /// </summary>
        public Vector2 Position;

        #endregion

        #region Collider property vars
        public abstract float Width { get; set; }
        public abstract float Height { get; set; }
        public abstract float Top { get; set; }
        public abstract float Bottom { get; set; }
        public abstract float Left { get; set; }
        public abstract float Right { get; set; }
        #endregion

        #region Trigger vars

        #region Helper Collections
        private HashSet<Collider> toAdd = new HashSet<Collider>();
        private List<Collider> toRemove = new List<Collider>();
        private HashSet<Collider> toExecuteStay = new HashSet<Collider>();
        #endregion

        private List<Collider> collidingWith = new List<Collider>(); // The list of colliders this collider is colliding with
        /// <summary>
        /// Flag that tells whether a triggering check should be done or not.
        /// </summary>
        internal bool TriggeringEnabled = false; 
        /// <summary>
        /// Function that is executed before OnTriggerEnter when a collision happens for the first time.
        /// </summary>
        public Action<Collider> CollisionEnter;
        /// <summary>
        /// Function that is executed before OnTriggerStay when this collider is still colliding with another collider.
        /// </summary>
        public Action<Collider> CollisionStay;
        /// <summary>
        /// Function that is executed before OnTriggerExit when a collision is no more registered between this and another collider.
        /// </summary>
        public Action<Collider> CollisionExit;

        #endregion

        #endregion

        #region Setters and Getters

        #region Setting/Getting origin

        public void CenterOrigin()
        {
            Position.X = -Width / 2;
            Position.Y = -Height / 2;
        }

        public float CenterX
        {
            get
            {
                return Left + Width / 2f;
            }

            set
            {
                Left = value - Width / 2f;
            }
        }

        public float CenterY
        {
            get
            {
                return Top + Height / 2f;
            }

            set
            {
                Top = value - Height / 2f;
            }
        }

        #endregion

        #region Points on collider

        public Vector2 TopLeft
        {
            get
            {
                return new Vector2(Left, Top);
            }

            set
            {
                Left = value.X;
                Top = value.Y;
            }
        }

        public Vector2 TopCenter
        {
            get
            {
                return new Vector2(CenterX, Top);
            }

            set
            {
                CenterX = value.X;
                Top = value.Y;
            }
        }

        public Vector2 TopRight
        {
            get
            {
                return new Vector2(Right, Top);
            }

            set
            {
                Right = value.X;
                Top = value.Y;
            }
        }

        public Vector2 CenterLeft
        {
            get
            {
                return new Vector2(Left, CenterY);
            }

            set
            {
                Left = value.X;
                CenterY = value.Y;
            }
        }

        public Vector2 Center
        {
            get
            {
                return new Vector2(CenterX, CenterY);
            }

            set
            {
                CenterX = value.X;
                CenterY = value.Y;
            }
        }

        public Vector2 CenterRight
        {
            get
            {
                return new Vector2(Right, CenterY);
            }

            set
            {
                Right = value.X;
                CenterY = value.Y;
            }
        }

        public Vector2 BottomLeft
        {
            get
            {
                return new Vector2(Left, Bottom);
            }

            set
            {
                Left = value.X;
                Bottom = value.Y;
            }
        }

        public Vector2 BottomCenter
        {
            get
            {
                return new Vector2(CenterX, Bottom);
            }

            set
            {
                CenterX = value.X;
                Bottom = value.Y;
            }
        }

        public Vector2 BottomRight
        {
            get
            {
                return new Vector2(Right, Bottom);
            }

            set
            {
                Right = value.X;
                Bottom = value.Y;
            }
        }

        #endregion
        
        #region Absolutes

        public Vector2 AbsolutePosition
        {
            get
            {
                if (Entity != null)
                    return Entity.Position + Position;
                else
                    return Position;
            }
        }

        public float AbsoluteX
        {
            get
            {
                if (Entity != null)
                    return Entity.Position.X + Position.X;
                else
                    return Position.X;
            }
        }

        public float AbsoluteY
        {
            get
            {
                if (Entity != null)
                    return Entity.Position.Y + Position.Y;
                else
                    return Position.Y;
            }
        }

        public float AbsoluteTop
        {
            get
            {
                if (Entity != null)
                    return Top + Entity.Position.Y;
                else
                    return Top;
            }
        }

        public float AbsoluteBottom
        {
            get
            {
                if (Entity != null)
                    return Bottom + Entity.Position.Y;
                else
                    return Bottom;
            }
        }

        public float AbsoluteLeft
        {
            get
            {
                if (Entity != null)
                    return Left + Entity.Position.X;
                else
                    return Left;
            }
        }

        public float AbsoluteRight
        {
            get
            {
                if (Entity != null)
                    return Right + Entity.Position.X;
                else
                    return Right;
            }
        }

        #endregion

        #region Size and bounds

        public Vector2 Size
        {
            get
            {
                return new Vector2(Width, Height);
            }
        }

        public Vector2 HalfSize
        {
            get
            {
                return Size * .5f;
            }
        }
        
        public Rectangle Bounds
        {
            get
            {
                return new Rectangle((int)AbsoluteLeft, (int)AbsoluteTop, (int)Width, (int)Height);
            }
        }

        public RectBounds ColliderToRectBounds
        {
            get
            {
                return new RectBounds(Bounds);
            }
        }

        #endregion

        #endregion

        #region Internal Functions

        public void Render(Camera camera)
        {
            Render(camera, Color.Red);
        }

        #region Adding/Removing functions

        internal virtual void Added(Entity entity)
        {
            Entity = entity;
            Component = null;
        }

        internal virtual void Added(Component component)
        {
            Entity = component.Entity;
            Component = component;
        }

        internal virtual void Removed()
        {
            Entity = null;
            Component = null;
        }

        #endregion

        #region Colide functions

        public void EnableTriggers(bool enabled)
        {
            TriggeringEnabled = enabled;

            // If disabled, clear all the coliders we collided since this got enabled
            if (!TriggeringEnabled)
                collidingWith.Clear();
        }

        public bool IsTriggeringEnabled()
        {
            return TriggeringEnabled;
        }

        public bool Collide(Entity entity)
        {
            return Collide(entity.Collider);
        }

        public bool Collide(CollidableComponent component)
        {
            return Collide(component.Collider);
        }

        public bool Collide(Collider collider)
        {
            if (collider == null)
            {
                ErrorLogger.WriteAndOpen("No collider to assigned object. This might be an error.");
                return false;
            }
            else if (collider is Hitbox)
            {
                return Collide(collider as Hitbox);
            }
            else if (collider is Grid)
            {
                return Collide(collider as Grid);
            }
            else if (collider is ColliderList)
            {
                return Collide(collider as ColliderList);
            }
            else if (collider is Circle)
            {
                return Collide(collider as Circle);
            }
            else
                throw new Exception("Collisions against the collider type are not implemented!");
        }

        #endregion

        #region Triggers
        
        internal void CheckOnTriggerEnter(Collider collider)
        {
            if (collidingWith.Contains(collider))
                return;
            collidingWith.Add(collider);
            toAdd.Add(collider);

            CollisionEnter?.Invoke(collider);
            if (Entity != null)
                Entity.OnTriggerEnter(collider);
            if (collider.TriggeringEnabled)
                collider.CheckOnTriggerEnter(this);
        }

        internal void CheckOnTriggerStay(Collider collider)
        {
            if (!collidingWith.Contains(collider) || toExecuteStay.Contains(collider))
                return;
            toExecuteStay.Add(collider);

            CollisionStay?.Invoke(collider);
            if (Entity != null)
                Entity.OnTriggerStay(collider);

            if (collider.TriggeringEnabled)
                collider.CheckOnTriggerStay(this);
        }

        internal void CheckOnTriggerExit(Collider collider)
        {
            if (!collidingWith.Contains(collider) || toRemove.Contains(collider))
                return;
            toRemove.Add(collider);

            CollisionExit?.Invoke(collider);
            if (Entity != null)
                Entity.OnTriggerExit(collider);

            if (collider.TriggeringEnabled)
                collider.CheckOnTriggerExit(this);
        }

        private void CheckOnTriggerStayAndExit(Collider collider, bool didCollide)
        {
            if (collider==this)
                return;

            // If the collider didn't collide, nor has a familiar collider, exit
            if (!didCollide && !collidingWith.Contains(collider))
                return;

            // When there is collision no more, that means the collider left the collision
            if (didCollide)
                CheckOnTriggerStay(collider);
            else
                CheckOnTriggerExit(collider);
        }

        internal void TriggerLoop()
        {
            if (!TriggeringEnabled)
                return;

            ///                 OnEnter | OnStay | OnLeave
            ///               -----------------------------
            /// colided with  |   true  |  true  |  false |
            ///               | ------------------------- |
            /// inside list   |  false  |  true  |  true  |
            ///               -----------------------------

            // On Trigger Enter check
            // Get all entities in the scene that have a collider and are not the entity of this collider
            var sceneEntitiesWithColliders = Entity.Scene.Entities.Where(obj => obj.Collider != null && obj != Entity).ToList();
            foreach (Entity ent in sceneEntitiesWithColliders)
            {
                // If the collider is not inside my list
                if (!collidingWith.Contains(ent.Collider))
                {
                    bool didcol = Collide(ent.Collider);
                    if (didcol)
                        CheckOnTriggerEnter(ent.Collider);
                }
            }

            // On Trigger Stay and Exit check
            var cols = collidingWith.Where(ob => !toAdd.Contains(ob));
            foreach (Collider col in cols)
            {
                bool didcol = Collide(col);
                CheckOnTriggerStayAndExit(col, didcol);
            }
            
            ResetTriggerTrackersForThisLoop();
        }
        
        private void CleanUpLoopForCollider(Collider col)
        {
            col.toAdd.Clear();
            foreach (Collider colid in col.toRemove)
                col.collidingWith.Remove(colid);
            col.toRemove.Clear();
            col.toExecuteStay.Clear();
        }

        private void ResetTriggerTrackersForThisLoop()
        {
            foreach (Collider col in toAdd)
                CleanUpLoopForCollider(col);
            foreach (Collider col in toRemove)
                CleanUpLoopForCollider(col);
            CleanUpLoopForCollider(this);
        }

        #endregion

        #endregion

        #region Abstract functions

        #region Colide functions

        public abstract bool Collide(Vector2 point);
        public abstract bool Collide(Rectangle rect);
        public abstract bool Collide(Vector2 from, Vector2 to);
        public abstract bool Collide(Hitbox hitbox);
        public abstract bool Collide(Grid grid);
        public abstract bool Collide(Circle circle);
        public abstract bool Collide(ColliderList list);
        public abstract Collider Clone();
        public abstract void Render(Camera camera, Color color);

        #endregion

        #endregion

    }
}
