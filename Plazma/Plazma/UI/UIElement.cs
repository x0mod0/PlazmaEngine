using Microsoft.Xna.Framework;
using Plazma.Components;
using Plazma.Interfaces;
using Plazma.Renderers;
using Plazma.Utilities.OtherUtilities.Lists;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.UI
{
    /// <summary>
    /// Base UI Element
    /// </summary>
    public class UIElement : IRenderable
    {

        #region Fields

        #region Main fields

        public UIElement Parent;
        public Scene Scene { get; private set; }
        public Vector2 Position;
        protected GUILayerRenderer renderer;

        /// <summary>
        /// If set to true, the UIElement will be rendered.
        /// </summary>
        public bool Visible;
        /// <summary>
        /// If set to false, the UIElements update will NOT be executed.
        /// </summary>
        public bool Active;

        public int Depth
        {
            get { return (renderer != null) ? renderer.depthLayer + this.depth : this.depth; }
            set
            {
                bool same = false;
                if (depth == value)
                    same = true;
                depth = value;
              //  if (!same) ReassignValue();
            }
        }

        bool IRenderable.Visible { get => this.Visible; set => this.Visible = value; }

        private int depth = 0;
        internal UIComponentList Components;

        #endregion

        #endregion

        #region Constructors

        public UIElement(): this(Vector2.Zero) {}

        public UIElement(int x,int y): this(new Vector2(x, y)) {}

        public UIElement(Vector2 position)
        {
            Components = new UIComponentList(this);

            Position = position;
            Visible = Active = true;
        }

        #endregion

        #region Virtual

        #region Rendering

        public virtual void BeforeRender()
        {
        }

        public virtual void Render()
        {
            if (Visible)
                foreach (Component c in Components)
                    c.Render();
        }

        public virtual void AfterRender()
        {
        }

        public virtual void DebugRender(Camera camera)
        {
            if (Base.Instance.IsUIDebugOn)
                foreach (Component c in Components)
                    c.DebugRender(camera);
        }

        #endregion

        #region Updating

        public virtual void BeforeUpdate()
        {
        }

        public virtual void Update()
        {
            foreach (Component c in Components)
                c.Update();
            
        }

        public virtual void AfterUpdate()
        {
        }

        #endregion

        #region Behaviour

        /// <summary>
        /// Called when the UIElement has been added to the scene
        /// </summary>
        public virtual void Added(Scene scene)
        {
            SetScene(scene);
        }

        /// <summary>
        /// Called when the UIElement has been removed from the scene
        /// </summary>
        /// <param name="scene"></param>
        public virtual void Removed(Scene scene)
        {
            SetScene(null);
        }

        /// <summary>
        /// Called just after the UIElement has been added to the scene
        /// </summary>
        /// <param name="scene"></param>
        public virtual void Awake(Scene scene)
        {

        }

        #endregion

        #endregion

        #region Functions

        private void ReassignValue()
        {
            if (renderer == null)
                return;

            renderer.GUI.MoveToLayer(this, depth);

        }

        internal void SetRenderer(GUILayerRenderer rend)
        {
            renderer = rend;
        }

        internal void SetScene(Scene scene)
        {
            Scene = scene;
        }

        #endregion

        #region Components

        public void Add(params Component[] component)
        {
            Components.Add(component);
        }

        public void Remove(params Component[] component)
        {
            Components.Remove(component);
        }

        #endregion

        #region Properties

        public int X
        {
            get { return (int)Position.X; }
            set { Position.X = value; }
        }

        public int Y
        {
            get { return (int)Position.Y; }
            set { Position.Y = value; }
        }


        #endregion

    }
}
