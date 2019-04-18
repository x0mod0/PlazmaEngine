using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plazma
{

    /// <summary>
    /// The entity marked with this attribute is tracked in the scene
    /// </summary>
    public class Tracked : Attribute
    {
        public bool Inherited;

        public Tracked(bool inherited = false)
        {
            Inherited = inherited;
        }
    }

    /// <summary>
    /// The entity marked with this attribute is not tracked inside the scene
    /// </summary>
    public class UntrackFromInheritance : Attribute
    {
        public bool UntrackChildren;

        public UntrackFromInheritance(bool untrackChildren = false)
        {
            UntrackChildren = untrackChildren;
        }

    }

    /// <summary>
    /// The entity marked with this attribute cannot be disabled (active status is always true)
    /// </summary>
    public class UndisablableEntity : Attribute
    {
        public UndisablableEntity()
        {
        }
    }


}
