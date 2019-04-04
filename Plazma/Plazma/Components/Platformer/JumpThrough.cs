using Microsoft.Xna.Framework;
using Plazma.Colliders;
using Plazma.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{
    /// <summary>
    /// This component works with GravityBody and should be added to entities that should simulate Jump through solids
    /// </summary>
    public class JumpThrough : Component
    {
        public JumpThrough() : base(false, false)
        {
        }
        
    }
}
