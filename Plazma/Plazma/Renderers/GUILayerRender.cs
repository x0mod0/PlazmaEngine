using Microsoft.Xna.Framework.Graphics;
using Plazma.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.Renderers
{
    /// <summary>
    /// Handles rendering a GUI layer of a specific depth.
    /// </summary>
    public class GUILayerRenderer : TypeRenderer<UIElement>
    {

        #region Fields

        private bool _active;
        private bool _visible;

        /// <summary>
        /// Whether the GUI Elements on this layer are active or not.
        /// Changing this flag will affect all objects on this layer.
        /// </summary>
        public bool Active
        {
            get { return _active; }
            set { _active = value; UpdateLayerActivitiy(); }
        }

        public new bool Visible
        {
            get { return _visible; }
            set { _visible = value; UpdateLayerVisibility(); }
        }

        #endregion

        #region Ctors

        public GUILayerRenderer()
        {
            _active = _visible = true;
        }

        #endregion

        #region Overriden
        public override void Add(UIElement renderable)
        {
            if (!renderables.Contains(renderable))
                renderables.Add(renderable);

        }

        public override void Remove(UIElement renderable)
        {
            if (renderables.Contains(renderable))
            {
                renderables.Remove(renderable);
            }
        }

        public override void Render(Scene scene)
        {
            Draw.SpriteBatch.Begin(SpriteSortMode.Deferred, BlendState, SamplerState, DepthStencilState.None, RasterizerState.CullNone, Effect, Camera.Matrix * Base.ScreenMatrix);

            var toRend = renderables.OrderByDescending(x => x.Depth).ToList();
            foreach (UIElement obj in toRend)
            {
                if (obj.Visible)
                    obj.Render();
                if (Base.Instance.IsDebugOn)
                    obj.DebugRender(Camera);
            }

            Draw.SpriteBatch.End();
        }

        #endregion

        #region Functions

        private void UpdateLayerActivitiy()
        {

            foreach (var obj in renderables)
                obj.Active = _active;
        }

        private void UpdateLayerVisibility()
        {
            foreach (var obj in renderables)
                obj.Visible = _visible;
        }

        #endregion

    }
}
