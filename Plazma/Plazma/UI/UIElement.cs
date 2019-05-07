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

        #region Constructors

        public UIElement(int x,int y): this(new Vector2(x, y))
        {
        }

        public UIElement(Vector2 position) : base(position)
        {
        }

        #endregion

    }
}
