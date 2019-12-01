using Microsoft.Xna.Framework;
using Plazma.Colliders;
using Plazma.Components;
using Plazma.Interfaces;
using Plazma.Utilities.Other;
using System;
using System.Collections;
using System.Collections.Generic;

namespace Plazma
{
    [Tracked(true)]
    public class Entity : IUpdatable, ITriggerable, IRenderable, IEnumerable, IEnumerable<Component>
    {

        #region Fields

        #region Entity vars
        public int ObjID { get; private set; } = GAccess.ObjectID++;

        public bool Active;
        public bool Visible;
        public bool Collidable;
        public Vector2 Position;
        public readonly Vector2 StartPosition;
        internal int depth = 0;
        internal double actualDepth = 0;
        private int tag;


        #endregion

        #region References

        public Scene Scene { get; private set; }
        public ComponentList Components { get; private set; }
        protected Collider collider;
        public EntityCollisionChecker CheckCollision;
        #endregion

        #region Actions

        public Action OnBeginUpdateFirst;
        public Action OnUpdateFirst;
        public Action OnAfterUpdateFirst;

        #endregion

        #endregion

        #region Constructors, setters and getters

        public Entity(Vector2 position)
        {
            Active = true;
            Visible = true;
            Collidable = true;
            Position = position;
            StartPosition = Position;

            Scene = null;
            Components = new ComponentList(this);
            CheckCollision = new EntityCollisionChecker(this);
        }

        #region Other constructors

        public Entity() : this(Vector2.Zero)
        {
        }

        public Entity(Point position): this(position.ToVector2())
        {
        }

        public Entity(int x, int y) : this(new Vector2(x, y))
        {
        }

        public Entity(float x, float y) : this(new Vector2(x, y))
        {
        }

        #endregion

        #region Position getters

        public float X
        {
            get { return Position.X; }
            set { Position.X = value; }
        }

        public float Y
        {
            get { return Position.Y; }
            set { Position.Y = value; }
        }

        #endregion

        #region Useful

        public T SceneAs<T>() where T : Scene
        {
            return Scene as T;
        }

        /// <summary>
        /// The depth of the entity. Negative numbers mean the Entity is closer to the screen, and positive 
        /// mean farther from the screen (easier obstructed by other instances with smaller depth).
        /// </summary>
        public int Depth
        {
            get { return depth; }
            set
            {
                if (depth != value)
                {
                    depth = value;
                    if (Scene != null)
                        Scene.SetActualDepth(this);
                }
            }
        }

        public Collider Collider
        {
            get { return collider; }
            set
            {
                if (value == collider)
                    return;
#if DEBUG
                if (value.Entity != null)
                    throw new Exception("Setting an Entity's Collider to a Collider already in use by another object");
#endif
                if (collider != null)
                    collider.Removed();
                collider = value;
                if (collider != null)
                    collider.Added(this);
            }
        }
        
        #endregion

        #region Properties

        #region Single points

        public float Width
        {
            get
            {
                if (collider == null)
                    return 0;
                else
                    return collider.Width;
            }
        }

        public float Height
        {
            get
            {
                if (collider == null)
                    return 0;
                else
                    return collider.Height;
            }
        }

        public float Left
        {
            get
            {
                if (collider == null)
                    return X;
                else
                    return Position.X + collider.Left;
            }

            set
            {
                if (collider == null)
                    Position.X = value;
                else
                    Position.X = value - collider.Left;
            }
        }

        public float Right
        {
            get
            {
                if (collider == null)
                    return Position.X;
                else
                    return Position.X + collider.Right;
            }

            set
            {
                if (collider == null)
                    Position.X = value;
                else
                    Position.X = value - collider.Right;
            }
        }

        public float Top
        {
            get
            {
                if (collider == null)
                    return Position.Y;
                else
                    return Position.Y + collider.Top;
            }

            set
            {
                if (collider == null)
                    Position.Y = value;
                else
                    Position.Y = value - collider.Top;
            }
        }

        public float Bottom
        {
            get
            {
                if (collider == null)
                    return Position.Y;
                else
                    return Position.Y + collider.Bottom;
            }

            set
            {
                if (collider == null)
                    Position.Y = value;
                else
                    Position.Y = value - collider.Bottom;
            }
        }

        public float CenterX
        {
            get
            {
                if (collider == null)
                    return Position.X;
                else
                    return Position.X + collider.CenterX;
            }

            set
            {
                if (collider == null)
                    Position.X = value;
                else
                    Position.X = value - collider.CenterX;
            }
        }

        public float CenterY
        {
            get
            {
                if (collider == null)
                    return Position.Y;
                else
                    return Position.Y + collider.CenterY;
            }

            set
            {
                if (collider == null)
                    Position.Y = value;
                else
                    Position.Y = value - collider.CenterY;
            }
        }

        #endregion

        #region Points on Entity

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

        #endregion

        #region Internal functions

        // Used to fix depth rendering in UIRenderer
        internal void SetScene(Scene scene)
        {
            this.Scene = scene;
        }

        #endregion

        #endregion

        #endregion

        #region Virtual

        #region On Scene Behaviours

        /// <summary>
        /// Called when the containing Scene Begins
        /// </summary>
        public virtual void OnSceneBegin()
        {

        }

        /// <summary>
        /// Called when the containing Scene Ends
        /// </summary>
        public virtual void OnSceneEnd()
        {
            if (Components != null)
                foreach (var c in Components)
                    c.SceneEnd(Scene);
        }

        /// <summary>
        /// Called when the containing scene calls it's reset function
        /// </summary>
        public virtual void OnSceneReset()
        {
            Position = StartPosition;
        }

        #endregion

        #region Basic Behaviours

        /// <summary>
        /// Called when this Entity is added to a Scene, which only occurs immediately before each Update. 
        /// Keep in mind, other Entities to be added this frame may be added after this Entity. 
        /// See Awake() for after all Entities are added, but still before the frame Updates.
        /// </summary>
        /// <param name="scene"></param>
        public virtual void Added(Scene scene)
        {
            Scene = scene;
            if (Components != null)
                foreach (var c in Components)
                    c.EntityAdded(scene);
            Scene.SetActualDepth(this);
        }

        /// <summary>
        /// Called when the Entity is removed from a Scene
        /// </summary>
        public virtual void Removed(Scene scene)
        {
            if (Components != null)
                foreach (var c in Components)
                    c.EntityRemoved(scene);
            Scene = null;

        }

        /// <summary>
        /// Called before the frame starts, after Entities are added and removed, on the frame that the Entity was added
        /// Useful if you added two Entities in the same frame, and need them to detect each other before they start Updating
        /// </summary>
        /// <param name="scene"></param>
        public virtual void Awake(Scene scene)
        {
            if (Components != null)
                foreach (var c in Components)
                    c.EntityAwake();
        }

        /// <summary>
        /// Draw the Entity here. Not called if the Entity is not Visible
        /// </summary>
        public virtual void Render()
        {
            Components.Render();
        }

        /// <summary>
        /// Removes self from the scene.
        /// </summary>
        public void RemoveSelf()
        {
            if (Scene != null)
                Scene.Entities.Remove(this);
        }

        /// <summary>
        /// Returns a list of strings for displaying additional specific data.
        /// </summary>
        public virtual List<string> GetAdditionalInfo()
        {
            return new List<string>();
        }

        #endregion

        #region Updatable

        /// <summary>
        /// Executed before the Update method. Use it for any kind of game logic that requires pre-calculations.
        /// </summary>
        public virtual void BeforeUpdate()
        {
            if (Active && OnBeginUpdateFirst != null)
                OnBeginUpdateFirst.Invoke();

            #region Before update

            // Perform before updates
            foreach (var comp in Components)
                if ((comp is IUpdatable) && Active)
                    (comp as IUpdatable).BeforeUpdate();

            #endregion

        }

        /// <summary>
        /// Do game logic here, but do not render here. Not called if the Entity is not Active
        /// </summary>
        public virtual void Update()
        {
            if (Active && OnUpdateFirst != null)
                OnUpdateFirst.Invoke();

            // Perform all component updates
            Components.Update();
        }

        /// <summary>
        /// Executed after the Update method. Also if enabled, triggers are checked.
        /// </summary>
        public virtual void AfterUpdate()
        {
            if (Active && OnAfterUpdateFirst != null)
                OnAfterUpdateFirst.Invoke();

            #region After update

            // Call the after update event for all the components
            foreach (var comp in Components)
                if ((comp is IUpdatable) && Active)
                    (comp as IUpdatable).AfterUpdate();

            #endregion
            
            // Check for trigger changes (if enabled)
            if (Collider != null && Collidable && Collider.IsTriggeringEnabled())
                Collider.TriggerLoop();
        }

        #endregion
        
        #region Renderable

        public virtual void HandleGraphicsCreate()
        {
            Components.HandleGraphicsCreate();
        }

        /// <summary>
        /// Called when the graphics device resets. When this happens, any RenderTargets or other contents of VRAM will be wiped and need to be regenerated
        /// </summary>
        public virtual void HandleGraphicsReset()
        {
            Components.HandleGraphicsReset();
        }

        /// <summary>
        /// Draw any debug visuals here. Only called if the debug is on, but still called even if the Entity is not Visible
        /// </summary>
        public virtual void DebugRender(Camera camera)
        {
            if (Collider != null)
                Collider.Render(camera, Collidable ? Color.Red : Color.DarkRed);

            Components.DebugRender(camera);
        }


        #endregion

        #region Triggers

        public virtual void OnTriggerEnter(Collider collider)
        {
            foreach (var comp in Components)
                if (comp is ITriggerable)
                    (comp as ITriggerable).OnTriggerEnter(collider);
        }

        public virtual void OnTriggerStay(Collider collider)
        {
            foreach (var comp in Components)
                if (comp is ITriggerable)
                    (comp as ITriggerable).OnTriggerStay(collider);
        }

        public virtual void OnTriggerExit(Collider collider)
        {
            foreach (var comp in Components)
                if (comp is ITriggerable)
                    (comp as ITriggerable).OnTriggerExit(collider);
        }

        #endregion

        #region Other behaviours

        /// <summary>
        /// Sets the current entity active status to true
        /// </summary>
        public virtual void Enable()
        {
            Collidable = true;
            Active = true;
        }

        /// <summary>
        /// Sets the current entity active status to false
        /// </summary>
        public virtual void Disable()
        {
            var attrs = GetType().GetCustomAttributes(typeof(UndisablableEntity), false);
            if (attrs.Length > 0)
                return;

            Collidable = false;
            Active = false;
        }

        #endregion

        #endregion

        #region Functions

        #region Component Functions

        /// <summary>
        /// Shortcut function for adding a Component to the Entity's Components list
        /// </summary>
        /// <param name="component">The Component to add</param>
        public void Add(Component component)
        {
            Components.Add(component);
        }

        /// <summary>
        /// Shortcut function for removing an Component from the Entity's Components list
        /// </summary>
        /// <param name="component">The Component to remove</param>
        public void Remove(Component component)
        {
            Components.Remove(component);
        }

        /// <summary>
        /// Shortcut function for adding a set of Components from the Entity's Components list
        /// </summary>
        /// <param name="components">The Components to add</param>
        public void Add(params Component[] components)
        {
            Components.Add(components);
        }

        /// <summary>
        /// Shortcut function for removing a set of Components from the Entity's Components list
        /// </summary>
        /// <param name="components">The Components to remove</param>
        public void Remove(params Component[] components)
        {
            Components.Remove(components);
        }

        public T Get<T>() where T : Component
        {
            return Components.Get<T>();
        }

        public bool Has<T>() where T: Component
        {
            return Components.Has<T>();
        }

        #endregion

        #region Tags

        public int Tag
        {
            get
            {
                return tag;
            }

            set
            {
                if (tag != value)
                {
                    if (Scene != null)
                    {
                        for (int i = 0; i < Plazma.BitTag.TotalTags; i++)
                        {
                            int check = 1 << i;
                            bool add = (value & check) != 0;
                            bool has = (Tag & check) != 0;

                            if (has != add)
                            {
                                if (add)
                                    Scene.TagLists[i].Add(this);
                                else
                                    Scene.TagLists[i].Remove(this);
                            }
                        }
                    }

                    tag = value;
                }
            }
        }

        public bool TagFullCheck(int tag)
        {
            return (this.tag & tag) == tag;
        }

        public bool TagCheck(int tag)
        {
            return (this.tag & tag) != 0;
        }

        public void AddTag(int tag)
        {
            Tag |= tag;
        }

        public void RemoveTag(int tag)
        {
            Tag &= ~tag;
        }

        #endregion

        #region Interfaces

        /// <summary>
        /// Allows you to iterate through all Components in the Entity
        /// </summary>
        /// <returns></returns>
        public IEnumerator<Component> GetEnumerator()
        {
            return Components.GetEnumerator();
        }

        /// <summary>
        /// Allows you to iterate through all Components in the Entity
        /// </summary>
        /// <returns></returns>
        IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        bool IRenderable.Visible { get => this.Visible; set => this.Visible = value; }

        /// <summary>
        /// Tells whether this object is added to the Scene independent update list
        /// </summary>
        public bool IsSceneless()
        {
            return (this is IScenelessObject) && Base.ScenelessManager.Contains(this as IScenelessObject);
        }

        #endregion

        #region Misc

        public override string ToString()
        {
            return "Ent:{ID=" + ObjID + ";Pos=(" + Position.X + "," + Position.Y + ")}";
        }

        public Entity Closest(params Entity[] entities)
        {
            Entity closest = entities[0];
            float dist = Vector2.DistanceSquared(Position, closest.Position);

            for (int i = 1; i < entities.Length; i++)
            {
                float current = Vector2.DistanceSquared(Position, entities[i].Position);
                if (current < dist)
                {
                    closest = entities[i];
                    dist = current;
                }
            }

            return closest;
        }

        public Entity Closest(BitTag tag)
        {
            var list = Scene[tag];
            Entity closest = null;
            float dist;

            if (list.Count >= 1)
            {
                closest = list[0];
                dist = Vector2.DistanceSquared(Position, closest.Position);

                for (int i = 1; i < list.Count; i++)
                {
                    float current = Vector2.DistanceSquared(Position, list[i].Position);
                    if (current < dist)
                    {
                        closest = list[i];
                        dist = current;
                    }
                }
            }

            return closest;
        }

        public Rectangle ColliderToRect()
        {
            if (this.Collider == null)
                throw new Exception("The entity does not have a collider!");

            return new Rectangle((int)Collider.AbsoluteLeft, (int)Collider.AbsoluteTop, (int)(Collider.AbsoluteRight), (int)(Collider.AbsoluteBottom));
        }

        public bool InsideCameraView()
        {
            bool isInside = false;

            if (Scene != null && Scene is Level)
            {
                Level lvl = Scene as Level;
                isInside = lvl.Camera.InsideCameraView(Position);
            }

            return isInside;
        }

        public bool InsideCameraView(int tolerance)
        {
            bool isInside = false;

            if (Scene != null && Scene is Level)
            {
                Level lvl = Scene as Level;
                isInside = lvl.Camera.InsideCameraView(Position, tolerance);
            }

            return isInside;
        }

        /// <summary>
        /// Enables OnTrigger events. Should be called after a collider has been assigned to the entity.
        /// </summary>
        public bool EnableTriggering()
        {
            if (Collider == null)
                return false;
            Collider.EnableTriggers(true);
            return true;
        }
        
        #endregion


        #endregion

    }
}
