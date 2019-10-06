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
