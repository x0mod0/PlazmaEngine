using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma.UI
{
    [UndisablableEntity]
    [UntrackFromInheritance(true)]
    public class UIElement : Entity
    {

        #region Fields

        protected UIRenderer renderer;

        #endregion

        #region Constructors

        public UIElement(int x,int y): this(new Vector2(x, y))
        {
        }
        public UIElement(Vector2 position) : base(position)
        {
        }

        #endregion

        #region Functions

        internal void SetRenderer(UIRenderer rend)
        {
            renderer = rend;
            SetRendererForChildren(rend);
        }

        /// <summary>
        /// Used to set UI renderer to children of UI Element
        /// </summary>
        /// <param name="rend">The renderer to attach the children to.</param>
        protected virtual void SetRendererForChildren(UIRenderer rend)
        {
        }
        /// <summary>
        /// Used to remove children from specific UI renderer.
        /// </summary>
        /// <param name="rend">The UI renderer to remove the children from.</param>
        internal virtual void RemoveChildrenFromRenderer(UIRenderer rend)
        {
        }

        #endregion

    }
}
